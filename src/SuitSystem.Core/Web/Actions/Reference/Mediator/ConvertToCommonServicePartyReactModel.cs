using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonServicePartyReactModel : RequestHandler<ConvertToCommonServicePartyReactModel.Request, CommonServicePartyReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonServicePartyReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonServicePartyReactModel Convert([NotNull] CommonServiceParty source)
        {
            var commonServicePartyModel = new CommonServicePartyReactModel
            {
                ServiceAddress = _mediator.Send(new ConvertToReactGlobalAddressModelWithCounty.Request(source.ServiceAddress)).Result,
                CanDownloadLabel = source.ServiceAddress.CanPrintLabel(),
                Description = source.Description,
                ServiceParty = source.ServiceParty ?? "",
                Id = source.Id.ToString()
            };
            var servicePartyType = source.ServicePartyType.OrDefault();
            commonServicePartyModel.ServicePartyType = new KeyAndDescriptionReactModel(servicePartyType);

            return commonServicePartyModel;
        }

        protected override CommonServicePartyReactModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonServicePartyReactModel>
        {
            public Request([NotNull] CommonServiceParty source)
            {
                Source = source;
            }

            [NotNull]
            public CommonServiceParty Source { get; }
        }
    }
}