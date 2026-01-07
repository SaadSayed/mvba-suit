using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateJurisdictionAngular : RequestHandler<UpdateJurisdictionAngular.Request, AngularResponseModel<JurisdictionAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateJurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<JurisdictionAngularModel> Update(Jurisdiction jurisdiction, IHavePopulateJurisdictionFieldsAngular request)
        {
            if (request.IsTaxCollectionJurisdiction && request.TaxCalcRoundingType?.SelectedValue is null)
            {
                return new AngularResponseModel<JurisdictionAngularModel>(null, Alert.Failure("Tax Calculation Rounding Type is required."));
            }

            if (!(request.LitigationJudgmentVersion is null))
            {
                if (request.LitigationJudgmentVersion.Value < 1 || request.LitigationJudgmentVersion > 3)
                {
                    return new AngularResponseModel<JurisdictionAngularModel>(null, Alert.Failure("Judgment Version must be in range 1-3."));
                }
            }

            if (!(request.LitigationPropertyTableVersion is null))
            {
                if (request.LitigationPropertyTableVersion.Value < 1 || request.LitigationPropertyTableVersion > 4)
                {
                    return new AngularResponseModel<JurisdictionAngularModel>(null, Alert.Failure("Property Table Version must be in range 1-4."));
                }
            }

            var populateAlert = _mediator.Send(new PopulateJurisdictionAngular.Request(request, jurisdiction)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<JurisdictionAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(jurisdiction);
            var alert = notification.BuildAlert<Jurisdiction>(Operation.Save);
            var model = _mediator.Send(new ConvertToJurisdictionAngularModel.Request(jurisdiction)).Result;
            return new AngularResponseModel<JurisdictionAngularModel>(model, alert);
        }

        protected override AngularResponseModel<JurisdictionAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<JurisdictionAngularModel>(null, alert);
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked
            return Update(jurisdiction, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<JurisdictionAngularModel>>, IHavePopulateJurisdictionFieldsAngular
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string ContractSortName { get; set; } = "";
            [TsNotNull]
            public string JurisdictionCode { get; set; } = "";
            [TsNotNull]
            public IList<SelectedValueWithKey> SelectedBucketPriorities { get; set; } = new List<SelectedValueWithKey>();
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId SummaryReportRecipients { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId DataloadNotificationRecipients { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNull]
            public string LitigationClientAcronym { get; set; }
            public bool SendSummaryReportQuarterly { get; set; }
            public bool IncludeSuitFeesForMassMail { get; set; }
            [TsNull]
            public AddressRequestModel AlternateReturnAddress { get; set; } = new AddressRequestModel();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ClientSoftware { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public string ContractLongName { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId County { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull]
            public string CollectionOfficerTitle { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CollectionOfficerCourtesyTitle { get; set; }
            [TsNull]
            public string CollectionOfficerName { get; set; }
            [TsNull]
            public string CollectionOfficerSurname { get; set; }
            public bool Inactive { get; set; }
            [TsNull]
            public AngularPhoneModel Phone { get; set; }
            [TsNull]
            public AddressRequestModel AlternateAddress { get; set; }
            [TsNull]
            public AddressRequestModel BankruptcyReturnAddress { get; set; }
            [TsNull]
            public AddressRequestModel MailingAddress { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BaseTaxType { get; set; }
            public bool CollectsTitleResearchFee { get; set; }
            public bool CreateTaxSchedule { get; set; }
            public bool GenerateLisPendens { get; set; }
            [TsNull]
            public string MvbaContactPerson { get; set; }
            [TsNull]
            public string PlaintiffLongName { get; set; }
            public decimal? TitleResearchFee { get; set; }
            public int DisplayOrderNumber { get; set; }
            public bool SubjurisdictionsArePlaintiffs { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BranchOffice { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey FieldOffice { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey LetterheadOffice { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SuitContactOffice { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SigningAttorney { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SecondaryAttorney { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey LegalAssistant { get; set; }
            [TsNull]
            public string AlternatePhone { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PaymentAddressType { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey TaxCalcRoundingType { get; set; }
            public bool TaxCalcCombinePenaltyAndInterest { get; set; }
            public bool TaxCalcRoundMoisFeesSeparately { get; set; }
            public bool MayNotice { get; set; }
            public bool Client3311 { get; set; }
            public bool TaxLien { get; set; }
            [TsNull]
            public string ContractDate { get; set; }
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId FilingCounties { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            public int NumberOfDaysToPostDateLetters { get; set; }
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
            public AngularPhoneModel SuitAlternatePhone { get; set; }
            public bool IsTaxCollectionJurisdiction { get; set; }
            public bool IsLitigationJurisdiction { get; set; }
            [TsNull]
            public string LitigationClientName { get; set; }
            [TsNull]
            public string AppraisalOfficerTitle { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey AppraisalOfficerCourtesyTitle { get; set; }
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
            public int? LitigationJudgmentVersion { get; set; }
            public int? LitigationPropertyTableVersion { get; set; }
        }
    }
}