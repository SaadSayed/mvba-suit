using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;

using Raven.Client.Documents.Linq;
using Raven.Client.Exceptions.Documents.Indexes;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public interface IRavenDbMessageRepository
	{
		void Delete(MessageRequest messageRequest);

		IEnumerable<MessageRequest> GetNext(params MessagePriority[] messagePriorities);
		IEnumerable<MessageRequest> GetNextIgnoreRunAfter(params MessagePriority[] messagePriorities);

		[NotNull]
		Tuple<string, DataloadLogEntry[]> Save<T>(T item, MessageSource messageSource, MessageTaskType messageTask, string userLoginName, MessagePriority messagePriority, DateTime? runAfter = null, string optionalFileName = null);

		[NotNull]
		Tuple<string, DataloadLogEntry[]> Save<T>(T item, string userLoginName, MessagePriority messagePriority, DateTime? runAfter = null, string optionalFileName = null)
			where T : IRequest<Notification<ResultType>>;
		[NotNull]
		Tuple<string, DataloadLogEntry[]> Save<T>(T item, string userLoginName, DateTime? runAfter = null, string optionalFileName = null)
			where T : IRequest<Notification<ResultType>>, IHaveMessagePriority;
	}

	[UsedImplicitly]
	public class RavenDbMessageRepository : IRavenDbMessageRepository
	{
		private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
		private static long _globalCounter;
		private readonly IMediator _mediator;
		private readonly string _messageDir;
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IRavenDocumentStoreInitializer _ravenDocumentStoreInitializer;

        [System.Diagnostics.DebuggerStepThrough]
		public RavenDbMessageRepository(
			IRavenDbRepository ravenDbRepository,
			IRavenDbSaveService ravenDbSaveService,
			IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider,
			IMediator mediator,
            IRavenDocumentStoreInitializer ravenDocumentStoreInitializer)
		{
			_ravenDbRepository = ravenDbRepository;
			_ravenDbSaveService = ravenDbSaveService;
			_mediator = mediator;
            _ravenDocumentStoreInitializer = ravenDocumentStoreInitializer;
            _messageDir = PathUtility.SuitMessages;
		}

		public void Delete(MessageRequest messageRequest)
		{
			_ravenDbSaveService.Delete(messageRequest);
		}

		public IEnumerable<MessageRequest> GetNext(params MessagePriority[] messagePriorities)
		{
			return GetNextInternal(messagePriorities);
		}

		public IEnumerable<MessageRequest> GetNextIgnoreRunAfter(params MessagePriority[] messagePriorities)
		{
			return GetNextInternal(messagePriorities, false);
		}

		public Tuple<string, DataloadLogEntry[]> Save<T>(T item, string userLoginName, DateTime? runAfter = null, string optionalFileName = null)
			where T : IRequest<Notification<ResultType>>, IHaveMessagePriority
		{
			string fileName;
			if (!(optionalFileName is null))
			{
				fileName = optionalFileName;
			}
			else
			{
				fileName = item.GetType().Name;
				if (fileName.EndsWith("Request"))
				{
					fileName = fileName.Substring(0, fileName.Length - "Request".Length);
					if (fileName.Length == 0)
					{
						// ReSharper disable once PossibleNullReferenceException
						fileName = Path.GetExtension(item.GetType().FullName).Replace("+Request", "").Substring(1).Replace("RequestHandler","");
					}
				}
			}

			return Save(item, MessageSource.Suit, MessageTaskType.MediatR, userLoginName, item.Priority, runAfter, fileName);
		}

		public Tuple<string, DataloadLogEntry[]> Save<T>(T item, string userLoginName, MessagePriority messagePriority, DateTime? runAfter = null, string optionalFileName = null)
			where T : IRequest<Notification<ResultType>>
		{
			string fileName;
			if (!(optionalFileName is null))
			{
				fileName = optionalFileName;
			}
			else
			{
				fileName = item.GetType().Name;
				if (fileName.EndsWith("Request"))
				{
					fileName = fileName.Substring(0, fileName.Length - "Request".Length);
					if (fileName.Length == 0)
					{
						// ReSharper disable once PossibleNullReferenceException
						fileName = Path.GetExtension(item.GetType().FullName).Replace("+Request", "").Substring(1).Replace("RequestHandler","");
					}
				}
			}

			return Save(item, MessageSource.Suit, MessageTaskType.MediatR, userLoginName, messagePriority, runAfter, fileName);
		}

		public Tuple<string, DataloadLogEntry[]> Save<T>(T item, MessageSource messageSource, MessageTaskType messageTask, string userLoginName, MessagePriority messagePriority, DateTime? runAfter = null, string optionalFileName = null)
        {
#if DEBUG
            var properties = typeof(T).GetProperties();
            var privateProperties = properties.Where(x => x.GetSetMethod(false) is null && !(x.GetSetMethod(true) is null)).ToList();
            if (privateProperties.Count > 0)
            {
                throw new ArgumentException(typeof(T).FullName + " has properties with private setters, so may not deserialize correctly, make the setters public: " + privateProperties.Select(x => x.Name).Join(", "));
            }
#endif
            if (ChangeRunAfterForExistingMessage(item))
			{
				return new Tuple<string, DataloadLogEntry[]>(null,new DataloadLogEntry[]{});
			}
			var currentDateTime = _mediator.CurrentDateTime();
			var counter = Interlocked.Increment(ref _globalCounter);
			var fileNameDateTime = Regex.Replace(currentDateTime.ToString("s"), "[-:]", "").Replace('T', '_') + "_" + currentDateTime.Millisecond.ToString().PadLeft(3, '0') + "." + counter;

			var id = $"{fileNameDateTime}_{userLoginName}_{optionalFileName?.Replace(" ", "_") ?? Enum.GetName(typeof(MessagePriority), messagePriority)}_{Environment.MachineName}";
			var messageRequest = new MessageRequest
			{
				CreatedBy = userLoginName,
				Priority = (int)messagePriority,
				SourceSystem = (int)messageSource,
				TaskType = (int)messageTask,
				TimeStamp = currentDateTime,
				TypeOfData = item.GetType().AssemblyQualifiedName,
				RunAfter = runAfter.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
				Id = MessageRequestExtensions.CreateRavenIdFor(id)
			};

			messageRequest.Data = messageRequest.GetDataFileName(_messageDir);

			var dataFileLogEntry = new DataloadLogEntry
			{
				Name = "Write message data file to message dir",
				Status = ProcessRunStatus.Running.Description,
				StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
				Source = "iMPACT"
			};
			using (var stringWriter = new StringWriter())
			{
				JsonReaderWriter.SerializeToStream(item, stringWriter);
				stringWriter.Flush();
				_mediator.WriteFile(messageRequest.Data, stringWriter.ToString());
			}

			dataFileLogEntry.Status = ProcessRunStatus.Completed.Description;
			dataFileLogEntry.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");

			var headerFileLogEntry = new DataloadLogEntry
			{
				Name = "Write message header file to RavenDB",
				Status = ProcessRunStatus.Running.Description,
				StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
				Source = "iMPACT"
			};

			try
			{
				_ravenDbSaveService.Save(messageRequest, false);
				headerFileLogEntry.Status = ProcessRunStatus.Completed.Description;
			}
			catch (TimeoutException exception)
			{
				developerLogger.Error("Caught Exception in "+GetType().Name, exception);
				var filePath = messageRequest.Data.Replace(".data", ".request");
				Console.Error.WriteLine("Writing message request " + Path.GetFileNameWithoutExtension(filePath) + " to ravendb timed out, saving as file instead.");
				using (var stringWriter = new StringWriter())
				{
					JsonReaderWriter.SerializeToStream(messageRequest, stringWriter);
					stringWriter.Flush();
					_mediator.WriteFile(filePath, stringWriter.ToString());
				}
				headerFileLogEntry.Status = ProcessRunStatus.Error.Description;
			}
			finally
			{
				headerFileLogEntry.Status = ProcessRunStatus.Completed.Description;
				headerFileLogEntry.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
			}

			return new Tuple<string, DataloadLogEntry[]>(messageRequest.Id, new []{dataFileLogEntry, headerFileLogEntry});
		}

		private bool ChangeRunAfterForExistingMessage(object item)
		{
			if (!(item is RecalculateTaxesForJurisdictionOrSubjurisdictionAsync.Request request))
			{
				return false;
			}

			// for recalculate taxes, check to see if a message is already in the queue for this jurisdiction
			// if so, reset its delay to 5 minutes from now and return false - no need for another message
			// this allows the user to make additional changes to jurisdiction or its subjurisdictions before
			// the recalculation runs.
			// NOTE: There's a race condition because the message processor doesn't
			// remove the message until after it has been processed.
			List<MessageRequest> messages;
			var now = DateTime.Now.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<MessageRequest, MessageRequestIndex>()
						.Where(x => x.RunAfter != null);  // *** do not replace != with is check here
				messages = session.GetAllFrom(query)
					.Where(x => x.TypeOfData.Contains(nameof(RecalculateTaxesForJurisdictionOrSubjurisdictionAsync)))
					.Where(x => x.Id.Contains("_" + request.JurisdictionCode + "_"))
					.Where(x=>x.RunAfter > now)
					.ToList();
			}
			if (!messages.Any())
			{
				return false;
			}

			var later = now.Add(TimeSpan.FromMinutes(5));
			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var message in messages)
				{
					message.RunAfter = later;
					session.Store(message);
				}
				session.SaveChanges("change RunAfter for " + nameof(RecalculateTaxesForJurisdictionOrSubjurisdictionAsync)+" message");
			}

			return true;
		}

		private IEnumerable<MessageRequest> GetNextInternal([CanBeNull] IEnumerable<MessagePriority> messagePriorities, bool respectRunAfter = true)
		{
			var priorityInts = messagePriorities?.Select(x => (int)x).ToArray() ?? Array.Empty<int>();

			var currentDateTime = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
#if DEBUG
            try
#endif
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<MessageRequest, MessageRequestIndex>()
                        .Customize(x => x.NoCaching())
                        .Customize(x => x.NoTracking())
                        .Customize(x => x.WaitForNonStaleResults(TimeSpan.FromMinutes(1)));
                    if (priorityInts.Length > 0)
                    {
                        query = query.Where(x => x.Priority.In(priorityInts));
                    }

                    query = query
                        .OrderBy(x => x.Priority)
                        .ThenBy(x => x.TimeStamp);
                    if (respectRunAfter)
                    {
                        query = query.Where(x => !x.RunAfter.HasValue || x.RunAfter < currentDateTime);
                    }

                    var messageRequests = query
                        // .Take(1024)  // ravendb max without streaming
                        .ToList();
                    return messageRequests;
                }
            }
#if DEBUG
#pragma warning disable CS0168 // Variable is declared but never used
            catch (IndexDoesNotExistException exception)
#pragma warning restore CS0168 // Variable is declared but never used
            {
                if (EnvironmentExtensions.IsProgrammerBox())
                {
                    Console.Error.WriteLine("Fixing missing indexes");
                    _ravenDocumentStoreInitializer.RebuildIndexes();
                }

                throw;
            }
#endif
        }
	}
}