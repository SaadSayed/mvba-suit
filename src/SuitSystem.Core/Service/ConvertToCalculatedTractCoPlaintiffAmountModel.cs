using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ConvertToCalculatedTractCoPlaintiffAmountModel : RequestHandler<ConvertToCalculatedTractCoPlaintiffAmountModel.Request, CalculatedTractCoPlaintiffAmountModel>
    {
        private static CalculatedTractCoPlaintiffAmountModel Convert(TractCoPlaintiffAmount tractCoPlaintiffAmount)
        {
            var calculatedTractCoPlaintiffAmountTypeModel = new CalculatedTractCoPlaintiffAmountModel
            {
                BaseAmount = tractCoPlaintiffAmount.BaseAmount,
                FeeDue = tractCoPlaintiffAmount.CollectionFee,
                Id = tractCoPlaintiffAmount.Id,
                InterestDue = tractCoPlaintiffAmount.InterestDue,
                PenaltyDue = tractCoPlaintiffAmount.PenaltyDue,
                AmountTypeName = tractCoPlaintiffAmount.CommonCoPlaintiffAmountType.Description,
                AmountTypeId = tractCoPlaintiffAmount.CommonCoPlaintiffAmountType.Id,
                Inactive = tractCoPlaintiffAmount.CommonCoPlaintiffAmountType.Inactive,
                Year = tractCoPlaintiffAmount.Year,
                TotalDue = tractCoPlaintiffAmount.BaseAmount + tractCoPlaintiffAmount.CollectionFee + tractCoPlaintiffAmount.PenaltyDue + tractCoPlaintiffAmount.InterestDue
            };
            return calculatedTractCoPlaintiffAmountTypeModel;
        }

        protected override CalculatedTractCoPlaintiffAmountModel Handle(Request request)
        {
            return Convert(request.TractCoPlaintiffAmount);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<CalculatedTractCoPlaintiffAmountModel>
        {
            public Request(TractCoPlaintiffAmount tractCoPlaintiffAmount)
            {
                TractCoPlaintiffAmount = tractCoPlaintiffAmount;
            }

            public TractCoPlaintiffAmount TractCoPlaintiffAmount { get; }
        }
    }
}