using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCommonCoPlaintiffAmountType : RequestHandler<PopulateCommonCoPlaintiffAmountType.Request, Alert>
    {
        private static Alert Populate(IHavePopulateCoPlaintiffAmountTypeFields source, CommonCoPlaintiffAmountType commonCoPlaintiffAmountType)
        {
            if (!source.IsValid<CommonCoPlaintiffAmountType>(out var alert))
            {
                return alert;
            }

            commonCoPlaintiffAmountType.Description = source.Description;
            commonCoPlaintiffAmountType.Fee = source.Fee.GetDollarAmount();
            commonCoPlaintiffAmountType.Inactive = source.Inactive;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CommonCoPlaintiffAmountType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateCoPlaintiffAmountTypeFields Source { get; }
            public CommonCoPlaintiffAmountType CommonCoPlaintiffAmountType { get; }

            public Request(IHavePopulateCoPlaintiffAmountTypeFields source, CommonCoPlaintiffAmountType commonCoPlaintiffAmountType)
            {
                Source = source;
                CommonCoPlaintiffAmountType = commonCoPlaintiffAmountType;
            }
        }
    }
}