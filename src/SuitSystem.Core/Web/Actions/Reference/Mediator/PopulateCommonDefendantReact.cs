using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCommonDefendantReact : RequestHandler<PopulateCommonDefendantReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonDefendantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate([NotNull] IHavePopulateCommonDefendantFieldsReact source, [NotNull] CommonDefendant commonDefendant)
        {
            if (!source.IsValid<CommonDefendant>(out var alert))
            {
                return alert;
            }

            {
                commonDefendant.CommonServiceParty = null;
                if (!string.IsNullOrEmpty(source.CommonServicePartyId))
                {
                    var commonServiceParty = _mediator.GetCommonServiceParty(source.CommonServicePartyId); // checked
                    commonDefendant.CommonServiceParty = commonServiceParty;
                }
            }

            commonDefendant.Alias = source.Alias?.Trim();

            {
                commonDefendant.BusinessState = null;
                if (!string.IsNullOrEmpty(source.BusinessIncorporationStateKey))
                {
                    commonDefendant.BusinessState = State.GetFor(source.BusinessIncorporationStateKey); // checked
                }
            }

            {
                commonDefendant.BusinessStatus = null;
                if (!string.IsNullOrEmpty(source.BusinessStatusKey))
                {
                    commonDefendant.BusinessStatus = BusinessStatus.GetFor(source.BusinessStatusKey); // checked
                }
            }

            {
                // commonDefendant.Capacity = null;
                if (!string.IsNullOrEmpty(source.CapacityKey))
                {
                    commonDefendant.Capacity = Capacity.GetFor(source.CapacityKey); // checked
                }
            }

            commonDefendant.Description = source.Description;

            {
                // commonDefendant.DefendantType = null;
                if (!string.IsNullOrEmpty(source.DefendantTypeKey))
                {
                    commonDefendant.DefendantType = SuitDefendantType.GetFor(source.DefendantTypeKey); // checked
                }
            }

            commonDefendant.Information = source.Information?.Trim();
            commonDefendant.LienReference = source.LienReference?.Trim();
            commonDefendant.MailingAddress = _mediator.Send(new ConvertToAddressWithCountry.Request(source.MailingAddress)).Result;
            commonDefendant.Name = source.Name.Trim();
            commonDefendant.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;

            {
                commonDefendant.SecretaryOfStateType = null;
                if (!string.IsNullOrEmpty(source.SecretaryOfStateTypeKey))
                {
                    commonDefendant.SecretaryOfStateType = SecretaryOfStateType.GetFor(source.SecretaryOfStateTypeKey); // checked
                }
            }

            commonDefendant.ServiceAddress = _mediator.Send(new ConvertToAddressWithCountryAndCounty.Request(source.ServiceAddress)).Result;
            commonDefendant.ServiceParty = source.ServiceParty;

            {
                commonDefendant.ServicePartyType = ServicePartyType.GetDefault();
                if (commonDefendant.DefendantType == SuitDefendantType.Individual)
                {
                    commonDefendant.ServicePartyType = ServicePartyType.None;
                }
                else if (!string.IsNullOrEmpty(source.ServicePartyTypeKey))
                {
                    commonDefendant.ServicePartyType = ServicePartyType.GetFor(source.ServicePartyTypeKey); // checked
                }
            }

            {
                commonDefendant.ServiceType = ServiceType.GetDefault();
                if (!string.IsNullOrEmpty(source.ServiceTypeKey))
                {
                    commonDefendant.ServiceType = ServiceType.GetFor(source.ServiceTypeKey); // checked
                }
            }

            commonDefendant.SpecialInstructions = source.SpecialInstructions?.Trim();

            return Alert.Empty();
        }


        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CommonDefendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] IHavePopulateCommonDefendantFieldsReact source, [NotNull] CommonDefendant commonDefendant)
            {
                Source = source;
                CommonDefendant = commonDefendant;
            }

            [NotNull]
            public IHavePopulateCommonDefendantFieldsReact Source { get; }
            [NotNull]
            public CommonDefendant CommonDefendant { get; }
        }
    }
}