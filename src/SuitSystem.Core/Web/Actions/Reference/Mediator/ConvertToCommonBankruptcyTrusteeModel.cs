using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonBankruptcyTrusteeModel : RequestHandler<ConvertToCommonBankruptcyTrusteeModel.Request, CommonBankruptcyTrusteeModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonBankruptcyTrusteeModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        private CommonBankruptcyTrusteeModel Convert(CommonBankruptcyTrustee source = null)
        {
            var trusteeModel = new CommonBankruptcyTrusteeModel
            {
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source?.Address)).Result
            };
            if (!(source is null))
            {
                trusteeModel.CanDownloadLabel = source.Address.CanPrintLabel();
                trusteeModel.Id = source.Id.ToString();
                trusteeModel.Name = source.Name;
                trusteeModel.Email = source.Email ?? "";
                trusteeModel.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result;
                trusteeModel.Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Fax)).Result;
            }

            return trusteeModel;
        }

        protected override CommonBankruptcyTrusteeModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonBankruptcyTrusteeModel>
        {
            public Request(CommonBankruptcyTrustee source = null)
            {
                Source = source;
            }

            public CommonBankruptcyTrustee Source { get; }
        }
    }
}