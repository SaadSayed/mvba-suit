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
    public sealed class PopulateCommonDefendantAngular : RequestHandler<PopulateCommonDefendantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonDefendantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate([NotNull] IHavePopulateCommonDefendantFieldsAngular source, [NotNull] CommonDefendant commonDefendant)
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
                if (!(source.BusinessIncorporationState?.SelectedValue is null) && !string.IsNullOrEmpty(source.BusinessIncorporationState.SelectedValue.Key))
                {
                    commonDefendant.BusinessState = State.GetFor(source.BusinessIncorporationState.SelectedValue.Key); // checked
                }
            }

            {
                commonDefendant.BusinessStatus = null;
                if (!(source.BusinessStatus?.SelectedValue is null) && !string.IsNullOrEmpty(source.BusinessStatus.SelectedValue.Key))
                {
                    commonDefendant.BusinessStatus = BusinessStatus.GetFor(source.BusinessStatus.SelectedValue.Key); // checked
                }
            }

            {
                // commonDefendant.Capacity = null;
                if (!(source.Capacity?.SelectedValue is null) && !string.IsNullOrEmpty(source.Capacity.SelectedValue.Key))
                {
                    commonDefendant.Capacity = Capacity.GetFor(source.Capacity.SelectedValue.Key); // checked
                }
            }

            commonDefendant.Description = source.Description;

            {
                // commonDefendant.DefendantType = null;
                if (!(source.DefendantType?.SelectedValue is null) && !string.IsNullOrEmpty(source.DefendantType.SelectedValue.Key))
                {
                    commonDefendant.DefendantType = SuitDefendantType.GetFor(source.DefendantType.SelectedValue.Key); // checked
                }
            }

            commonDefendant.Information = source.Information?.Trim();
            commonDefendant.LienReference = source.LienReference?.Trim();
            commonDefendant.MailingAddress = _mediator.Send(new ConvertToAddressWithCountry.Request(source.MailingAddress)).Result;
            commonDefendant.Name = source.Name.Trim();
            commonDefendant.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;

            {
                commonDefendant.SecretaryOfStateType = null;
                if (!(source.SecretaryOfStateType?.SelectedValue is null) && !string.IsNullOrEmpty(source.SecretaryOfStateType.SelectedValue.Key))
                {
                    commonDefendant.SecretaryOfStateType = SecretaryOfStateType.GetFor(source.SecretaryOfStateType.SelectedValue.Key); // checked
                }
            }

            commonDefendant.ServiceAddress = _mediator.Send(new ConvertToAddressWithCountryAndCounty.Request(source.ServiceAddress)).Result;
            commonDefendant.ServiceParty = source.ServiceParty;

            {
                commonDefendant.ServicePartyType = null;
                if (commonDefendant.DefendantType == SuitDefendantType.Individual)
                {
                    commonDefendant.ServicePartyType = ServicePartyType.None;
                }
                else if (!(source.ServicePartyType?.SelectedValue is null) && !string.IsNullOrEmpty(source.ServicePartyType.SelectedValue.Key))
                {
                    commonDefendant.ServicePartyType = ServicePartyType.GetFor(source.ServicePartyType.SelectedValue.Key); // checked
                }
            }

            {
                commonDefendant.ServiceType = null;
                if (!(source.ServiceType?.SelectedValue is null) && !string.IsNullOrEmpty(source.ServiceType.SelectedValue.Key))
                {
                    commonDefendant.ServiceType = ServiceType.GetFor(source.ServiceType.SelectedValue.Key); // checked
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
            public Request([NotNull] IHavePopulateCommonDefendantFieldsAngular source, [NotNull] CommonDefendant commonDefendant)
            {
                Source = source;
                CommonDefendant = commonDefendant;
            }

            [NotNull]
            public IHavePopulateCommonDefendantFieldsAngular Source { get; }
            [NotNull]
            public CommonDefendant CommonDefendant { get; }
        }
    }
}