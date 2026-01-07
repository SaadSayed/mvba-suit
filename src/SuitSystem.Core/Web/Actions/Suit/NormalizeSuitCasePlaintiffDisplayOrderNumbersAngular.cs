using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class NormalizeSuitCasePlaintiffDisplayOrderNumbersAngular : RequestHandler<NormalizeSuitCasePlaintiffDisplayOrderNumbersAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeSuitCasePlaintiffDisplayOrderNumbersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Normalize(int caseId, IReadOnlyCollection<int> ids)
        {
            return _mediator.Send(new NormalizeSuitPartyDisplayOrderNumbers.Request(caseId, ids, SuitCaseEntityType.Plaintiff)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            var ids = new List<int>();
            foreach (var id in request.SortOrder)
            {
                var party = _mediator.GetParty(id); // checked
                if (party.PartyType != SuitCaseEntityType.Plaintiff)
                {
                    return Alert.Failure("Party with id " + id + " is not a " + SuitCaseEntityType.Plaintiff.Description);
                }

                ids.Add(party.Id);
            }

            return Normalize(@case.Id, ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Party)), ValidationFieldLabel("Plaintiff")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}