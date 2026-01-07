using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class DecodeUserPassword : RequestHandler<DecodeUserPassword.Request, string>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DecodeUserPassword(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private string Exec([NotNull] User user, [CanBeNull] string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            try
            {
                return _mediator.Send(new DecryptString.Request(text, user.Id)).Result;
            }
            catch (Exception exception)
            {
                aeridyAndDeveloperLogger.Warn("Unable to decode eFileTexas password for user " + user.LoginName + " - " + exception.Message);
                return null;
            }
        }

        protected override string Handle(Request request)
        {
            return Exec(
                request.User,
                request.EncryptedPassword);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request([NotNull] User user, [CanBeNull] string encryptedPassword)
            {
                User = user;
                EncryptedPassword = encryptedPassword;
            }

            [NotNull]
            public User User { get; }
            [CanBeNull]
            public string EncryptedPassword { get; }
        }
    }
}