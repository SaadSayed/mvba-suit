using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteSuitCasePartyByIdAngular : RequestHandler<DeleteSuitCasePartyByIdAngular.Request, Alert>
    {
        public const string MessageCannotDeleteAPartyThatHasTaxRecordsInTheCase = "Cannot delete a Party that has Tax Records in the case.";
        public const string MessageCannotDeleteAsThereAreIntervenorTaxesAssociatedWithIt = "Cannot delete as there are intervenor taxes associated with it";
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCasePartyByIdAngular(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        public Alert Delete(Party party)
        {
            var @case = party.Case;
            var taxRecord = @case.ActiveTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .SelectMany(x => x.TractTaxRecords)
                .FirstOrDefault(x => x.Subjurisdiction == party.ClientSubjurisdiction);
            if (!(taxRecord is null))
            {
                return Alert.Failure(MessageCannotDeleteAPartyThatHasTaxRecordsInTheCase);
            }

            if (@case.Tracts.SelectMany(x => x.NonMvbaClients).Any(x => x.Party == party))
            {
                return Alert.Failure(MessageCannotDeleteAsThereAreIntervenorTaxesAssociatedWithIt);
            }

            _repository.Delete(party); // don't validate it
            @case.Parties.Remove(party);
            _mediator.SaveToSqlServer(@case);
            return Alert.Success($"{party.PartyType.Description} was successfully deleted");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var party = _mediator.GetParty(request.PartyId); // checked

            return Delete(party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string partyId)
            {
                PartyId = partyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Party))]
            public string PartyId { get; }
        }
    }
}