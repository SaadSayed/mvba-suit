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
    public sealed class DeleteSuitCoPlaintiffByIdAngular : RequestHandler<DeleteSuitCoPlaintiffByIdAngular.Request, Alert>
    {
        public const string MessageCannotDeleteACoPlaintiffThatHasAmountsInTheCase = "Cannot delete a Co-Plaintiff that has Amounts in the case.";
        private const string MessageCannotDeleteACoPlaintiffThatHasAnAssociatedTract = "Cannot delete a Co-Plaintiff that has an associated Tract.";
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCoPlaintiffByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(Party party)
        {
            var @case = party.Case;
            var tractCoPlaintiff = @case.ActiveTracts
                .SelectMany(x => x.TractCoPlaintiffs)
                .FirstOrDefault(x => x.CommonCoPlaintiff == party.CoPlaintiff);
            if (!(tractCoPlaintiff is null))
            {
                var reason = tractCoPlaintiff.TractCoPlaintiffAmounts.Any()
                    ? MessageCannotDeleteACoPlaintiffThatHasAmountsInTheCase
                    : MessageCannotDeleteACoPlaintiffThatHasAnAssociatedTract;
                return Alert.Failure(reason);
            }

            var notification = _saveService.Delete<Party>(party.Id);
            if (notification.IsSuccess())
            {
                @case.Parties.Remove(party);
                _mediator.SaveToSqlServer(@case);
            }
            return notification.ToAlert("Co-Plaintiff was successfully deleted");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var party = _mediator.GetParty(request.PartyId); // checked
            if (party.PartyType != SuitCaseEntityType.CoPlaintiff)
            {
                return Alert.Failure("Party " + request.PartyId + " is not a " + SuitCaseEntityType.CoPlaintiff.Description);
            }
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