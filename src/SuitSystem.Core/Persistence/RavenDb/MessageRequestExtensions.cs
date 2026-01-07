using System;
using System.IO;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public static class MessageRequestExtensions
	{
		public const string ErrorReasonFileExtension = ".reason.txt";

		public static string GetBareMessageId(this MessageRequest request)
		{
			return request.Id.Substring(1 + request.Id.IndexOf("/", StringComparison.CurrentCulture));
		}
		public static string CreateRavenIdFor(string fileNameWithoutExtension)
		{
			return nameof(MessageRequest) + "/" + fileNameWithoutExtension;
		}

		public static string GetDataFileName(this MessageRequest request, string dir)
		{
			var file = request.GetBareMessageId() + Messaging.Constants.MessageDataFileExtension;
			return Path.Combine(dir, file);
		}

		public static string GetErrorReasonHeaderFileName(this MessageRequest request, string dir)
		{
			return request.GetHeaderFileName(dir) + ErrorReasonFileExtension;
		}

		public static string GetHeaderFileName(this MessageRequest request, string dir)
		{
			var file = request.GetBareMessageId() + Messaging.Constants.MessageHeaderFileExtension;
			return Path.Combine(dir, file);
		}

		public static string GetTempDataFileName(this MessageRequest request)
		{
			var file = request.GetBareMessageId() + Messaging.Constants.MessageDataFileExtension;
			return Path.Combine(IoCUtility.GetInstance<IMediator>().Send(new GetTempPath.Request()).Result, file);
		}
	}
}