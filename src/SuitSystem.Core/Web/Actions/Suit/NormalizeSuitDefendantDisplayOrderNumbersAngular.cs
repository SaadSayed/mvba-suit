using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class NormalizeSuitDefendantDisplayOrderNumbersAngular : RequestHandler<NormalizeSuitDefendantDisplayOrderNumbersAngular.Request, Alert>
    {
        private readonly IDisplayOrderService _displayOrderService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeSuitDefendantDisplayOrderNumbersAngular(
            IDisplayOrderService displayOrderService,
            IMediator mediator)
        {
            _displayOrderService = displayOrderService;
            _mediator = mediator;
        }

        private Alert NormalizeDefendantDisplayOrderNumbers(Case @case, IList<int> requestSortOrder)
        {
            _displayOrderService.ReAssignDisplayOrder(requestSortOrder, @case.Defendants);

            var notification = _mediator.SaveToSqlServer(@case);
            return notification.ToAlert("Defendants were successfully ordered");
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
                var defendant = _mediator.GetDefendant(id); // checked
                ids.Add(defendant.Id);
            }

            return NormalizeDefendantDisplayOrderNumbers(@case, ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Defendant)), ValidationFieldLabel("Defendant")]
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}