using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Timers;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Logging;
using MvbaCore.Services;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Utilities.Json;

using Constants = SuitSystem.Core.Messaging.Constants;

namespace SuitSystem.MessageProcessor
{
    public class WatchFileSystemMoveMessageToRavenDb : IMessageWatcher
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private static string _errorDirectory;

        static readonly object _lock = new object();
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;
        private readonly string _messageDir;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly TimeSpan _sleepTimeout = TimeSpan.FromSeconds(2);
        private DateTime? _runAfter;
        private bool _running;
        private Thread _thread;
        [UsedImplicitly]
        private System.Timers.Timer _timer;
        private bool _disposed;

        public WatchFileSystemMoveMessageToRavenDb(string messageDir, string errorDirectory, IFileSystemService fileSystemService, IRavenDbSaveService ravenDbSaveService, IMediator mediator)
        {
            _messageDir = messageDir;
            _errorDirectory = errorDirectory;
            _fileSystemService = fileSystemService;
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        public void Start()
        {
            _thread = new Thread(RetryMessagesThatErrored)
            {
                IsBackground = true
            };
            _running = true;
            _thread.Start();
        }

        public void Stop()
        {
            Logger.Log(NotificationSeverity.Info, "Stopping...");
            _timer.Stop();
            _running = false;
            try
            {
                _thread.Join(TimeSpan.FromSeconds(10));
            }
            catch
            {
            }

            var stopWatch = new Stopwatch();
            stopWatch.Start();
            while (_thread.IsAlive && stopWatch.Elapsed.TotalSeconds < Math.Max(_sleepTimeout.TotalSeconds, 20))
            {
                Thread.Yield();
            }

            try
            {
                if (_thread.IsAlive)
                {
                    _thread.Abort();
                }
            }
            catch
            {
            }

            Logger.Log(NotificationSeverity.Info, "Stopped...");
        }

        private void LoadMessage(MessageRequest messageRequest)
        {
            var headerFileName = messageRequest.GetHeaderFileName(_messageDir);
            try
            {
                if (messageRequest.TaskType == (int)MessageTaskType.TransferDataFromEFileTexasToImpact)
                {
                    // distribute them across the next 2 minutes
                    messageRequest.RunAfter = DateTime.Now.Add(TimeSpan.FromSeconds(new Random().Next(5, 60*2)));
                }

                _ravenDbSaveService.Save(messageRequest);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Version store out of memory"))
                {
                    Console.WriteLine("Error saving message " + messageRequest.GetBareMessageId() + " in raven because esent version store is out of memory -- sleeping 10 seconds");
                    new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(10));
                }
                else
                {
                    Console.WriteLine("Error saving message " + messageRequest.GetBareMessageId() + " in raven -- " + ex.Message);
                    _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(_errorDirectory), "Error saving message in raven" + Environment.NewLine + ex);
                    MoveMessageRequestToErrorDirectory(headerFileName);
                }

                return;
            }

