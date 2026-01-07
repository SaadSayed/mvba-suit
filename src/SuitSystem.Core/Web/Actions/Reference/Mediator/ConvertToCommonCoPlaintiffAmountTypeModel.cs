using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonCoPlaintiffAmountTypeModel : RequestHandler<ConvertToCommonCoPlaintiffAmountTypeModel.Request, CoPlaintiffAmountTypeModel>
    {
        private static CoPlaintiffAmountTypeModel Convert(CommonCoPlaintiffAmountType source)
        {
            return new CoPlaintiffAmountTypeModel
            {
                Id = source.Id.ToString(),
                CoPlaintiffId = source.CommonCoPlaintiff.Id.ToString(),
                Description = source.Description,
                Fee = source.Fee.ToString(),
                Inactive = source.Inactive
            };
        }

        protected override CoPlaintiffAmountTypeModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CoPlaintiffAmountTypeModel>
        {
            public Request(CommonCoPlaintiffAmountType source)
            {
                Source = source;
            }

            public CommonCoPlaintiffAmountType Source { get; }
        }
    }
}