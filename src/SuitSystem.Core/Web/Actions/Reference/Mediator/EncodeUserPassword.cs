using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{

	[UsedImplicitly]
	public sealed class EncodeUserPassword : RequestHandler<EncodeUserPassword.Request, string>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public EncodeUserPassword(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		// ReSharper disable once SuggestBaseTypeForParameter
		private string Encode([NotNull] User user, [CanBeNull] string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return _mediator.Send(new EncryptString.Request(text, user.Id)).Result;
        }

        protected override string Handle(Request request)
        {
            return Encode(
                request.User,
                request.PlaintextPassword);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {

            [NotNull]
            public User User { get; }
            [CanBeNull]
            public string PlaintextPassword { get; }

            public Request([NotNull] User user, [CanBeNull] string plaintextPassword)
            {
                User = user;
                PlaintextPassword = plaintextPassword;
            }
        }
    }
}