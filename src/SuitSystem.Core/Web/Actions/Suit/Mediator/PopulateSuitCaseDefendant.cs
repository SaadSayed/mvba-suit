using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSuitCaseDefendant : RequestHandler<PopulateSuitCaseDefendant.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSuitCaseDefendant(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert Populate(IHavePopulateSuitCaseDefendantFields source, Defendant defendant, Case @case)
        {
            if (!source.IsValid<Defendant>(out var alert))
            {
                return alert;
            }

            defendant.MapFrom(source, x => x.DisplayOrderNumber);
            defendant.Name = source.Name.Trim();
            defendant.Alias = source.Alias?.Trim();
            defendant.Information = source.Information?.Trim();
            defendant.DefendantType = GetDefendantType(source);
            defendant.Capacity = GetCapacity(source);
            defendant.ServiceType = GetServiceType(source);
            defendant.ServiceEmail = source.ServiceEmail;
            defendant.MailingAddress = ConvertMailingAddress(source);
            if (source.HasMailingAddress && GetDefendantMailingAddressWithFallbackToServiceAddress.HasMailingAddress(defendant.MailingAddress))
            {
                var validateMailingAddressResult = _mediator.Send(new ValidateMailingAddress.Request(defendant.MailingAddress)).Result; // check converted
                if (validateMailingAddressResult.IsError())
                {
                    return validateMailingAddressResult;
                }
            }
            else
            {
                if (source.HasMailingAddress)
                {
                    var validateMailingAddressResult = _mediator.Send(new ValidateMailingAddress.Request(source.MailingAddress)).Result; // check original
                    if (validateMailingAddressResult.IsError())
                    {
                        return validateMailingAddressResult;
                    }
                }

                defendant.MailingAddress = new AddressWithCountry();
            }


            var rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(defendant.DefendantType, defendant.Capacity, defendant.ServiceType);
            if (rules.IsIndividual)
            {
                defendant.GivenName = source.GivenName;
                defendant.MiddleName = source.MiddleName;
                defendant.Surname = source.Surname;
                defendant.NameSuffix = source.NameSuffix;
            }
            else
            {
                defendant.GivenName = null;
                defendant.MiddleName = null;
                defendant.Surname = null;
                defendant.NameSuffix = null;
            }

            if (rules.IsIndividual || rules.IsFederalGovernment)
            {
                defendant.ServiceParty = null;
                defendant.ServicePartyType = null;
            }
            else
            {
                defendant.ServiceParty = source.ServiceParty;
                defendant.ServicePartyType = GetServicePartyType(source);
            }

            defendant.SpecialInstructions = source.SpecialInstructions?.Trim();
            defendant.LienReference = rules.IsLienholder ? source.LienReference?.Trim() : null;
            if (rules.HasCorporateInformation)
            {
                defendant.BusinessState = State.GetFor(source.BusinessIncorporationState?.SelectedValue?.Key);
                defendant.BusinessStatus = GetBusinessStatus(source);
            }
            else
            {
                defendant.BusinessState = null;
                defendant.BusinessStatus = null;
            }

            defendant.SecretaryOfStateType = rules.IsSecretaryOfState ? GetSecretaryOfStateType(source) : null;
            defendant.ServiceAddress = ConvertServiceAddress(source, defendant.DefendantType, @case);
            defendant.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            defendant.DefendantType.IgnoredDefendantFields.ForEach(x => x.SetToDefault(defendant));

            return Alert.Empty();
        }

        [NotNull]
        private AddressWithCountry ConvertMailingAddress([NotNull] IHavePopulateSuitCaseDefendantFields source)
        {
            return _mediator.Send(new ConvertToAddressWithCountry.Request(source.MailingAddress)).Result;
        }

        [NotNull]
        public AddressWithCountryAndCounty ConvertServiceAddress([NotNull] IHavePopulateSuitCaseDefendantFields source, SuitDefendantType defendantType, Case @case)
        {
            if (defendantType == SuitDefendantType.FederalGovernment)
            {
                var attorney = _mediator.Send(new GetUsAttorney.Request(@case)).Result;
                if (!(attorney is null))
                {
                    var addressWithCountryAndCounty = attorney.Address.MapTo<AddressWithCountryAndCounty>();
                    if (!string.IsNullOrEmpty(addressWithCountryAndCounty.Street))
                    {
                        addressWithCountryAndCounty.CountryType = Country.UnitedStates;
                    }

                    return addressWithCountryAndCounty;
                }
            }

            return _mediator.Send(new ConvertToAddressWithCountryAndCounty.Request(source.ServiceAddress)).Result;
        }

        [CanBeNull]
        public static BusinessStatus GetBusinessStatus([NotNull] IHavePopulateSuitCaseDefendantFields source)
        {
            return BusinessStatus.GetFor(source.BusinessStatus?.SelectedValue?.Key);
        }

        [NotNull]
        public static Capacity GetCapacity([NotNull] IHavePopulateSuitCaseDefendantFields source)
        {
            return Capacity.GetFor(source.Capacity.SelectedValue?.Key).OrDefault();
        }

        [NotNull]
        public static SuitDefendantType GetDefendantType([NotNull] IHavePopulateSuitCaseDefendantFields source)
        {
            return SuitDefendantType.GetFor(source.DefendantType.SelectedValue?.Key);
        }

        [CanBeNull]
        public static SecretaryOfStateType GetSecretaryOfStateType([NotNull] IHavePopulateSuitCaseDefendantFields source)
        {
            return SecretaryOfStateType.GetFor(source.SecretaryOfStateType?.SelectedValue?.Key);
        }

        [NotNull]
        public static ServicePartyType GetServicePartyType([NotNull] IHavePopulateSuitCaseDefendantFields source)
        {
            return ServicePartyType.GetFor(source.ServicePartyType?.SelectedValue?.Key) ?? ServicePartyType.None;
        }

        [NotNull]
        public static ServiceType GetServiceType([NotNull] IHavePopulateSuitCaseDefendantFields source)
        {
            return ServiceType.GetFor(source.ServiceType.SelectedValue?.Key).OrDefault();
        }


        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Defendant, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateSuitCaseDefendantFields source, Defendant defendant, Case @case)
            {
                Source = source;
                Defendant = defendant;
                Case = @case;
            }

            public IHavePopulateSuitCaseDefendantFields Source { get; }
            public Defendant Defendant { get; }
            public Case Case { get; }
        }
    }
}