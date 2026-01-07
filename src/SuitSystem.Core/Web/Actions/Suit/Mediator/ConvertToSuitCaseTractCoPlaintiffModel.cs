using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseTractCoPlaintiffModel : RequestHandler<ConvertToSuitCaseTractCoPlaintiffModel.Request, TractCoPlaintiffModel2>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseTractCoPlaintiffModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private TractCoPlaintiffModel2 Convert(TractCoPlaintiff source)
        {
            var model = Convert(source.Tract);
            model.Id = source.Id;
            model.AccountNumber = source.AccountNumber;
            model.CommonCoPlaintiff = new DropDownListModel
            {
                SelectedValue = new KeyValue(source.CommonCoPlaintiff.Id, source.CommonCoPlaintiff.Name),
                Values = source.Tract.TractCoPlaintiffs.Select(x => x.CommonCoPlaintiff).OrderBy(x => x.Name).Select(x => new KeyValue(x.Id, x.Name)).ToList()
            };
            model.TractCoPlaintiffAmounts = GetTractCoPlaintiffAmounts(source);
            var validations = _validationService.For<TractCoPlaintiff, TractCoPlaintiffModel2>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            model.CanBeDeleted = !source.TractCoPlaintiffAmounts.Any();
            model.IsDeactivated = source.Tract.HasBeenDismissed;
            model.Request = new AmountRequestModel
            {
                TractCoPlaintiffId = model.Id
            };
            var requestValidations = _validationService.For<AmountRequestModel, AmountRequestModel>().GetValidations(model.Request);
            model.Request.Validation = new ValidationModel(requestValidations);
            return model;
        }

        private IList<TractCoPlaintiffAmountModel2> GetTractCoPlaintiffAmounts(TractCoPlaintiff source)
        {
            var tractCoPlaintiffs =
                _mediator.Send(new CalculateCoPlaintiffAmounts.Request(source.TractCoPlaintiffAmounts)).Result
                    .Select(GetTractCoPlaintiffAmountModel2)
                    .ToList();

            return _mediator.Send(new GetSuitCaseTractCoPlaintiffTotals.Request(tractCoPlaintiffs)).Result;
        }

        private static TractCoPlaintiffAmountModel2 GetTractCoPlaintiffAmountModel2(CalculatedTractCoPlaintiffAmountModel x)
        {
            return new TractCoPlaintiffAmountModel2
            {
                Id = x.Id,
                AmountTypeId = x.AmountTypeId,
                AmountTypeName = x.AmountTypeName,
                Year = x.Year,
                BaseAmount = x.BaseAmount,
                InterestDue = x.InterestDue,
                PenaltyDue = x.PenaltyDue,
                FeeDue = x.FeeDue,
                TotalDue = x.TotalDue,
                DelinquencyDate = x.DelinquencyDate
            };
        }

        private TractCoPlaintiffModel2 Convert(Tract source)
        {
            var model = new TractCoPlaintiffModel2
            {
                TractId = source.Id,
                CommonCoPlaintiff = new DropDownListModel
                {
                    Values = _mediator.Send(new GetCaseCoPlaintiffsWithoutAmounts.Request(source.Case, source)).Result.OrderBy(x => x.Name).Select(x => new KeyValue(x.Id, x.Name)).ToList()
                },
                HasJudgment = source.Case.HasJudgment,
                CaseDetails = source.Case.GetCaseDetails()
            };
            if (model.HasJudgment)
            {
                model.NoNewCoPlaintiffAlert = Alert.Failure("New Tract Co-Plaintiffs cannot be added because the Case has a Judgment Date.");
            }

            return model;
        }

        protected override TractCoPlaintiffModel2 Handle(Request request)
        {
            if (!(request.TractCoPlaintiff is null))
            {
                return Convert(request.TractCoPlaintiff);
            }

            return Convert(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractCoPlaintiffModel2>
        {
            public Request(TractCoPlaintiff tractCoPlaintiff)
            {
                TractCoPlaintiff = tractCoPlaintiff;
            }

            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
            public TractCoPlaintiff TractCoPlaintiff { get; }
        }
    }
}