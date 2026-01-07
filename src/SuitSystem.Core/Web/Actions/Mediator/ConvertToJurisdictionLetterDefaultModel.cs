using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToJurisdictionLetterDefaultModel : RequestHandler<ConvertToJurisdictionLetterDefaultModel.Request, JurisdictionLetterDefaultModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToJurisdictionLetterDefaultModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private JurisdictionLetterDefaultModel Convert(RavenJurisdictionLetterDefault jurisdictionLetterDefault, RavenJurisdictionMassMailDefault jurisdictionDefault)
        {
            var initial = _mediator.Send(new GetJurisdictionLetterDefaultInitialModel.Request(jurisdictionDefault.JurisdictionKey)).Result;
            var letterTemplate = _mediator.TryGetLetterTemplate(jurisdictionLetterDefault.LetterTemplateId);

            // ReSharper disable once PossibleNullReferenceException
            var returnAddressList = initial.Item.ReturnAddressList;
            var letterheadAddressList = initial.Item.LetterheadAddressList;
            var letterPhoneNumberList = initial.Item.LetterPhoneNumberList;
            var model = new JurisdictionLetterDefaultModel
            {
                LetterTemplateId = jurisdictionLetterDefault.LetterTemplateId,
                // ReSharper disable once PossibleNullReferenceException
                LetterTemplateName = letterTemplate.Name,
                IncludeSpanish = letterTemplate.IncludeSpanish,
                JurisdictionDefaultId = jurisdictionLetterDefault.JurisdictionKey,
                Id = jurisdictionLetterDefault.GetControlNumber(),
                ReturnAddressList = returnAddressList,
                LetterheadAddressList = letterheadAddressList,
                LetterPhoneNumberList = letterPhoneNumberList,
                SelectedReturnAddress = jurisdictionLetterDefault.SelectedReturnAddressType,
                SelectedLetterheadAddress = jurisdictionLetterDefault.SelectedLetterheadAddressType,
                SelectedLetterPhoneNumber = jurisdictionLetterDefault.SelectedLetterPhoneNumberType,

                LetterName = jurisdictionDefault.LetterName,
                PaymentInformation = jurisdictionDefault.PaymentInfo,
                ElectronicPayment = jurisdictionDefault.CreditCardStatement,
                PayInPerson = jurisdictionDefault.PayInPersonStatement,
                SpecialParagraph1 = jurisdictionDefault.SpecialStatement1,
                SpecialParagraph2 = jurisdictionDefault.SpecialStatement2,

                LetterNameSpanish = jurisdictionDefault.LetterNameSpanish,
                PaymentInformationSpanish = jurisdictionDefault.PaymentInfoSpanish,
                ElectronicPaymentSpanish = jurisdictionDefault.CreditCardStatementSpanish,
                PayInPersonSpanish = jurisdictionDefault.PayInPersonStatementSpanish,
                SpecialParagraph1Spanish = jurisdictionDefault.SpecialStatement1Spanish,
                SpecialParagraph2Spanish = jurisdictionDefault.SpecialStatement2Spanish,

                UsePaymentInformation = jurisdictionLetterDefault.UsePaymentInformation,
                UseElectronicPayment = jurisdictionLetterDefault.UseElectronicPayment,
                UsePayInPerson = jurisdictionLetterDefault.UsePayInPerson,
                UseSpecialParagraph1 = jurisdictionLetterDefault.UseSpecialParagraph1,
                UseSpecialParagraph2 = jurisdictionLetterDefault.UseSpecialParagraph2,

                UsePaymentInformationSpanish = jurisdictionLetterDefault.UsePaymentInformationSpanish,
                UseElectronicPaymentSpanish = jurisdictionLetterDefault.UseElectronicPaymentSpanish,
                UsePayInPersonSpanish = jurisdictionLetterDefault.UsePayInPersonSpanish,
                UseSpecialParagraph1Spanish = jurisdictionLetterDefault.UseSpecialParagraph1Spanish,
                UseSpecialParagraph2Spanish = jurisdictionLetterDefault.UseSpecialParagraph2Spanish,

                NumberOfMonths = jurisdictionLetterDefault.NumberOfMonths.ToString(),
                MinimumTaxAmount = jurisdictionLetterDefault.MinimumTaxAmount.ToString()
            };
            return model;
        }

        protected override JurisdictionLetterDefaultModel Handle(Request request)
        {
            return Convert(request.RavenJurisdictionLetterDefault, request.RavenJurisdictionMassMailDefault);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionLetterDefaultModel>
        {
            public RavenJurisdictionLetterDefault RavenJurisdictionLetterDefault { get; }
            public RavenJurisdictionMassMailDefault RavenJurisdictionMassMailDefault { get; }

            public Request(RavenJurisdictionLetterDefault ravenJurisdictionLetterDefault, RavenJurisdictionMassMailDefault ravenJurisdictionMassMailDefault)
            {
                RavenJurisdictionLetterDefault = ravenJurisdictionLetterDefault;
                RavenJurisdictionMassMailDefault = ravenJurisdictionMassMailDefault;
            }
        }
    }
}