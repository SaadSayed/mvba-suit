using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service.Mediator
{


	[UsedImplicitly]
	public sealed class RemoveEntryFromSession : RequestHandler<RemoveEntryFromSession.Request>
	{

		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRavenDbSaveService _ravenDbSaveService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public RemoveEntryFromSession(
			IRavenDbRepository ravenDbRepository,
			IRavenDbSaveService ravenDbSaveService,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_ravenDbSaveService = ravenDbSaveService;
			_mediator = mediator;
		}

		protected override void Handle(Request request)
		{
			try
			{
				var user = _mediator.CurrentUser();
				UserSessionInfoRow item;
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var results = session.Query<UserSessionInfoRow, UserSessionInfoIndex>()
						.Customize(x => x.WaitForNonStaleResults())
						.Where(x => x.UserLogin == user.LoginName && x.Key == request.Key)
						.ToList();
					if (!results.Any())
					{
						return;
					}
					item = results.FirstOrDefault();
				}

				if (!(item is null))
				{
					_ravenDbSaveService.Delete<UserSessionInfo>(item.Id);
				}
			}
			catch
			{
				aeridyAndDeveloperLogger.Error("The Session doesn't contain a key named '" + request.Key + "' -- remove");
			}
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(string key)
            {
                Key = key;
            }

            public string Key { get; }
        }
    }
}