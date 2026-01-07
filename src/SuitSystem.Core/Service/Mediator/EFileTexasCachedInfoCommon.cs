using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas.Messages;

namespace SuitSystem.Core.Service.Mediator
{
	public interface IEFileTexasCachedInfoCommon
	{
		Notification<TNotificationType> ReportException<TNotificationType>([NotNull] string activityDescription, [NotNull] Exception exception);
		string ServiceUserPassword { get; }
		string ServiceUserEmail { get; }
		CacheService CacheService { get; }
		void AddHeader(IHaveQueryHeaderInfo haveQueryHeaderInfo, Case @case, IPolicyResponse policy, IHaveUserCredentials credentials);
		Notification<bool> HandleQueryResponseMessageType([NotNull] IHaveErrors response, [NotNull] string errorMessagePrefix);
		Notification<T> LoadErrorMessages<T>([NotNull] string filePath);
		void SaveErrorMessages([NotNull] NotificationBase item, [NotNull] string filePath);
	}

	[UsedImplicitly]
	public class EFileTexasCachedInfoCommon : IEFileTexasCachedInfoCommon
	{
		private readonly IMediator _mediator;
		private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

		[System.Diagnostics.DebuggerStepThrough]
		public EFileTexasCachedInfoCommon(
			IMediator mediator)
		{
			_mediator = mediator;
			CacheService = mediator.GetCacheService();
			ServiceUserEmail = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserName);
			ServiceUserPassword = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserPassword);
		}

		[NotNull]
		public Notification<TNotificationType> ReportException<TNotificationType>(string activityDescription, Exception exception)
		{
			efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
			return new Notification<TNotificationType>(Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay));
		}

		public string ServiceUserPassword { get; }

		public string ServiceUserEmail { get; }

		public CacheService CacheService { get; }

		public void AddHeader(IHaveQueryHeaderInfo haveQueryHeaderInfo, Case @case, IPolicyResponse policy, IHaveUserCredentials userCredentials)
		{
            if (!(policy is null) && _mediator.GetEFilingApi(@case.FilingCounty) == EFilingApi.EFileTexas)
            {
                haveQueryHeaderInfo.FilerIdentification = SubmitEFileTexasFiling.FilerIdentification;
                haveQueryHeaderInfo.SendingMDEProfileCode = policy.SendingMDEProfileCode;
            }

            // ReSharper disable once PossibleNullReferenceException
			haveQueryHeaderInfo.CourtCode = @case.FilingCounty.EFileTexasCourt.Code;
			haveQueryHeaderInfo.WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(userCredentials)).Result;
		}

        public const string YouMayStillFileMessage = "Unable to load the latest information for this case.  You may still file on this case, but some of the case information displayed may be out of date.";

        [NotNull]
		public Notification<bool> HandleQueryResponseMessageType(IHaveErrors response, string errorMessagePrefix)
		{
			var result = new Notification<bool>();
			if (response.Errors?.Any(x => x.ErrorCode != "0") == true)
			{
                result.Item = false;
				var errorTexts = response.Errors
					.Select(x => x.ErrorText)
					.Distinct();
				var messageText = string.Join(Environment.NewLine, errorTexts);
                if (messageText == YouMayStillFileMessage)
                {
                    result.Item = true;
                    result.Add(Notification.WarningFor(messageText));
                }
                else if (messageText == "Case is not available for filing.")
				{
					var messageFormatString = "Case is listed as 'not available for filing' in the eFiling system. Please contact the District Clerk for additional instructions.";
					if (_mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) != Common.Messaging.Constants.SourceApp.WebApp)
					{
						messageFormatString = errorMessagePrefix+" "+messageFormatString+" "+Environment.StackTrace;
					}
					result.Add(Notification.ErrorFor(messageFormatString));
				}
				else
				{
					result.Add(Notification.ErrorFor("{1} failed because:\n{0}", messageText, errorMessagePrefix));
				}
				var message = result.ToString();
				if (!(message.Contains("CaseTrackingID") && message.Contains("not found"))) // example: CaseTrackingID 'e31461ae-a0ae-4324-bcad-4ae98f0c0e6b' not found.
                {
					if (_mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) == Common.Messaging.Constants.SourceApp.WebApp)
					{
						efileErrorsLogger.Warn(message);
					}
				}
				return result;
			}
			result.Item = true;
			return result;
		}

		[NotNull]
		public Notification<T> LoadErrorMessages<T>(string filePath)
		{
			var messages = new JsonReaderWriter{UseTypePropertyToMapConcreteObjects = true}.DeserializeFromFile<KeyValuePair<string, NotificationSeverity>[]>(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix)
				.Select(x => new NotificationMessage(x.Value, x.Key));
			var notification = new Notification<T>();
			foreach (var message in messages)
			{
				notification.Add(message);
			}
			return notification;
		}

		public void SaveErrorMessages(NotificationBase item, string filePath)
		{
			JsonReaderWriter.SerializeToFile(item.Messages.Select(x => new KeyValuePair<string, NotificationSeverity>(x.Message, x.Severity)).ToArray(), filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix);
		}
	}
}