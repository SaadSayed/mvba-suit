using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

using Attorney = SuitSystem.Core.Service.eFileTexas.Model.Attorney;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class QueueUpdateServiceContactInfo : RequestHandler<QueueUpdateServiceContactInfo.Request>
	{

		private readonly IMediator _mediator;
		private readonly IRavenDbMessageRepository _messageRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public QueueUpdateServiceContactInfo(
			IMediator mediator,
			IRavenDbMessageRepository messageRepository)
		{
			_mediator = mediator;
			_messageRepository = messageRepository;
		}

		private void Exec(Case @case)
		{
			var now = _mediator.CurrentDateTime();
			var loginName = _mediator.CurrentUser().LoginName;
			foreach (var nonMvbaAttorney in @case.Answers.Select(x => x.Attorney)
				.Concat(@case.Parties.Select(x => x.ExternalAttorney))
				.Where(x => !(x?.EFileTexasServiceContactGuid is null))
				// ReSharper disable once PossibleInvalidOperationException
				.Where(x => (now - x.EFileTexasServiceContactLastUpdated.Value).TotalDays > 1)
				.GroupBy(x => x.EFileTexasServiceContactGuid)
				.Select(x => x.First()))
			{
				var attorney = new Attorney
				{
					BarNumber = nonMvbaAttorney.BarNumber,
					ServiceContactGuid = nonMvbaAttorney.EFileTexasServiceContactGuid
				};
				_messageRepository.Save(new UpdateServiceContactInfoAsync.Request(attorney), loginName);
			}
        }
        protected override void Handle(Request request)
        {
            Exec(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}