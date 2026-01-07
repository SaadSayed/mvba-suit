using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class OrderCases : RequestHandler<OrderCases.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public OrderCases(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Order(WorkingSet workingSet, SortOrder sortOrder, OrderDirection orderDirection)
        {
            var caseSet = (CaseSet)workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);

            if (caseSet is null)
            {
                return Alert.Failure("Cannot find the working set in the system. Please refresh the page and try again");
            }

            var displayOrderModel = new DisplayOrderModel
            {
                Id = caseSet.Id
            };
            if (sortOrder == SortOrder.CauseNumber)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending
                    ? caseSet.Cases.OrderByDescending(x => x.Case.CauseNumberWithFallBackControlNumber)
                    : caseSet.Cases.OrderBy(x => x.Case.CauseNumberWithFallBackControlNumber)).Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.DateFiled)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending
                        ? caseSet.Cases.OrderByDescending(x => x.Case.DateFiledWithFallBackDateCreated).ThenByDescending(x => x.Case.CauseNumberWithFallBackControlNumber)
                        : caseSet.Cases.OrderBy(x => x.Case.DateFiledWithFallBackDateCreated).ThenBy(x => x.Case.CauseNumberWithFallBackControlNumber))
                    .Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.JudgmentDate)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending
                        ? caseSet.Cases.OrderByDescending(x => x.Case.JudgmentDate).ThenByDescending(x => x.Case.DateFiledWithFallBackDateCreated).ThenByDescending(x => x.Case.CauseNumberWithFallBackControlNumber)
                        : caseSet.Cases.OrderBy(x => x.Case.JudgmentDate).ThenBy(x => x.Case.DateFiledWithFallBackDateCreated).ThenBy(x => x.Case.CauseNumberWithFallBackControlNumber))
                    .Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.DefendantStyling)
            {
                displayOrderModel.SortOrder = (orderDirection == OrderDirection.Descending
                        ? caseSet.Cases.OrderByDescending(x => x.Case.DefendantStyling)
                        : caseSet.Cases.OrderBy(x => x.Case.DefendantStyling))
                    .Select(x => x.Id).ToList();
            }

            caseSet.Cases.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < displayOrderModel.SortOrder.Count; i++)
            {
                var caseSetCase = caseSet.Cases.FirstOrDefault(y => y.Id == displayOrderModel.SortOrder[i]);
                if (!(caseSetCase is null))
                {
                    caseSetCase.DisplayOrderNumber = i + 1;
                }
            }

            var alert = _mediator.SaveToSqlServer(caseSet);
            return alert.IsSuccess() ? Alert.Success($"Cases were successfully ordered by {sortOrder.Description}") : alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var workingSet = _mediator.GetWorkingSet(request.Id); // checked
            var sortOrder = SortOrder.GetFor(request.SortOrder); // checked
            var orderDirection = OrderDirection.GetFor(request.OrderDirection); // checked

            return Order(workingSet, sortOrder, orderDirection);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(SortOrder))]
            public string SortOrder { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(OrderDirection))]
            public string OrderDirection { get; set; } = "";
        }
    }
}