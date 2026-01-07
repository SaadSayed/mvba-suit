using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using TexasCourtFiling.Domain.eFileTexas.Messages;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class HandleFirmServiceResponseWithSinglePossibleErrorText : RequestHandler<HandleFirmServiceResponseWithSinglePossibleErrorText.Request, Tuple<bool, Notification>>
    {
        // ReSharper disable InconsistentNaming
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
        // ReSharper restore InconsistentNaming

        [NotNull]
        private static Tuple<bool, Notification> HandleErrorText([NotNull] IHaveErrors response, [NotNull] string errorMessagePrefix)
        {
            if (!(response.Errors is null) && response.Errors.Single().ErrorCode != "0")
            {
                var notification = Notification.ErrorFor("{1} failed because:\n{0}", response.Errors.Single().ErrorText, errorMessagePrefix);
                var message = notification.ToString();
                if (!message.Contains("Service Contact already attached"))
                {
                    efileErrorsLogger.Warn(message);
                }

                return new Tuple<bool, Notification>(false, notification);
            }

            return new Tuple<bool, Notification>(true, Notification.Empty);
        }

        protected override Tuple<bool, Notification> Handle(Request request)
        {
            return HandleErrorText(request.Response, request.ErrorMessagePrefix);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<bool, Notification>>
        {
            public Request([NotNull] IHaveErrors response, [NotNull] string errorMessagePrefix)
            {
                Response = response;
                ErrorMessagePrefix = errorMessagePrefix;
            }

            [NotNull]
            public IHaveErrors Response { get; }
            [NotNull]
            public string ErrorMessagePrefix { get; }
        }
    }
}