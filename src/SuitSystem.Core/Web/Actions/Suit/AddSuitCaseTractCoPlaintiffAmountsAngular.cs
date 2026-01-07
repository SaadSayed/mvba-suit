using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class AddSuitCaseTractCoPlaintiffAmountsAngular : RequestHandler<AddSuitCaseTractCoPlaintiffAmountsAngular.Request, AddAmountModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSuitCaseTractCoPlaintiffAmountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AddAmountModel Add(TractCoPlaintiff tractCoPlaintiff, int taxYear)
        {
            var remainingCommonCoPlaintiffAmountTypes = _mediator.Send(new GetRemainingCoPlaintiffAmountsToAddInTractCoPlaintiff.Request(tractCoPlaintiff, taxYear)).Result;
            if (!remainingCommonCoPlaintiffAmountTypes.Any())
            {
                return new AddAmountModel
                {
                    Alert = Alert.Failure($"There are no co-plaintiff amounts to add for the year {taxYear}")
                };
            }

            return new AddAmountModel
            {
                TractCoPlaintiffId = tractCoPlaintiff.Id,
                // ReSharper disable once PossibleInvalidOperationException
                Year = taxYear,
                Amounts = remainingCommonCoPlaintiffAmountTypes
                    .Select(x => GetTractCoPlaintiffAmountModel2(x, taxYear))
                    .ToList()
            };
        }

        private static TractCoPlaintiffAmountModel2 GetTractCoPlaintiffAmountModel2(CommonCoPlaintiffAmountType amountType, int taxYear)
        {
            return new TractCoPlaintiffAmountModel2
            {
                AmountTypeId = amountType.Id,
                Year = taxYear,
                AmountTypeName = amountType.Description,
                // ReSharper disable once PossibleInvalidOperationException
                DelinquencyDate = new DateTime(taxYear, 1, 1)
            };
        }

        protected override AddAmountModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AddAmountModel
                {
                    Alert = alert
                };
            }

            var tractCoPlaintiff = _mediator.GetTractCoPlaintiff(request.TractCoPlaintiffId); // checked
            var taxYear = request.Year.GetYear(); // checked

            return Add(tractCoPlaintiff, taxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddAmountModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string Year { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(TractCoPlaintiff))]
            public string TractCoPlaintiffId { get; set; } = "";
        }
    }
}