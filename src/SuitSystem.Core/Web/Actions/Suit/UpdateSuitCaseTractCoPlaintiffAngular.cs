using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateSuitCaseTractCoPlaintiffAngular : RequestHandler<UpdateSuitCaseTractCoPlaintiffAngular.Request, AngularResponseModel<TractCoPlaintiffModel2>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCaseTractCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<TractCoPlaintiffModel2> Update(TractCoPlaintiff tractCoPlaintiff, IHaveUpdateTractCoPlaintiffFields request)
        {
            if (tractCoPlaintiff.Tract.HasBeenDismissed)
            {
                return new AngularResponseModel<TractCoPlaintiffModel2>(null, Alert.Failure("Cannot save a tract Co-Plaintiff that has been dismissed."));
            }

            var populateAlert = _mediator.Send(new PopulateSuitCaseTractCoPlaintiff.Request(request, tractCoPlaintiff)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<TractCoPlaintiffModel2>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(tractCoPlaintiff);
            if (alert.IsSuccess() && ((!(request.TractCoPlaintiffAmounts is null) && request.TractCoPlaintiffAmounts.Any()) || (!(request.AddTractCoPlaintiffAmounts is null) && request.AddTractCoPlaintiffAmounts.Any())))
            {
                return SaveAmounts(request.TractCoPlaintiffAmounts??new List<TractCoPlaintiffAmountModel2>(), request.AddTractCoPlaintiffAmounts??new List<TractCoPlaintiffAmountModel2>(), tractCoPlaintiff);
            }

            var model = _mediator.Send(new ConvertToSuitCaseTractCoPlaintiffModel.Request(tractCoPlaintiff)).Result;
            alert = alert.BuildAlert<TractCoPlaintiff>(Operation.Save);
            return new AngularResponseModel<TractCoPlaintiffModel2>(model, alert);
        }

        private AngularResponseModel<TractCoPlaintiffModel2> SaveAmounts(IList<TractCoPlaintiffAmountModel2> requestTractCoPlaintiffAmounts, IList<TractCoPlaintiffAmountModel2> requestAddTractCoPlaintiffAmounts, TractCoPlaintiff tractCoPlaintiff)
        {
            if (requestTractCoPlaintiffAmounts.Any() && requestTractCoPlaintiffAmounts.Select(x => x.BaseAmount).All(x => x == 0))
            {
                return new AngularResponseModel<TractCoPlaintiffModel2>(null, Alert.Failure("Base Amounts are all zero. No amounts are added."));
            }

            var errorCommonCoPlaintiffAmountTypes = AddAmounts(tractCoPlaintiff, requestTractCoPlaintiffAmounts.Where(x => !x.IsTotal && !x.IsSubTotal).ToList());
            var errorAddCommonCoPlaintiffAmountTypes = AddAmounts(tractCoPlaintiff, requestAddTractCoPlaintiffAmounts);
            if (errorAddCommonCoPlaintiffAmountTypes.Any())
            {
                errorAddCommonCoPlaintiffAmountTypes.AddRange(errorAddCommonCoPlaintiffAmountTypes);
            }

            Alert alert;
            TractCoPlaintiffModel2 model = null;
            if (errorCommonCoPlaintiffAmountTypes.Count > 0)
            {
                alert = Alert.Failure($"Few common co-plaintiff amount types failed to save: {errorCommonCoPlaintiffAmountTypes.CombineAsEnglishSentence()}");
            }
            else
            {
                alert = Alert.Success("Co-Plaintiff with amounts was successfully saved.");
                model = _mediator.Send(new ConvertToSuitCaseTractCoPlaintiffModel.Request(tractCoPlaintiff)).Result;
            }

            return new AngularResponseModel<TractCoPlaintiffModel2>(model, alert);
        }

        private List<string> AddAmounts(TractCoPlaintiff coPlaintiff, IEnumerable<TractCoPlaintiffAmountModel2> tractCoPlaintiffAmountModels)
        {
            var errorCommonCoPlaintiffAmountTypes = new List<string>();
            foreach (var amount in tractCoPlaintiffAmountModels)
            {
                if (amount.BaseAmount == 0)
                {
                    continue;
                }

                var tractCoPlaintiffAmount = _mediator.Send(new ConvertToSuitCaseTractCoPlaintiffAmount.Request(amount, coPlaintiff)).Result;
                var alert = _mediator.SaveToSqlServer(tractCoPlaintiffAmount);
                if (alert.IsSuccess())
                {
                    coPlaintiff.TractCoPlaintiffAmounts.Add(tractCoPlaintiffAmount);
                }
                else
                {
                    errorCommonCoPlaintiffAmountTypes.Add(tractCoPlaintiffAmount.CommonCoPlaintiffAmountType.Description);
                }
            }

            return errorCommonCoPlaintiffAmountTypes;
        }

        protected override AngularResponseModel<TractCoPlaintiffModel2> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<TractCoPlaintiffModel2>(null, alert);
            }

            var tractCoPlaintiff = _mediator.GetTractCoPlaintiff(request.Id); // checked

            return Update(tractCoPlaintiff, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<TractCoPlaintiffModel2>>, IHaveUpdateTractCoPlaintiffFields
        {
            [TsNull]
            public IList<TractCoPlaintiffAmountModel2> AddTractCoPlaintiffAmounts { get; set; }
            [TsNull]
            public IList<TractCoPlaintiffAmountModel2> TractCoPlaintiffAmounts { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId CommonCoPlaintiff { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(TractCoPlaintiff))]
            public string Id { get; set; } = "";
        }
    }
}