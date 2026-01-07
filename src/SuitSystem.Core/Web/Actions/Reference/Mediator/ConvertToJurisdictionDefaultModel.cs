using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToJurisdictionDefaultModel : RequestHandler<ConvertToJurisdictionDefaultModel.Request, JurisdictionDefaultModel>
    {
       
        protected override JurisdictionDefaultModel Handle(Request request)
        {
            var model = GetModel(request.Jurisdiction, request.RavenJurisdictionMassMailDefault);
            return model;
        }

        private JurisdictionDefaultModel GetModel(Jurisdiction jurisdiction, [CanBeNull] RavenJurisdictionMassMailDefault ravenJurisdictionMassMailDefault)
        {
            var model = new JurisdictionDefaultModel
            {
                Id = jurisdiction.Key,
                JurisdictionName = jurisdiction.GetContractSortNameWithOfflineStatus()
            };

            if (!(ravenJurisdictionMassMailDefault is null))
            {
                model.ContactName = ravenJurisdictionMassMailDefault.MassMailContactName;
                model.ContactType = ravenJurisdictionMassMailDefault.MassMailContactType;
                model.ContactPhone = ravenJurisdictionMassMailDefault.MassMailPhoneInfo;
                model.ContactFax = ravenJurisdictionMassMailDefault.MassMailFaxInfo;
                model.ContactEmail = ravenJurisdictionMassMailDefault.MassMailEmail;

                // payment information
                model.LetterName = ravenJurisdictionMassMailDefault.LetterName;
                model.PayName = ravenJurisdictionMassMailDefault.PayName;
                model.PaymentInformation = ravenJurisdictionMassMailDefault.PaymentInfo;
                model.ElectronicPayment = ravenJurisdictionMassMailDefault.CreditCardStatement;
                model.PayInPerson = ravenJurisdictionMassMailDefault.PayInPersonStatement;
                model.SpecialParagraph1 = ravenJurisdictionMassMailDefault.SpecialStatement1;
                model.SpecialParagraph2 = ravenJurisdictionMassMailDefault.SpecialStatement2;

                // payment information - Spanish
                model.LetterNameSpanish = ravenJurisdictionMassMailDefault.LetterNameSpanish;
                model.PaymentInformationSpanish = ravenJurisdictionMassMailDefault.PaymentInfoSpanish;
                model.ElectronicPaymentSpanish = ravenJurisdictionMassMailDefault.CreditCardStatementSpanish;
                model.PayInPersonSpanish = ravenJurisdictionMassMailDefault.PayInPersonStatementSpanish;
                model.SpecialParagraph1Spanish = ravenJurisdictionMassMailDefault.SpecialStatement1Spanish;
                model.SpecialParagraph2Spanish = ravenJurisdictionMassMailDefault.SpecialStatement2Spanish;

                model.SpecialInstructions = ravenJurisdictionMassMailDefault.MassMailInstructions;

                model.MinimumTaxAmount = ravenJurisdictionMassMailDefault.MinimumTaxAmount.ToString();

                if (!(ravenJurisdictionMassMailDefault.HoldKeys is null))
                {
                    model.Holds = ravenJurisdictionMassMailDefault.HoldKeys.ToArray();
                }
            }

            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionDefaultModel>
        {
            public Jurisdiction Jurisdiction { get; }
            public RavenJurisdictionMassMailDefault RavenJurisdictionMassMailDefault { get; }

            public Request(Jurisdiction jurisdiction, RavenJurisdictionMassMailDefault ravenJurisdictionMassMailDefault)
            {
                Jurisdiction = jurisdiction;
                RavenJurisdictionMassMailDefault = ravenJurisdictionMassMailDefault;
            }
        }
    }
}