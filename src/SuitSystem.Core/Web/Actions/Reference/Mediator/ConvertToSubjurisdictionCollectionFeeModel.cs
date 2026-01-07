using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSubjurisdictionCollectionFeeModel : RequestHandler<ConvertToSubjurisdictionCollectionFeeModel.Request, SubjurisdictionCollectionFeeModel>
    {
        private static SubjurisdictionCollectionFeeModel Convert(SubjurisdictionCollectionFee subjurisdictionCollectionFee)
        {
            return new SubjurisdictionCollectionFeeModel
            {
                CollectionFeeRate = subjurisdictionCollectionFee.CollectionFeeRate,
                Id = subjurisdictionCollectionFee.Id,
                EffectiveYear = subjurisdictionCollectionFee.EffectiveYear,
                SubjurisdictionId = subjurisdictionCollectionFee.Subjurisdiction.Id,
            };
        }

        protected override SubjurisdictionCollectionFeeModel Handle(Request request)
        {
            return Convert(request.SubjurisdictionCollectionFee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubjurisdictionCollectionFeeModel>
        {
            public Request(SubjurisdictionCollectionFee subjurisdictionCollectionFee)
            {
                SubjurisdictionCollectionFee = subjurisdictionCollectionFee;
            }

            public SubjurisdictionCollectionFee SubjurisdictionCollectionFee { get; }
        }
    }
}