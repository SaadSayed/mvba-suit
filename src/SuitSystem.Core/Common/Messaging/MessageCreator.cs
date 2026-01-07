using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

using JetBrains.Annotations;

using MvbaCore.Services;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Common.Messaging
{
	public interface IMessageCreator
	{
		string SaveMessage<T>(T dataObject, string messageDirectory, MessageSource source, MessageTaskType taskType, string createdBy, MessagePriority priority, DateTime? runAfter = null, string optionalFileName = null);
	}

	[UsedImplicitly]
	public class MessageCreator : IMessageCreator
	{
		private static long _globalCounter;
		private readonly IFileSystemService _fileSystemService;
		private readonly ISystemService _systemService;
		private long _counter;
		private DateTime _currentDateTime;
		private string _fileNameDateTime;

		[System.Diagnostics.DebuggerStepThrough]
		public MessageCreator(
			ISystemService systemService, 
			IFileSystemService fileSystemService)
		{
			_systemService = systemService;
			_fileSystemService = fileSystemService;
		}

		public string SaveMessage<T>(T dataObject, string messageDirectory, MessageSource source, MessageTaskType taskType, string createdBy, MessagePriority priority, DateTime? runAfter = null, [CanBeNull] string optionalFileName = null)
		{
			_currentDateTime = _systemService.CurrentDateTime;
			_counter = Interlocked.Increment(ref _globalCounter);
			_fileNameDateTime = Regex.Replace(_currentDateTime.ToString("s"), "[-:]", "").Replace('T', '_')
				+ "_" + _currentDateTime.Millisecond.ToString().PadLeft(3, '0')
				+ "." + _counter;

			var messageHeader = GetMessageHeader(createdBy, priority, source, taskType, dataObject, runAfter);

			var messageFileName = $"{_fileNameDateTime}_{createdBy}_{(!(optionalFileName is null) ? optionalFileName.Replace(" ", "_") : Enum.GetName(typeof(MessagePriority), priority))}_{Environment.MachineName}";

			var messagePath = Path.Combine(messageDirectory, messageFileName);
			var dataFileName = messagePath + Core.Messaging.Constants.MessageDataFileExtension;
			var requestFileName = messagePath + Core.Messaging.Constants.MessageHeaderFileExtension;

			JsonReaderWriter.SerializeToStream(dataObject, _fileSystemService.CreateTextFile(dataFileName));
			JsonReaderWriter.SerializeToStream(messageHeader, _fileSystemService.CreateTextFile(requestFileName));

			return requestFileName;
		}

		public MessageRequest GetMessageHeader<T>(string createdBy, MessagePriority priority, MessageSource source, MessageTaskType taskType, T dataObject, DateTime? runAfter=null)
		{
			return new MessageRequest
			       {
				       CreatedBy = createdBy,
				       Priority = (int)priority,
				       SourceSystem = (int)source,
				       TaskType = (int)taskType,
				       TimeStamp = _systemService.CurrentDateTime,
				       TypeOfData = dataObject.GetType().AssemblyQualifiedName,
					   RunAfter = runAfter?.ConvertToUTCDateTimeIfTimeZoneIsNotUTC()
			       };
		}
	}
}