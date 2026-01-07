using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupCommonDefendantAngular : RequestHandler<SetupCommonDefendantAngular.Request, CommonDefendantAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupCommonDefendantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override CommonDefendantAngularModel Handle(Request request)
        {
            var commonDefendant = new CommonDefendant
            {
                ServiceAddress = new AddressWithCountryAndCounty
                {
                    CountryType = Country.UnitedStates
                }
            };
            return _mediator.Send(new ConvertToCommonDefendantAngularModel.Request(commonDefendant)).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonDefendantAngularModel>
        {
        }
    }
}