using System;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.FileSystem;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Common.Messaging
{
	public interface IDocumentGenerationMessageHandler
	{
		Tuple<bool?,Notification> GenerateDocument(IXpertdocTemplateData templateData);
	}

	[UsedImplicitly]
	public class DocumentGenerationMessageHandler : IMessageHandler, IDocumentGenerationMessageHandler
	{
		// ReSharper disable once PossibleNullReferenceException
		private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public DocumentGenerationMessageHandler(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool CanHandle(MessageRequest messageRequest)
		{
			var canHandle = messageRequest.TaskType == (int)MessageTaskType.GenerateXpertdocDocument &&
				(messageRequest.Priority == (int)MessagePriority.GenerateDocumentInBackground ||
					messageRequest.Priority == (int)MessagePriority.GenerateDocumentThatGoesBackToUserForDownload);
			return canHandle;
		}

		private void CopyDocumentToOutputPath(IXpertdocTemplateData templateData, string tempFilePath)
		{
			_mediator.Send(new CopyFile.Request(tempFilePath, templateData.OutputPath, true, true)).Wait();
		}

		public Tuple<bool?,Notification> GenerateDocument(IXpertdocTemplateData templateData)
		{
			var dictionary = new Dictionary<string, object>
			{
				{ "templateData", templateData }
			};
			var tempFileName = _mediator.Send(new GetTempFileName.Request()).Result;
			var docName = Path.GetFileNameWithoutExtension(templateData.OutputPath);
			messageProcessorLogger.Info("Generating " + docName + " for " + Path.GetFileNameWithoutExtension(Path.GetDirectoryName(templateData.OutputPath)));
			using (var fileStream = new InfiniteLifetimeFileStream(tempFileName, FileMode.Create))
			{
				var notification = _mediator.Send(new GenerateWordDocument.Request(dictionary, templateData.TemplateClassName, fileStream, templateData.TemplateDllPath)).Result;
				if (!notification.IsValid)
				{
					return new Tuple<bool?,Notification>(false,Notification.ErrorFor("Template generation failed - " + notification));
				}
			}

			CopyDocumentToOutputPath(templateData, tempFileName);

			return new Tuple<bool?,Notification>(true,Notification.InfoFor("Generated to " + templateData.OutputPath));
		}

		public Tuple<bool?,Notification> Handle(MessageRequest header, string dataFileName)
		{
			Type templateDataType;
			try
			{
				templateDataType = Type.GetType(header.TypeOfData);
			}
			catch (Exception e)
			{
				return new Tuple<bool?,Notification>(false, Notification.ErrorFor("Could not find type named " + header.TypeOfData + ": - " + e.Message));
			}

			if (templateDataType is null)
			{
				return new Tuple<bool?,Notification>(false, Notification.ErrorFor("Could not load type named " + header.TypeOfData));
			}

			IXpertdocTemplateData templateData;
			try
			{
				templateData = (IXpertdocTemplateData)new JsonReaderWriter().DeserializeFromJsonFile(dataFileName, templateDataType);
			}
			catch (Exception e)
			{
				return new Tuple<bool?,Notification>(false, Notification.ErrorFor("Could not deserialize the contents of " + dataFileName + " to a " + templateDataType.Name + " object -- " + e.Message));
			}

			return GenerateDocument(templateData);
		}

		public void Quiesce()
		{
		}
	}
}