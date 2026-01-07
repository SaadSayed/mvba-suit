using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Logging;

using Raven.Client.Documents.Operations;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.MessageProcessor
{
    public class ProcessRavenDbMessages : IMessageWatcher, IDisposable
    {
        private readonly MessagePriority[] _messagePriorities;
        private readonly int _myThreadId;
        private readonly bool _processesDataloadSets;
        private bool _disposed;
        private bool _running;
        [UsedImplicitly]
        private CancellationTokenSource _cancellationTokenSource;
        private Task _workerTask;

        public ProcessRavenDbMessages(int myThreadId,
            MessagePriority[] messagePriorities)
        {
            _myThreadId = myThreadId;
            _messagePriorities = messagePriorities;
            _processesDataloadSets = messagePriorities.Contains(MessagePriority.StartDataloadLoadAsync);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // Prevent finalizer from running
        }

        public void Start()
        {
            if (_running) return;
            _running = true;

            // 1. Setup CancellationToken
            _cancellationTokenSource = new CancellationTokenSource();

            // 2. Start the dedicated background task
            // Use LongRunning to hint that it's a dedicated thread, improving reliability
            _workerTask = Task.Factory.StartNew(
                () => WatchForMessagesLoopSynchronous(_cancellationTokenSource.Token),
                _cancellationTokenSource.Token,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default);
        }

        public void Stop()
        {
            if (!_running) return;

            Logger.Log(NotificationSeverity.Info, "Stopping...");

            _cancellationTokenSource?.Cancel();

            try
            {
                // Wait for the synchronous worker to finish cleanly
                _workerTask?.Wait(TimeSpan.FromSeconds(30));
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Logger.Log(NotificationSeverity.Error, "Worker task failed during stop.", ex);
            }

            _cancellationTokenSource?.Dispose();
            _running = false;

            Logger.Log(NotificationSeverity.Info, "Stopped...");
        }

        private void WatchForMessagesLoopSynchronous(CancellationToken cancellationToken)
        {
            var initialDelay = TimeSpan.FromSeconds(2);
            var pollInterval = TimeSpan.FromSeconds(5);

            // Initial delay before first run
            if (initialDelay > TimeSpan.Zero)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Thread.Sleep(initialDelay);
            }

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // The existing synchronous method that blocks internally on .Result
                    WatchForMessages();
                }
                catch (OperationCanceledException)
                {
                    // Exit loop if cancellation is requested
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Log(NotificationSeverity.Error, "Unhandled error in worker loop.", ex);
                }

                // Wait for the next poll interval (synchronous blocking sleep)
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Thread.Sleep(pollInterval); // avoid tight looping
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        [DebuggerStepThrough]
        private void WatchForMessages()
        {
            if (EnvironmentExtensions.IsProgrammerBox())
            {
                Console.Error.WriteLine(Thread.CurrentThread.ManagedThreadId + " entered WatchForMessages " + DateTime.Now);
            }

            var messageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>(); // this one runs in StructureMap root container
            IList<MessageRequest> messageRequests;
            try
            {
                messageRequests = messageRepository.GetNext(_messagePriorities).ToList();
            }
            catch (TimeoutException)
            {
                Logger.Log(NotificationSeverity.Error, "timeout exception from RavenDB while fetching the next message.");
                return;
            }
            catch (Exception ex)
            {
                Logger.Log(NotificationSeverity.Error, "exception from RavenDB", ex);
                throw;
            }

            if (_processesDataloadSets)
            {
                int numStaleIndexes;
                using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForQuery)
                {
                    var stats = session.Advanced.DocumentStore.Maintenance.Send(new GetStatisticsOperation());
                    numStaleIndexes = stats.StaleIndexes.Length;
                }

                if (numStaleIndexes > 1)
                {
                    messageRequests = messageRequests.ToList();
                }
            }

            var stopwatch = new Stopwatch();
            stopwatch.Start();

            var processedCount = 0;
            var loadedTexFileResponseInThisGroup = false;

            foreach (var message in messageRequests)
            {
                // 1. Create a Nested Container (this starts the "request" scope)
                // ReSharper disable once PossibleNullReferenceException
                using (var nestedContainer = IoCUtility.MainContainer.GetNestedContainer())
                {
                    IoCUtility.SetNestedContainer(nestedContainer);
                    nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                    try
                    {
                        if (!EnvironmentExtensions.IsProgrammerBox())
                        {
                            if (message.TaskType == (int)MessageTaskType.TransferDataFromEFileTexasToImpact)
                            {
                                if (loadedTexFileResponseInThisGroup) // only load one per group
                                {
                                    continue;
                                }

                                loadedTexFileResponseInThisGroup = true;
                            }
                        }

                        if (message.Priority == (int)MessagePriority.GetEFileTexasCaseAsync)
                        {
                            if (!ShouldProcessThisMessageOnThisThread(message, new[] { 1, 2 }))
                            {
                                continue;
                            }
                        }

                        else if (message.Priority == (int)MessagePriority.GenerateDocumentInBackground)
                        {
                            if (!ShouldProcessThisMessageOnThisThread(message, new[] { 0, 1 }))
                            {
                                continue;
                            }
                        }

                        var mediator = IoCUtility.GetInstance<IMediator>();
                        var alert = mediator.Send(new ProcessMessage.Request(message.Id)).Result.Alert;

                        // if (!alert.IsSuccess())
                        {
                            Logger.Log(NotificationSeverity.Info, alert.Type + ": " + alert.Text);
                            Console.Error.WriteLine(alert.Type + ": " + alert.Text);
                        }

                        processedCount++;
                        if (stopwatch.Elapsed.TotalSeconds > 30 || !_running)
                        {
                            break;
                        }
                    }
                    finally
                    {
                        IoCUtility.SetNestedContainer(null); // revert back to MainContainer

                        ThreadExtensions.ClearSessionKeys();
                    }
                }
            }

            if (processedCount > 0)
            {
                if (EnvironmentExtensions.IsProgrammerBox())
                {
                    Console.Error.WriteLine(Thread.CurrentThread.ManagedThreadId + " processed " + processedCount + " messages... " + DateTime.Now);
                }
            }
        }

        private bool ShouldProcessThisMessageOnThisThread(MessageRequest message, int[] assignedThreadIds)
        {
            if (!assignedThreadIds.Contains(_myThreadId))
            {
                // This thread is not assigned to process this message type.
                return false;
            }

            var numberOfThreadsAssigned = assignedThreadIds.Length;

            // Find the thread's index within the assigned list.
            // This is crucial because the modulo logic works on the array index (0, 1, 2, etc.), 
            // not the thread ID itself (e.g., 3, 7).
            var myThreadIndex = Array.IndexOf(assignedThreadIds, _myThreadId);

            // The message is statically assigned to an index based on its MessageNumber.
            var primaryOwnerIndex = message.MessageNumber % numberOfThreadsAssigned;

            if (myThreadIndex == primaryOwnerIndex)
            {
                // the current thread's index is the primary owner.
                return true;
            }

            // --- 2. Fail-over Logic (Sliding Window Partitioning) ---

            // It's another assigned thread's primary work. Check for staleness.
            var age = DateTime.Now - message.TimeStamp;

            if (age.TotalMinutes < 2)
            {
                // Not stale yet.
                return false;
            }

            // Fail-over is active (message is older than 2 minutes).
            const int failoverWindowSeconds = 15;
            var ageInSeconds = (long)age.TotalSeconds;

            // Calculate the 15-second block count.
            var fifteenSecondBlockCount = ageInSeconds / failoverWindowSeconds;

            // The block count modulo the thread count determines the fail-over owner index.
            var failoverOwnerIndex = (int)(fifteenSecondBlockCount % numberOfThreadsAssigned);

            // Check if the current thread's index is the fail-over owner index for this window.
            if (myThreadIndex == failoverOwnerIndex)
            {
                return true;
            }

            // It's another thread's fail-over window.
            return false;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
        }

        ~ProcessRavenDbMessages()
        {
            Dispose(false);
        }
    }
}