using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateJurisdictionReact : RequestHandler<UpdateJurisdictionReact.Request, ReactResponseModel<JurisdictionReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateJurisdictionReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<JurisdictionReactModel> Update(Jurisdiction jurisdiction, IHavePopulateJurisdictionFieldsReact request)
        {
            if (request.IsTaxCollectionJurisdiction && request.TaxCalcRoundingTypeKey is null)
            {
                return new ReactResponseModel<JurisdictionReactModel>(null, Alert.Failure("Tax Calculation Rounding Type is required."));
            }

            if (!(request.LitigationJudgmentVersion is null))
            {
                var version = request.LitigationJudgmentVersion.ToInt32();
                if (version < 1 || version > 3)
                {
                    return new ReactResponseModel<JurisdictionReactModel>(null, Alert.Failure("Judgment Version must be in range 1-3."));
                }
            }

            if (!(request.LitigationPropertyTableVersion is null))
            {
                var version = request.LitigationPropertyTableVersion.ToInt32();
                if (version < 1 || version > 4)
                {
                    return new ReactResponseModel<JurisdictionReactModel>(null, Alert.Failure("Property Table Version must be in range 1-4."));
                }
            }

            var populateAlert = _mediator.Send(new PopulateJurisdictionReact.Request(request, jurisdiction)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<JurisdictionReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(jurisdiction);
            var alert = notification.BuildAlert<Jurisdiction>(Operation.Save);
            var model = _mediator.Send(new ConvertToJurisdictionReactModel.Request(jurisdiction)).Result;
            return new ReactResponseModel<JurisdictionReactModel>(model, alert);
        }

        protected override ReactResponseModel<JurisdictionReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<JurisdictionReactModel>(null, alert);
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked
            return Update(jurisdiction, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionReactModel>>, IHavePopulateJurisdictionFieldsReact
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string ContractSortName { get; set; } = "";
            [TsNull]
            public IList<string> SummaryReportRecipientKeys { get; set; }
            [TsNull]
            public IList<string> DataloadNotificationRecipientKeys { get; set; }
            [TsNull]
            public string LitigationClientAcronym { get; set; }
            public bool SendSummaryReportQuarterly { get; set; }
            public bool IncludeSuitFeesForMassMail { get; set; }
            [TsNull]
            public RequestUsAddressModel AlternateReturnAddress { get; set; }
            [TsNull]
            public string ClientSoftwareKey { get; set; }
            [TsNotNull]
            public string ContractLongName { get; set; } = "";
            [TsNotNull]
            public string CountyKey { get; set; } = "";
            [TsNull]
            public string CollectionOfficerTitle { get; set; }
            [TsNull]
            public string CollectionOfficerCourtesyTitleKey { get; set; }
            [TsNull]
            public string CollectionOfficerName { get; set; }
            [TsNull]
            public string CollectionOfficerSurname { get; set; }
            public bool Inactive { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public RequestUsAddressModel AlternateAddress { get; set; }
            [TsNull]
            public RequestUsAddressModel BankruptcyReturnAddress { get; set; }
            [TsNull]
            public RequestUsAddressModel MailingAddress { get; set; }
            [TsNull]
            public string BaseTaxTypeKey { get; set; }
            public bool CollectsTitleResearchFee { get; set; }
            public bool CreateTaxSchedule { get; set; }
            public bool GenerateLisPendens { get; set; }
            [TsNull]
            public string MvbaContactPerson { get; set; }
            [TsNull]
            public string PlaintiffLongName { get; set; }
            [TsNull]
            public string TitleResearchFee { get; set; }
            public int DisplayOrderNumber { get; set; }
            public bool SubjurisdictionsArePlaintiffs { get; set; }
            [TsNull]
            public string BranchOfficeKey { get; set; }
            [TsNull]
            public string FieldOfficeKey { get; set; }
            [TsNull]
            public string LetterheadOfficeKey { get; set; }
            [TsNull]
            public string SuitContactOfficeKey { get; set; }
            [TsNull]
            public string SigningAttorneyKey { get; set; }
            [TsNull]
            public string SecondaryAttorneyKey { get; set; }
            [TsNull]
            public string LegalAssistantKey { get; set; }
            [TsNull]
            public string AlternatePhone { get; set; }
            [TsNull]
            public string PaymentAddressTypeKey { get; set; }
            [TsNull]
            public string TaxCalcRoundingTypeKey { get; set; }
            public bool TaxCalcCombinePenaltyAndInterest { get; set; }
            public bool TaxCalcRoundMoisFeesSeparately { get; set; }
            public bool MayNotice { get; set; }
            public bool Client3311 { get; set; }
            public bool TaxLien { get; set; }
            [TsNull]
            public string ContractDate { get; set; }
            [TsNotNull]
            public IList<string> FilingCountyKeys { get; set; } = new List<string>();
            [TsNotNull]
            public string NumberOfDaysToPostDateLetters { get; set; } = "0";
            public bool TacLetterCopies { get; set; }
            public bool CoverLetterToTac { get; set; }
            public bool SendIntervenorPetition { get; set; }
            [TsNull]
            public string SuitProcessingInstructions { get; set; }
            public bool TacPetitionCopy { get; set; }
            [TsNull]
            public string JurisdictionDataloadComment { get; set; }
            public bool IgnoreClientSuitCauseNumber { get; set; }
            public bool IgnoreClientBankruptcyCodes { get; set; }
            [TsNull]
            public RequestPhoneModel SuitAlternatePhone { get; set; }
            public bool IsTaxCollectionJurisdiction { get; set; }
            public bool IsLitigationJurisdiction { get; set; }
            [TsNull]
            public string LitigationClientName { get; set; }
            [TsNull]
            public string AppraisalOfficerTitle { get; set; }
            [TsNull]
            public string AppraisalOfficerCourtesyTitleKey { get; set; }
            [TsNull]
            public string AppraisalOfficerName { get; set; }
            [TsNull]
            public string AppraisalOfficerSurname { get; set; }
            [TsNull]
            public string AppraisalLitigationContractDate { get; set; }
            [TsNotNull]
            public string EntityTypeKey { get; set; } = "";
            [TsNull]
            public string LitigationOfficerName { get; set; }
            [TsNull] 
            public string LitigationARBName { get; set; }
            [TsNull]
            public string LitigationJudgmentVersion { get; set; }
            [TsNull]
            public string LitigationPropertyTableVersion { get; set; }
        }
    }
}