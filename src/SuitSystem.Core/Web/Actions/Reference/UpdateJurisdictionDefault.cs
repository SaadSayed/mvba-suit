using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateJurisdictionDefault : RequestHandler<UpdateJurisdictionDefault.Request, ReactResponseModel<JurisdictionDefaultModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateJurisdictionDefault(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private void UpdateDefault(RavenJurisdictionMassMailDefault @default, Request request)
        {
            @default.MassMailContactName = request.ContactName;
            @default.MassMailContactType = request.ContactType;
            @default.MassMailPhoneInfo = request.ContactPhone;
            @default.MassMailFaxInfo = request.ContactFax;
            @default.MassMailEmail = request.ContactEmail;

            // payment information
            @default.LetterName = request.LetterName;
            @default.PayName = request.PayName;
            @default.PaymentInfo = request.PaymentInformation;
            @default.CreditCardStatement = request.ElectronicPayment;
            @default.PayInPersonStatement = request.PayInPerson;
            @default.SpecialStatement1 = request.SpecialParagraph1;
            @default.SpecialStatement2 = request.SpecialParagraph2;

            // payment information - Spanish
            @default.LetterNameSpanish = request.LetterNameSpanish;
            @default.PaymentInfoSpanish = request.PaymentInformationSpanish;
            @default.CreditCardStatementSpanish = request.ElectronicPaymentSpanish;
            @default.PayInPersonStatementSpanish = request.PayInPersonSpanish;
            @default.SpecialStatement1Spanish = request.SpecialParagraph1Spanish;
            @default.SpecialStatement2Spanish = request.SpecialParagraph2Spanish;

            @default.MassMailInstructions = request.SpecialInstructions;

            @default.HoldKeys = request.Holds?.ToList();

            _ravenDbSaveService.Save(@default);
        }

        protected override ReactResponseModel<JurisdictionDefaultModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<JurisdictionDefaultModel>(null, alert);
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked

            var holds = _mediator.GetHoldCache();
            var badHoldKeys = request.Holds?.Where(x => !holds.ContainsKey(x)).ToList();
            if (!(badHoldKeys is null) && badHoldKeys.Any())
            {
                return new ReactResponseModel<JurisdictionDefaultModel>(null, Alert.Failure($"Invalid hold key{(badHoldKeys.Count != 1 ? "s" : "")}: " + badHoldKeys.CombineAsEnglishSentence()));
            }

            var @default = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(request.Id) ?? new RavenJurisdictionMassMailDefault
            {
                JurisdictionKey = jurisdiction.Key
            };
            UpdateDefault(@default, request);

            var model = _mediator.Send(new ConvertToJurisdictionDefaultModel.Request(jurisdiction, @default)).Result;
            return new ReactResponseModel<JurisdictionDefaultModel>(model, Alert.Success("Jurisdiction Default was saved."));
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionDefaultModel>>, IHaveSharedJurisdictionDefaultFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull]
            public string ContactType { get; set; }
            [TsNull, CanBeNull]
            public string ContactName { get; set; }
            [TsNull, CanBeNull]
            public string ContactPhone { get; set; }
            [TsNull, CanBeNull]
            public string ContactFax { get; set; }
            [TsNull, CanBeNull]
            public string ContactEmail { get; set; }

            // special instructions
            [TsNull, CanBeNull]
            public string SpecialInstructions { get; set; }

            // Payment Information 
            [TsNull]
            public string LetterName { get; set; }
            [TsNotNull]
            public string PayName { get; set; }
            [TsNull]
            public string PaymentInformation { get; set; }
            [TsNull]
            public string ElectronicPayment { get; set; } // CreditCardStatement
            [TsNull]
            public string PayInPerson { get; set; }
            [TsNull]
            public string SpecialParagraph1 { get; set; }
            [TsNull]
            public string SpecialParagraph2 { get; set; }

            // Payment Information - Spanish
            [TsNull]
            public string LetterNameSpanish { get; set; }
            [TsNull]
            public string PaymentInformationSpanish { get; set; }
            [TsNull]
            public string ElectronicPaymentSpanish { get; set; } // CreditCardStatementSpanish
            [TsNull]
            public string PayInPersonSpanish { get; set; }
            [TsNull]
            public string SpecialParagraph1Spanish { get; set; }
            [TsNull]
            public string SpecialParagraph2Spanish { get; set; }



            [TsNotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
            public IList<string> Holds { get; set; } = new List<string>();
        }
    }

    public interface IHaveSharedJurisdictionDefaultFields : IHaveHolds
    {
        [CanBeNull]
        string LetterName { get; set; }
        [CanBeNull]
        string PayName { get; set; }
        [CanBeNull]
        string PaymentInformation { get; set; }
        [CanBeNull]
        string ElectronicPayment { get; set; } // CreditCardStatement
        [CanBeNull]
        string PayInPerson { get; set; }
        [CanBeNull]
        string SpecialParagraph1 { get; set; }
        [CanBeNull]
        string SpecialParagraph2 { get; set; }
        [CanBeNull]
        string LetterNameSpanish { get; set; }
        [CanBeNull]
        string PaymentInformationSpanish { get; set; }
        [CanBeNull]
        string ElectronicPaymentSpanish { get; set; } // CreditCardStatement
        [CanBeNull]
        string PayInPersonSpanish { get; set; }
        [CanBeNull]
        string SpecialParagraph1Spanish { get; set; }
        [CanBeNull]
        string SpecialParagraph2Spanish { get; set; }
    }

    public interface IHaveMinimumTaxAmount
    {
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string MinimumTaxAmount { get; set; }
    }

    public interface IHaveHolds
    {
        [CanBeNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
        IList<string> Holds { get; set; }
    }
}