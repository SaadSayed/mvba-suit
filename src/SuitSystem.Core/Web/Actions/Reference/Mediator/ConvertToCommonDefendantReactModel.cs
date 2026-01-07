using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonDefendantReactModel : RequestHandler<ConvertToCommonDefendantReactModel.Request, CommonDefendantReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonDefendantReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonDefendantReactModel Convert(CommonDefendant source)
        {
            var defendantType = source.DefendantType;
            var capacity = source.Capacity;
            var serviceType = source.ServiceType;
            var servicePartyType = source.ServicePartyType;
            var secretaryOfStateType = source.SecretaryOfStateType;
            var businessStatus = source.BusinessStatus ?? BusinessStatus.GetDefault();
            var businessState = source.BusinessState;

            var commonDefendantModel = new CommonDefendantReactModel
            {
                Id = source.Id.ToString(),
                Name = source.Name,
                Description = source.Description,
                Alias = source.Alias ?? "",
                Information = source.Information ?? "",
                LienReference = source.LienReference ?? "",
                SpecialInstructions = source.SpecialInstructions ?? "",
                DefendantType = new KeyAndDescriptionReactModel(defendantType),
                Capacity = new KeyAndDescriptionReactModel(capacity),
                BusinessStatus = new KeyAndDescriptionReactModel(businessStatus),
                BusinessIncorporationState = businessState is null ? new KeyAndDescriptionReactModel() : new KeyAndDescriptionReactModel(businessState),
                ServiceType = new KeyAndDescriptionReactModel(serviceType),
                ServicePartyType = new KeyAndDescriptionReactModel(servicePartyType),
                CommonServiceParty = source.CommonServiceParty is null ? new KeyAndDescriptionReactModel() : new KeyAndDescriptionReactModel(source.CommonServiceParty),
                ServiceParty = source.ServiceParty ?? "",
                SecretaryOfStateType = new KeyAndDescriptionReactModel(secretaryOfStateType),
                MailingAddress = _mediator.Send(new ConvertToReactGlobalAddressModel.Request(source.MailingAddress)).Result,
                Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result,
                ServiceAddress = _mediator.Send(new ConvertToReactGlobalAddressModelWithCounty.Request(source.ServiceAddress)).Result,
                HasMailingAddress = !string.IsNullOrEmpty(source.MailingAddress?.Street) && !string.IsNullOrEmpty(source.MailingAddress?.City),
                CanDownloadLabel = source.MailingAddress.CanPrintLabel() || source.ServiceAddress.CanPrintLabel()
            };
            return commonDefendantModel;
        }

        protected override CommonDefendantReactModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonDefendantReactModel>
        {
            public Request(CommonDefendant source)
            {
                Source = source;
            }

            public CommonDefendant Source { get; }
        }
    }
}