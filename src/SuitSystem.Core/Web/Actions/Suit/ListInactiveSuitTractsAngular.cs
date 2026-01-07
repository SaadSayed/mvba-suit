using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ListInactiveSuitTractsAngular : RequestHandler<ListInactiveSuitTractsAngular.Request, ListModel<TractListItemAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListInactiveSuitTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ListModel<TractListItemAngularModel> Edit(Case @case)
        {
            var items = @case.Tracts
                .Where(x => x.Inactive)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetTractListItemModel)
                .ToList();
            return new ListModel<TractListItemAngularModel>(items)
            {
                IsDeactivated = @case.Inactive
            };
        }

        private static TractListItemAngularModel GetTractListItemModel(Tract x)
        {
            return new TractListItemAngularModel
            {
                Id = x.Id.ToString(),
                CaseId = x.Case.Id,
                TractNumber = x.DisplayOrderNumber,
                AccountNumber = x.AccountNumber,
                LegalDescription = x.LegalDescription
            };
        }

        protected override ListModel<TractListItemAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel<TractListItemAngularModel>(null, alert);
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Edit(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<TractListItemAngularModel>>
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