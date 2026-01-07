using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCommonServicePartyReact : RequestHandler<PopulateCommonServicePartyReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonServicePartyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateCommonServicePartyFieldsReact source, CommonServiceParty commonServiceParty)
        {
            if (!source.IsValid<CommonServiceParty>(out var alert))
            {
                return alert;
            }

            {
                commonServiceParty.ServicePartyType = ServicePartyType.GetFor(source.ServicePartyTypeKey); // checked
            }

            commonServiceParty.Description = source.Description;
            commonServiceParty.ServiceAddress = _mediator.Send(new ConvertToAddressWithCountryAndCounty.Request(source.ServiceAddress)).Result;
            commonServiceParty.ServiceParty = source.ServiceParty.EmptyToNull();

            return Alert.Empty();
        }
        
        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CommonServiceParty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateCommonServicePartyFieldsReact source, CommonServiceParty commonServiceParty)
            {
                CommonServiceParty = commonServiceParty;
                Source = source;
            }

            public CommonServiceParty CommonServiceParty { get; }
            public IHavePopulateCommonServicePartyFieldsReact Source { get; }
        }
    }
}