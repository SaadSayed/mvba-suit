using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToJurisdictionAngularModel : RequestHandler<ConvertToJurisdictionAngularModel.Request, JurisdictionAngularModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToJurisdictionAngularModel(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private JurisdictionAngularModel Convert(Jurisdiction source, bool minimalFields = false)
        {
            var model = new JurisdictionAngularModel
            {
                Id = source.Id,
                Key = source.Key,
                ContractSortName = source.ContractSortName,
                JurisdictionCode = source.JurisdictionCode,
                IsTaxCollectionJurisdiction = source.IsTaxCollectionJurisdiction,
                IsLitigationJurisdiction = source.IsLitigationJurisdiction
            };
            if (!minimalFields)
            {
                model.LitigationClientName = source.LitigationClientName;
                model.LitigationClientAcronym = source.LitigationClientAcronym;
                model.LitigationOfficerName = source.LitigationOfficerName;
                model.SendSummaryReportQuarterly = source.SendSummaryReportQuarterly;
                model.IncludeSuitFeesForMassMail = source.IncludeSuitFeesForMassMail || source.Id == 0;
                model.AlternateReturnAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.AlternateReturnAddress)).Result;
                model.SelectedBucketPriorities = _dropDownListValueService.GetBTotalPrioritiesForJurisdictionOrderedByDisplayOrderNumber(source).ToKeyValue().ToList();
                model.SummaryReportRecipients = _mediator.Send(new GetUsersMultiSelect.Request(GetActiveSummaryReportRecipientsForJurisdictionOrderedByDisplayName(source), true)).Result;
                model.DataloadNotificationRecipients = _mediator.Send(new GetUsersMultiSelect.Request(GetActiveDataloadNotificationRecipientsForJurisdictionOrderedByDisplayName(source), true)).Result;
                model.ClientSoftware = _mediator.Send(new GetClientSoftwareTypesDropDownList.Request(source.ClientSoftware)).Result;
                model.SavedClientSoftware = source.ClientSoftware is null ? "" : source.ClientSoftware.Key;
                model.DefaultDataloadCodeMappingCode = MappingCodeType.GetDefault().Key;

                model.ContractLongName = source.ContractLongName;
                model.County = _mediator.Send(new GetCountiesDropDownList.Request(source.County)).Result;
                model.FilingCounties = new MultiSelectModel
                {
                    Values = model.County.Values,
                    SelectedValues = source.FilingCounties.OrderBy(x => x.Name).Select(GetCountiesDropDownList.GetItem).ToList()
                };
                model.CollectionOfficerTitle = source.TaxCollectorTitle;
                model.CollectionOfficerCourtesyTitle = _mediator.Send(new GetCourtesyTitleTypesDropDownList.Request(source.TaxCollectorCourtesyTitle)).Result;
                model.CollectionOfficerName = source.TaxCollectorName;
                model.CollectionOfficerSurname = source.TaxCollectorSurname;
                model.Inactive = source.Inactive;
                model.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Phone)).Result;
                model.AlternatePhone = source.AlternatePhoneNumber;
                model.AlternateAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.AlternateAddress)).Result;
                model.BankruptcyReturnAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.BankruptcyReturnAddress)).Result;
                model.MailingAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.MailingAddress)).Result;
                model.AppraisalOfficerTitle = source.AppraisalOfficerTitle;
                model.AppraisalOfficerCourtesyTitle = _mediator.Send(new GetCourtesyTitleTypesDropDownList.Request(source.AppraisalOfficerCourtesyTitle)).Result;
                model.AppraisalOfficerName = source.AppraisalOfficerName;
                model.AppraisalOfficerSurname = source.AppraisalOfficerSurname;

                model.BaseTaxType = _mediator.Send(new GetBaseTaxTypesDropDownList.Request(source.BaseTaxType)).Result;
                model.CollectsTitleResearchFee = source.CollectsTitleResearchFee;
                model.CreateTaxSchedule = source.CreateTaxSchedule;
                model.GenerateLisPendens = source.GenerateLisPendens;
                model.MvbaContactPerson = source.MvbaContactPerson;
                model.PlaintiffLongName = source.PlaintiffLongName;
                model.TitleResearchFee = source.TitleResearchFee;
                model.DisplayOrderNumber = source.DisplayOrderNumber;
                model.MayNotice = source.MayNotice;
                model.Client3311 = source.Client3311;
                model.TaxLien = source.TaxLien;
                model.ContractDate = source.ContractDate;
                model.AppraisalLitigationContractDate = source.AppraisalLitigationContractDate;
                model.LitigationARBName = source.LitigationARBName;
                model.LitigationJudgmentVersion = source.LitigationJudgmentVersion;
                model.LitigationPropertyTableVersion = source.LitigationPropertyTableVersion;
                model.TaxCalcCombinePenaltyAndInterest = source.TaxCalcCombinePenaltyAndInterest;
                model.TaxCalcRoundMoisFeesSeparately = source.TaxCalcRoundMoisFeesSeparately;
                model.SubjurisdictionsArePlaintiffs = source.SubjurisdictionsArePlaintiffs;
                model.BranchOffice = _mediator.Send(new GetOfficesDropDownList.Request(source.BranchOffice)).Result;
                model.FieldOffice = _mediator.Send(new GetOfficesDropDownList.Request(source.FieldOffice)).Result;
                model.SuitContactOffice = _mediator.Send(new GetOfficesDropDownList.Request(source.SuitContactOffice)).Result;
                model.LetterheadOffice = _mediator.Send(new GetOfficesDropDownList.Request(source.LetterheadOffice)).Result;
                model.SigningAttorney = _mediator.Send(new GetActiveAndSelectedAttorneysDropDownList.Request(source.SigningAttorney)).Result;
                model.SecondaryAttorney = _mediator.Send(new GetActiveAndSelectedAttorneysDropDownList.Request(source.SecondaryAttorney)).Result;
                model.LegalAssistant = _mediator.Send(new GetActiveLegalAssistantsDropDownList.Request(source.LegalAssistant)).Result;
                model.PaymentAddressType = _mediator.Send(new GetPaymentAddressTypesDropDownList.Request(source.PaymentAddressType)).Result;
                model.TaxCalcRoundingType = _mediator.Send(new GetTaxCalcRoundingTypesDropDownList.Request(source.TaxCalcRoundingType)).Result;

                model.Subjurisdictions = GetSubjurisdictions(source, true, x => x.DisplayOrderNumber);
                model.InactiveSubjurisdictions = GetSubjurisdictions(source, false, x => x.SubjurisdictionCode);
                model.NumberOfDaysToPostDateLetters = source.NumberOfDaysToPostDateLetters;
                model.TacLetterCopies = source.TacLetterCopies;
                model.CoverLetterToTac = source.CoverLetterToTac;
                model.TacPetitionCopy = source.TacPetitionCopy;
                model.SendIntervenorPetition = source.SendIntervenorPetition;
                model.SuitProcessingInstructions = source.Key is null ? "" : _mediator.TryGetSuitProcessingInstruction(source.Key)?.Instructions;
                model.JurisdictionDataloadComment = source.Key is null ? "" : _mediator.Send(new TryGetJurisdictionDataloadCommentByKey.Request(source.Key)).Result?.Comment;
                model.IgnoreClientSuitCauseNumber = source.IgnoreClientSuitCauseNumber;
                model.IgnoreClientBankruptcyCodes = source.IgnoreClientBankruptcyCodes;
                model.SuitAlternatePhone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.SuitAlternatePhone)).Result;
                if (source.EntityType is null)
                {
                    source.EntityType = JurisdictionEntityType.TaxOffice;
                }

                if (source.EntityType == JurisdictionEntityType.TaxOffice && !source.IsTaxCollectionJurisdiction)
                {
                    source.EntityType = JurisdictionEntityType.AppraisalDistrict;
                }
                else if (source.EntityType == JurisdictionEntityType.AppraisalReviewBoard && !source.IsLitigationJurisdiction)
                {
                    source.EntityType = JurisdictionEntityType.TaxOffice;
                }

                model.EntityTypeKey = source.EntityType.Key;
                model.EntityTypeDescription = source.EntityType.Description;
            }

            return model;
        }

        private static List<SubjurisdictionListItemModel> GetSubjurisdictions(Jurisdiction source, bool isActive, Func<Subjurisdiction, object> orderBy)
        {
            return source.Subjurisdictions
                .Where(x => x.Active == isActive)
                .OrderBy(orderBy)
                .Select(GetSubjurisdictionListItemModel)
                .ToList();
        }

        private static SubjurisdictionListItemModel GetSubjurisdictionListItemModel(Subjurisdiction x)
        {
            return new SubjurisdictionListItemModel
            {
                Id = x.Id.ToString(),
                ContractSortName = x.ContractSortName,
                DisplayOrderNumber = x.DisplayOrderNumber,
                SubjurisdictionCode = x.SubjurisdictionCode,
                Active = x.Active
            };
        }

        private static IEnumerable<User> GetActiveDataloadNotificationRecipientsForJurisdictionOrderedByDisplayName(Jurisdiction jurisdiction)
        {
            var dataloadNotificationRecipients = jurisdiction.DataloadNotificationRecipients
                .Where(x => x.Active)
                .OrderBy(x => x.DisplayName)
                .ToList();
            return dataloadNotificationRecipients;
        }

        private static IEnumerable<User> GetActiveSummaryReportRecipientsForJurisdictionOrderedByDisplayName(Jurisdiction jurisdiction)
        {
            var summaryReportRecipients = jurisdiction.SummaryReportRecipients
                .Where(x => x.Active)
                .OrderBy(x => x.DisplayName)
                .ToList();
            return summaryReportRecipients;
        }

        protected override JurisdictionAngularModel Handle(Request request)
        {
            return Convert(request.Source, request.MinimalFields);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionAngularModel>
        {
            public Request([NotNull] Jurisdiction source, bool minimalFields = false)
            {
                Source = source;
                MinimalFields = minimalFields;
            }

            [NotNull]
            public Jurisdiction Source { get; }
            public bool MinimalFields { get; }
        }
    }
}