            DeleteMessageHeader(messageRequest, headerFileName);
        }

        private void DeleteMessageHeader(MessageRequest messageRequest, string headerFileName)
        {
            try
            {
                _mediator.DeleteFile(headerFileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error removing message " + messageRequest.GetBareMessageId() + " after save to raven -- " + ex.Message);
                _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(_errorDirectory), "Error removing message files after save to raven" + Environment.NewLine + ex);
                MoveMessageRequestToErrorDirectory(headerFileName);
            }
        }

        private Notification<MessageRequest> LoadRequestFromDisk(FileInfo file)
        {
            MessageRequest request;
            try
            {
                request = JsonReaderWriter.DeserializeFromJsonFile<MessageRequest>(file.FullName);
            }
            catch (IOException ioException)
            {
                if (ioException.Message.Contains("is being used by another process"))
                {
                    var random = new Random();
                    new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(random.Next(1, 5)));
                    try
                    {
                        request = JsonReaderWriter.DeserializeFromJsonFile<MessageRequest>(file.FullName);
                    }
                    catch (Exception exception)
                    {
                        // don't move it, just let the process try again later
                        return new Notification<MessageRequest>(Notification.ErrorFor(exception.Message));
                    }
                }
                else
                {
                    Console.WriteLine("Error loading header file for " + file.Name + " from disk -- " + ioException.Message);
                    _mediator.WriteFile(Path.Combine(_errorDirectory, Path.GetFileName(file.FullName) + ".reason.txt"), "Error loading header file from disk" + Environment.NewLine + ioException);
                    MoveMessageRequestToErrorDirectory(file.FullName);
                    return new Notification<MessageRequest>(Notification.ErrorFor(ioException.Message));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading header file for " + file.Name + " from disk -- " + ex.Message);
                _mediator.WriteFile(Path.Combine(_errorDirectory, Path.GetFileName(file.FullName) + ".reason.txt"), "Error loading header file from disk" + Environment.NewLine + ex);
                MoveMessageRequestToErrorDirectory(file.FullName);
                return new Notification<MessageRequest>(Notification.ErrorFor(ex.Message));
            }

            if (request is null)
            {
                var message = "unexpected null request object received from DeserializeFromJsonFile loading header file for " + file.Name + " from disk";
                Console.WriteLine(message);
                _mediator.WriteFile(Path.Combine(_errorDirectory, Path.GetFileName(file.FullName) + ".reason.txt"), message);
                MoveMessageRequestToErrorDirectory(file.FullName);
                return new Notification<MessageRequest>(Notification.ErrorFor(message));
            }

            var dataFilePath = file.FullName.Replace(Constants.MessageHeaderFileExtension, Constants.MessageDataFileExtension);
            request.Data = dataFilePath;
            request.Id = MessageRequestExtensions.CreateRavenIdFor(Path.GetFileNameWithoutExtension(file.FullName));
            return request;
        }

        private void MoveMessageRequestToErrorDirectory(string file)
        {
            _mediator.Send(new MoveFileToDirectory.Request(file, _errorDirectory, true, () => _running));
        }

        private void RetryMessagesThatErrored()
        {
            // try to re-run previous failures on startup
            var previousErrorHeaderFiles = _mediator.Send(new GetFileList.Request(_errorDirectory, "*" + Constants.MessageHeaderFileExtension)).Result;
            foreach (var headerFile in previousErrorHeaderFiles)
            {
                var dataFilePath = Path.Combine(_messageDir, Path.GetFileNameWithoutExtension(headerFile) + Constants.MessageDataFileExtension);
                // ReSharper disable once PossibleNullReferenceException
                if (headerFile.EndsWith(MessageRequestExtensions.ErrorReasonFileExtension) ||
                    _mediator.FileExists(dataFilePath))
                {
                    _mediator.DeleteFile(headerFile + MessageRequestExtensions.ErrorReasonFileExtension);
                }

                if (_mediator.FileExists(dataFilePath))
                {
                    try
                    {
                        _mediator.Send(new MoveFileToDirectory.Request(headerFile, _messageDir, true, () => _running)).Wait();
                    }
                    catch (Exception exception)
                    {
                        developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                    }
                }
            }

            RestartTimer(2);
        }

        private void RestartTimer(int seconds = 10)
        {
            _timer = new System.Timers.Timer();
            _timer.AutoReset = false; // we reset at the end of LoadFileMessageRequestsIntoRavenDb
            _timer.Elapsed += OnTimerElapsed;
            _timer.Interval = TimeSpan.FromSeconds(seconds).TotalMilliseconds;
            _timer.Start();
        }
        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            LoadFileMessageRequestsIntoRavenDb();
        }

        public void LoadFileMessageRequestsIntoRavenDb(bool addDelay = true, bool waitBeforeLoadingFiles = false)
        {
            try
            {
                if (waitBeforeLoadingFiles)
                {
                    // this let the message processor service start without timing out when there are a lot of messages waiting, like on the build server
                    _runAfter = DateTime.Now.AddSeconds(1);
                    return;
                }

                if (_runAfter.HasValue)
                {
                    if (DateTime.Now < _runAfter.Value)
                    {
                        return;
                    }

                    _runAfter = null;
                }

                var loadedRequests = new List<MessageRequest>();

                try
                {
                    lock (_lock)
                    {
                        var allHeaderFiles = _fileSystemService
                            .GetDirectoryInfo(_messageDir)
                            .GetFiles("*" + Constants.MessageHeaderFileExtension, SearchOption.TopDirectoryOnly);

                        var requests = allHeaderFiles
                            .Where(x => _mediator.FileExists(x.FullName.Replace(Constants.MessageHeaderFileExtension, Constants.MessageDataFileExtension)))
                            .Select(LoadRequestFromDisk)
                            .Where(x => x.IsValid)
                            .OrderBy(x => x.Item.Priority)
                            .ToList();

                        // if (requests.Any() && 
                        //     (EnvironmentExtensions.IsBuildServer() || EnvironmentExtensions.IsProgrammerBox()))
                        // {
                        // 	Console.Error.WriteLine(Thread.CurrentThread.ManagedThreadId + " filtering waiting messages... " + DateTime.Now);
                        // 	requests = FilterMessagesForBuildServer(requests);
                        // }

                        var currentTime = _mediator.CurrentDateTime();
                        var stopwatch = new Stopwatch();
                        stopwatch.Start();
                        // load as many as we can in 1.5 seconds because this blocks processing on the calling thread
                        // and may load enough work for other threads to start working
                        for (var index = 0; _running && index < requests.Count && stopwatch.Elapsed.TotalSeconds < 1.5; index++)
                        {
                            var request = requests[index].Item;
                            if (addDelay && index > 0)
                            {
                                // Distributes the requests of people who generate a bunch in one second
                                // so that other people can get some work in too.  Also makes it possible
                                // to replay a whole day's worth of requests more-or-less in the order
                                // they were created.
                                if (request.RunAfter is null || request.RunAfter < currentTime)
                                {
                                    request.RunAfter = currentTime.AddSeconds(index * .01d).ConvertToUTCDateTimeIfTimeZoneIsNotUTC(); // 1/10th second delay each
                                }
                            }

                            LoadMessage(request);
                            loadedRequests.Add(request);
                        }

                        if (requests.Any() && EnvironmentExtensions.IsProgrammerBox())
                        {
                            Console.Error.WriteLine(Thread.CurrentThread.ManagedThreadId + " loaded " + loadedRequests.Count + " messages... " + DateTime.Now);
                        }
                    }
                }
                catch (IOException)
                {
                    Console.WriteLine("**************************************************************** file contention");
                }
            }
            finally
            {
                RestartTimer();
            }
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // Prevent finalizer from running
        }
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }
            if (disposing)
            {
                // Dispose managed resources
                if (!(_timer is null))
                {
                    _timer.Elapsed -= OnTimerElapsed; // Detach event handler to avoid memory leaks
                    _timer.Dispose();
                    _timer = null;
                }
            }
            // Free unmanaged resources here if any
            _disposed = true;
        }
        ~WatchFileSystemMoveMessageToRavenDb()
        {
            Dispose(false);
        }
    }
}