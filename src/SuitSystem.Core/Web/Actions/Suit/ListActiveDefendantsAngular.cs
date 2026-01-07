using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ListActiveDefendantsAngular : RequestHandler<ListActiveDefendantsAngular.Request, ListModel<DefendantListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListActiveDefendantsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ListModel<DefendantListItemModel> Edit(Case @case)
        {
            var items = @case.ActiveDefendants
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetDefendantListItemModel)
                .ToList();
            return new ListModel<DefendantListItemModel>(items)
            {
                IsDeactivated = @case.Inactive
            };
        }

        private static DefendantListItemModel GetDefendantListItemModel(Defendant x)
        {
            return new DefendantListItemModel
            {
                Id = x.Id.ToString(),
                CaseId = x.Case.Id,
                DisplayOrderNumber = x.DisplayOrderNumber,
                Name = x.GetDescriptionWithCapacity().ToString()
            };
        }

        protected override ListModel<DefendantListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel<DefendantListItemModel>
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Edit(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<DefendantListItemModel>>
        {
            public Request(string caseIdOrKey)
            {
                CaseIdOrKey = caseIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
        }
    }
}