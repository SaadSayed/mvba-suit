using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateJurisdictionMassMailDefault : RequestHandler<PopulateJurisdictionMassMailDefault.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateJurisdictionMassMailDefault(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Update(IHaveMassMailDefaults source, RavenJurisdictionMassMailDefault destination)
        {
            destination.MassMailContactName = source.ContactName;
            destination.MassMailContactType = source.ContactType;
            destination.MassMailPhoneInfo = source.Phone;
            destination.MassMailFaxInfo = source.Fax;
            destination.MassMailEmail = source.Email;
            destination.MinimumTaxAmount = source.MinimumTaxAmount;
            var defaultLetterAddress = source.LetterAddresses.FirstOrDefault(x => x.Selected);
            destination.DefaultLetterheadAddressType = defaultLetterAddress is null ? null : LetterAddressType.GetFor(defaultLetterAddress.Key);

            var defaultMailingAddress = source.ReturnAddresses.FirstOrDefault(x => x.Selected);
            destination.DefaultReturnAddressType = defaultMailingAddress is null ? null : LetterAddressType.GetFor(defaultMailingAddress.Key);

            var defaultLetterPhoneNumber = source.LetterPhoneNumbers.FirstOrDefault(x => x.Selected);
            destination.DefaultLetterPhoneNumberType = defaultLetterPhoneNumber is null ? null : LetterPhoneNumberType.GetFor(defaultLetterPhoneNumber.Key);

            destination.NumberOfLettersPerEnvelope = source.NumberOfLettersPerEnvelope.SelectedValue?.Id??0;

            destination.NumberOfMonths = source.NumberOfMonths.SelectedValue?.Id??0;
            destination.LetterName = source.LetterName;
            destination.PayName = source.PayName;
            destination.PaymentInfo = source.PaymentInfo;
            destination.CreditCardStatement = source.CreditCardStatement;
            destination.PayInPersonStatement = source.PayInPersonStatement;
            destination.SpecialStatement1 = source.SpecialParagraph1;
            destination.SpecialStatement2 = source.SpecialParagraph2;
            destination.MassMailInstructions = source.Comments;
            var holds = _mediator.GetUserSelectableHoldsInDisplayOrder().ToList();
            var holdLookup = holds.ToDictionary(x => x.Key, x => x);
            destination.HoldKeys = source.Holds.SelectedValues.Select(x => holdLookup[x.Key].Key).ToList();
        }

        protected override void Handle(Request request)
        {
            Update(request.Source, request.Destination);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request([NotNull] IHaveMassMailDefaults source, [NotNull] RavenJurisdictionMassMailDefault destination)
            {
                Source = source;
                Destination = destination;
            }

            [NotNull]
            public IHaveMassMailDefaults Source { get; }
            [NotNull]
            public RavenJurisdictionMassMailDefault Destination { get; }
        }
    }

    public interface IHaveMassMailDefaults
    {
        [CanBeNull]
        string ContactName { get; }
        [CanBeNull]
        string ContactType { get; }
        [CanBeNull]
        string Phone { get; }
        [CanBeNull]
        string Fax { get; }
        [CanBeNull]
        string Email { get; }
        decimal? MinimumTaxAmount { get; }
        [NotNull, ValidationType(typeof(LetterAddressType))]
        IList<SelectedValueWithKeyAndSelected> LetterAddresses { get; }
        [NotNull, ValidationType(typeof(LetterAddressType))]
        IList<SelectedValueWithKeyAndSelected> ReturnAddresses { get; }
        [NotNull, ValidationType(typeof(LetterPhoneNumberType))]
        IList<SelectedValueWithKeyAndSelected> LetterPhoneNumbers { get; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithId NumberOfLettersPerEnvelope { get; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithId NumberOfMonths { get; }
        [CanBeNull]
        string LetterName { get; }
        [CanBeNull]
        string PayName { get; }
        [CanBeNull]
        string PaymentInfo { get; }
        [CanBeNull]
        string CreditCardStatement { get; }
        [CanBeNull]
        string PayInPersonStatement { get; }
        [CanBeNull]
        string SpecialParagraph1 { get; }
        [CanBeNull]
        string SpecialParagraph2 { get; }
        [CanBeNull]
        string Comments { get; }
        [NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
        MultiSelectRequestModelHavingSelectedValuesWithKey Holds { get; }
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        string JurisdictionKey { get; }
    }
}