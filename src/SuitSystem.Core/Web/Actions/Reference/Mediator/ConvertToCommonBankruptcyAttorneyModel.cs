using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonBankruptcyAttorneyModel : RequestHandler<ConvertToCommonBankruptcyAttorneyModel.Request, CommonBankruptcyAttorneyModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonBankruptcyAttorneyModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonBankruptcyAttorneyModel Convert(CommonBankruptcyAttorney source = null)
        {
            var bankruptcyAttorneyModel = new CommonBankruptcyAttorneyModel
            {
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source?.Address)).Result
            };
            if (!(source is null))
            {
                bankruptcyAttorneyModel.CanDownloadLabel = source.Address.CanPrintLabel();
                bankruptcyAttorneyModel.Id = source.Id.ToString();
                bankruptcyAttorneyModel.Name = source.Name;
                bankruptcyAttorneyModel.FirmName = source.FirmName ?? "";
                bankruptcyAttorneyModel.Email = source.Email ?? "";
                bankruptcyAttorneyModel.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result;
                bankruptcyAttorneyModel.Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Fax)).Result;
            }

            return bankruptcyAttorneyModel;
        }

        protected override CommonBankruptcyAttorneyModel Handle(Request request)
        {
            return Convert(request.CommonBankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonBankruptcyAttorneyModel>
        {
            public Request(CommonBankruptcyAttorney commonBankruptcyAttorney = null)
            {
                CommonBankruptcyAttorney = commonBankruptcyAttorney;
            }

            public CommonBankruptcyAttorney CommonBankruptcyAttorney { get; }
        }
    }
}