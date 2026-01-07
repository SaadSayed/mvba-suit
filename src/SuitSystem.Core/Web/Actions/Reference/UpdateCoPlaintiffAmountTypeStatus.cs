using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateCoPlaintiffAmountTypeStatus : RequestHandler<UpdateCoPlaintiffAmountTypeStatus.Request, SavedModelWithStringId>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCoPlaintiffAmountTypeStatus(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SavedModelWithStringId Update(CommonCoPlaintiffAmountType commonCoPlaintiffAmountType, bool requestInactive)
        {
            commonCoPlaintiffAmountType.Inactive = requestInactive;
            var alert = _mediator.SaveToSqlServer(commonCoPlaintiffAmountType);
            return new SavedModelWithStringId(commonCoPlaintiffAmountType.Id.ToString(), alert);
        }

        protected override SavedModelWithStringId Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SavedModelWithStringId(null, alert);
            }

            var commonCoPlaintiffAmountType = _mediator.GetCommonCoPlaintiffAmountType(request.Id); // checked

            return Update(commonCoPlaintiffAmountType, request.Inactive);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SavedModelWithStringId>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonCoPlaintiffAmountType))]
            public string Id { get; set; } = "";
            public bool Inactive { get; set; }
        }
    }
}