using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateJurisdictionLetterDefault : RequestHandler<PopulateJurisdictionLetterDefault.Request, Alert>
    {
        private static Alert Populate(IHavePopulateJurisdictionLetterDefaultFields source, RavenJurisdictionLetterDefault @default)
        {
            if (!source.IsValidRavenObject<RavenJurisdictionLetterDefault>(out var alert))
            {
                return alert;
            }

            @default.SelectedReturnAddressType = null;
            if (!string.IsNullOrEmpty(source.SelectedReturnAddress))
            {
                var letterAddressType = LetterAddressType.GetFor(source.SelectedReturnAddress);
                if (letterAddressType is null)
                {
                    return Alert.GetIdInvalidForEnumAlert<LetterAddressType>(source.SelectedReturnAddress, "Return address office type");
                }
                @default.SelectedReturnAddressType = letterAddressType.Key;
            }

            @default.SelectedLetterheadAddressType = null; 
            if (!string.IsNullOrEmpty(source.SelectedLetterheadAddress))
            {
                var letterAddressType = LetterAddressType.GetFor(source.SelectedLetterheadAddress);
                if (letterAddressType is null)
                {
                    return Alert.GetIdInvalidForEnumAlert<LetterAddressType>(source.SelectedLetterheadAddress, "Letterhead address office type");
                }

                @default.SelectedLetterheadAddressType = letterAddressType.Key;
            }

            @default.SelectedLetterPhoneNumberType = null;
            if (!string.IsNullOrEmpty(source.SelectedLetterPhoneNumber))
            {
                var letterPhoneNumberType = LetterPhoneNumberType.GetFor(source.SelectedLetterPhoneNumber);
                if (letterPhoneNumberType is null)
                {
                    return Alert.GetIdInvalidForEnumAlert<LetterPhoneNumberType>(source.SelectedLetterPhoneNumber??"", "letter phone number type");
                }

                @default.SelectedLetterPhoneNumberType = letterPhoneNumberType.Key;
            }

            @default.NumberOfMonths = 0;
            if (!string.IsNullOrEmpty(source.NumberOfMonths))
            {
                if (!int.TryParse(source.NumberOfMonths, out var numberOfMonths))
                {
                    return Alert.Failure("Invalid number of months: '" + source.NumberOfMonths + "'");
                }

                var minNumberOfMonths = GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Min();
                if (numberOfMonths < minNumberOfMonths)
                {
                    return Alert.Failure($"Number of months cannot be less than {minNumberOfMonths}");
                }

                if (!GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Contains(numberOfMonths))
                {
                    return Alert.Failure($"Number of months must be in the range {minNumberOfMonths}-{GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Max()}");
                }
                @default.NumberOfMonths = numberOfMonths;
            }

            @default.MinimumTaxAmount = 0;
            if (!string.IsNullOrEmpty(source.MinimumTaxAmount))
            {
                var minimumTaxAmount = source.MinimumTaxAmount.GetDollarAmount(); // already checked in IsValid
                @default.MinimumTaxAmount = minimumTaxAmount;
            }

            @default.UsePaymentInformation = source.UsePaymentInformation;
            @default.UseElectronicPayment = source.UseElectronicPayment;
            @default.UsePayInPerson = source.UsePayInPerson;
            @default.UseSpecialParagraph1 = source.UseSpecialParagraph1;
            @default.UseSpecialParagraph2 = source.UseSpecialParagraph2;

            @default.UsePaymentInformationSpanish = source.UsePaymentInformationSpanish;
            @default.UseElectronicPaymentSpanish = source.UseElectronicPaymentSpanish;
            @default.UsePayInPersonSpanish = source.UsePayInPersonSpanish;
            @default.UseSpecialParagraph1Spanish = source.UseSpecialParagraph1Spanish;
            @default.UseSpecialParagraph2Spanish = source.UseSpecialParagraph2Spanish;

            return Alert.Empty();
        }
        
        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.RavenJurisdictionLetterDefault);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateJurisdictionLetterDefaultFields Source { get; }
            public RavenJurisdictionLetterDefault RavenJurisdictionLetterDefault { get; }

            public Request(IHavePopulateJurisdictionLetterDefaultFields source, RavenJurisdictionLetterDefault ravenJurisdictionLetterDefault)
            {
                Source = source;
                RavenJurisdictionLetterDefault = ravenJurisdictionLetterDefault;
            }
        }
    }
}