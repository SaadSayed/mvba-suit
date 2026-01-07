using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCommonServicePartyAngular : RequestHandler<PopulateCommonServicePartyAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonServicePartyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateCommonServicePartyFieldsAngular source, CommonServiceParty commonServiceParty)
        {
            if (!source.IsValid<CommonServiceParty>(out var alert))
            {
                return alert;
            }

            {
                commonServiceParty.ServicePartyType = ServicePartyType.GetFor(source.ServicePartyType.SelectedValue?.Key); // checked
            }

            commonServiceParty.Description = source.Description;
            commonServiceParty.ServiceAddress = _mediator.Send(new ConvertToAddressWithCountryAndCounty.Request(source.ServiceAddress)).Result;

            return Alert.Empty();
        }
        
        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CommonServiceParty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateCommonServicePartyFieldsAngular source, CommonServiceParty commonServiceParty)
            {
                CommonServiceParty = commonServiceParty;
                Source = source;
            }

            public CommonServiceParty CommonServiceParty { get; }
            public IHavePopulateCommonServicePartyFieldsAngular Source { get; }
        }
    }
}