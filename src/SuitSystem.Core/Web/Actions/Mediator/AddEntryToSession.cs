using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Web.Actions.Mediator
{

	[UsedImplicitly]
	public sealed class AddEntryToSession : RequestHandler<AddEntryToSession.Request>
	{

		private readonly IRavenDbSaveService _ravenDbSaveService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public AddEntryToSession(
			IRavenDbSaveService ravenDbSaveService,
			IMediator mediator)
		{
			_ravenDbSaveService = ravenDbSaveService;
			_mediator = mediator;
		}

		protected override void Handle(Request request)
		{
			var user = _mediator.CurrentUser();
			var item = new UserSessionInfo
			{
				Id = $"UserSessionInfo_{user.LoginName}_{request.Key}",
				UserId = user.Id,
				UserLogin = user.LoginName,
				Key = request.Key,
				Data = request.Value
			};
			_ravenDbSaveService.Save(item);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(string key, object value)
            {
                Key = key;
                Value = value;
            }

            public string Key { get; }
            public object Value { get; }
        }
    }
}