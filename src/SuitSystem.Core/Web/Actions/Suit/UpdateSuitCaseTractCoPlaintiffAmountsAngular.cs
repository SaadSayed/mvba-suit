using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateSuitCaseTractCoPlaintiffAmountsAngular : RequestHandler<UpdateSuitCaseTractCoPlaintiffAmountsAngular.Request, TractCoPlaintiffModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCaseTractCoPlaintiffAmountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TractCoPlaintiffModel2 Update(Request request)
        {
            var model = new TractCoPlaintiffModel2
            {
                AccountNumber = request.AccountNumber,
                HasJudgment = request.HasJudgment,
                CaseDetails = request.CaseDetails,
                NoNewCoPlaintiffAlert = request.NoNewCoPlaintiffAlert,
                CanBeDeleted = request.CanBeDeleted,
                IsDeactivated = request.IsDeactivated,
                AddTractCoPlaintiffAmounts = request.AddTractCoPlaintiffAmounts,
                Id = request.Id.ToInt32(),
                TractId = request.TractId.ToInt32(),
                TractCoPlaintiffAmounts = request.TractCoPlaintiffAmounts.Where(x => !x.IsSubTotal && !x.IsTotal).ToList()
            };
            model.TractCoPlaintiffAmounts = _mediator.Send(new GetSuitCaseTractCoPlaintiffTotals.Request(request.TractCoPlaintiffAmounts)).Result;

            model.TractCoPlaintiffAmounts.ForEach(x =>
            {
                if (x.BaseAmount.HasValue)
                {
                    x.TotalDue = x.BaseAmount.Value + x.FeeDue + x.InterestDue + x.PenaltyDue;
                }
            });

            return model;
        }

        protected override TractCoPlaintiffModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new TractCoPlaintiffModel2
                {
                    Alert = alert
                };
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractCoPlaintiffModel2>
        {
            public string AccountNumber { get; set; }
            [NotNull, ValidationType(FieldValidationType.Digits)]
            public string Id { get; set; } = "";
            public string CaseDetails { get; set; }
            [NotNull, ValidationType(FieldValidationType.Digits)]
            public string TractId { get; set; } = "";
            public bool HasJudgment { get; set; }
            public Alert NoNewCoPlaintiffAlert { get; set; }
            [NotNull]
            public IList<TractCoPlaintiffAmountModel2> TractCoPlaintiffAmounts { get; set; } = new List<TractCoPlaintiffAmountModel2>();
            [NotNull]
            public IList<TractCoPlaintiffAmountModel2> AddTractCoPlaintiffAmounts { get; set; } = new List<TractCoPlaintiffAmountModel2>();
            public bool CanBeDeleted { get; set; }
            public bool IsDeactivated { get; set; }
        }
    }
}