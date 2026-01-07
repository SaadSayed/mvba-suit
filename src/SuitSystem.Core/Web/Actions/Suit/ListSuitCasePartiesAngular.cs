using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ListSuitCasePartiesAngular : RequestHandler<ListSuitCasePartiesAngular.Request, ListModel<PartyListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSuitCasePartiesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ListModel<PartyListItemModel> Edit(Case @case, SuitCaseEntityType entityType)
        {
            var items = @case.Parties
                .Where(x => !x.Inactive)
                .Where(x => x.PartyType == entityType)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetPartyListItemModel)
                .ToList();
            return new ListModel<PartyListItemModel>(items)
            {
                IsDeactivated = @case.Inactive
            };
        }

        private static PartyListItemModel GetPartyListItemModel(Party x)
        {
            return new PartyListItemModel
            {
                Id = x.Id.ToString(),
                CaseId = x.Case.Id,
                DisplayOrderNumber = x.DisplayOrderNumber,
                Name = x.Name
            };
        }

        protected override ListModel<PartyListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel<PartyListItemModel>(null, alert);
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Edit(@case, request.EntityType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<PartyListItemModel>>
        {
            public Request(string caseIdOrKey, SuitCaseEntityType entityType)
            {
                CaseIdOrKey = caseIdOrKey;
                EntityType = entityType;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
            [TsNotNull, NotNull]
            public SuitCaseEntityType EntityType { get; }
        }
    }
}