using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSuitCaseCoPlaintiff : RequestHandler<PopulateSuitCaseCoPlaintiff.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSuitCaseCoPlaintiff(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateSuitCoPlaintiffFields source, Party party)
        {
            if (!source.IsValid<Party>(out var alert))
            {
                return alert;
            }

            party.PartyType = SuitCaseEntityType.CoPlaintiff;
            party.ClientType = ClientType.NonMvbaClient;
            // ReSharper disable once PossibleNullReferenceException
            party.CoPlaintiff = _mediator.TryGetCommonCoPlaintiff(source.CoPlaintiff.SelectedValue.Id); // checked
            party.Name = party.CoPlaintiff?.Name ?? "";

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateSuitCoPlaintiffFields source, Party party)
            {
                Source = source;
                Party = party;
            }

            public IHavePopulateSuitCoPlaintiffFields Source { get; }
            public Party Party { get; }
        }
    }
}