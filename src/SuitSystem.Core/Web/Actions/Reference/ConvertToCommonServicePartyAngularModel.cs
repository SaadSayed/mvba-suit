using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ConvertToCommonServicePartyAngularModel : RequestHandler<ConvertToCommonServicePartyAngularModel.Request, CommonServicePartyAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonServicePartyAngularModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private CommonServicePartyAngularModel Convert(CommonServiceParty source = null)
        {
            var commonServicePartyModel = new CommonServicePartyAngularModel
            {
                ServicePartyType = _mediator.Send(new GetServicePartyTypesDropDownList.Request()).Result,
                ServiceAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source?.ServiceAddress, false)).Result
            };
            if (!(source is null))
            {
                commonServicePartyModel.CanDownloadLabel = source.ServiceAddress.CanPrintLabel();
                commonServicePartyModel.Id = source.Id;
                commonServicePartyModel.Description = source.Description;
                commonServicePartyModel.ServiceParty = source.ServiceParty;
                var servicePartyType = source.ServicePartyType.OrDefault();
                commonServicePartyModel.ServicePartyType.SelectedValue = GetServicePartyTypesDropDownList.GetItem(servicePartyType);
            }

            var validations = _validationService.For<CommonServiceParty, CommonServicePartyAngularModel>().GetValidations(commonServicePartyModel);
            commonServicePartyModel.Validation = new ValidationModel(validations);
            return commonServicePartyModel;
        }

        protected override CommonServicePartyAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonServicePartyAngularModel>
        {
            public Request([CanBeNull] CommonServiceParty source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public CommonServiceParty Source { get; }
        }
    }
}