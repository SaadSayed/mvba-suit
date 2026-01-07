using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToJurisdictionReactModel : RequestHandler<ConvertToJurisdictionReactModel.Request, JurisdictionReactModel>
    {

        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToJurisdictionReactModel(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        public static JurisdictionBTotalsBucketPriorityReactModel GetJurisdictionBTotalsBucketPriorityReactModel(JurisdictionBTotalsBucketPriority priority)
        {
            return new JurisdictionBTotalsBucketPriorityReactModel
            {
                Bucket = new KeyAndDescriptionReactModel(priority.BTotalsBucketType),
                DisplayOrderNumber = priority.DisplayOrderNumber
            };
        }

        private JurisdictionReactModel Convert(Jurisdiction source)
        {
            var model = new JurisdictionReactModel
            {
                Id = source.Id.ToString(),
                JurisdictionCode = source.JurisdictionCode,
                ContractSortName = source.ContractSortName,
                Inactive = source.Inactive,
                ContractLongName = source.ContractLongName,
                DisplayOrderNumber = source.DisplayOrderNumber,
                Key = source.Key,
                PlaintiffLongName = source.PlaintiffLongName ?? "",
                County = new KeyAndDescriptionReactModel(source.County),
                IsTaxCollectionJurisdiction = source.IsTaxCollectionJurisdiction,
                IsLitigationJurisdiction = source.IsLitigationJurisdiction,
                LitigationClientName = source.LitigationClientName ?? "",
                LitigationClientAcronym = source.LitigationClientAcronym ?? "",
                LitigationOfficerName = source.LitigationOfficerName ?? "",
                SendSummaryReportQuarterly = source.SendSummaryReportQuarterly,
                IncludeSuitFeesForMassMail = source.IncludeSuitFeesForMassMail || source.Id == 0,
                AlternateReturnAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.AlternateReturnAddress)).Result,
                BTotalsBucketPriorities = _dropDownListValueService.GetBTotalPrioritiesForJurisdictionOrderedByDisplayOrderNumber(source).Select(GetJurisdictionBTotalsBucketPriorityReactModel).ToList(),
                SummaryReportRecipients = GetActiveSummaryReportRecipientsForJurisdictionOrderedByDisplayName(source).Select(x=>new KeyAndDescriptionReactModel(x)).ToList(),
                DataloadNotificationRecipients = GetActiveDataloadNotificationRecipientsForJurisdictionOrderedByDisplayName(source).Select(x=>new KeyAndDescriptionReactModel(x)).ToList(),
                ClientSoftware = new KeyAndDescriptionReactModel(source.ClientSoftware)
            };

            model.ContractLongName = source.ContractLongName;
            model.County = new KeyAndDescriptionReactModel(source.County);
            model.FilingCounties = source.FilingCounties.Select(x=>new KeyAndDescriptionReactModel(x)).ToList();
            model.CollectionOfficerTitle = source.TaxCollectorTitle ?? "";
            model.CollectionOfficerCourtesyTitle = new KeyAndDescriptionReactModel(source.TaxCollectorCourtesyTitle);
            model.CollectionOfficerName = source.TaxCollectorName ?? "";
            model.CollectionOfficerSurname = source.TaxCollectorSurname ?? "";
            model.Inactive = source.Inactive;
            model.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result;
            model.AlternatePhone = source.AlternatePhoneNumber ?? "";
            model.AlternateAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.AlternateAddress)).Result;
            model.BankruptcyReturnAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.BankruptcyReturnAddress)).Result;
            model.MailingAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.MailingAddress)).Result;
            model.AppraisalOfficerTitle = source.AppraisalOfficerTitle ?? "";
            model.AppraisalOfficerCourtesyTitle = new KeyAndDescriptionReactModel(source.AppraisalOfficerCourtesyTitle);
            model.AppraisalOfficerName = source.AppraisalOfficerName ?? "";
            model.AppraisalOfficerSurname = source.AppraisalOfficerSurname ?? "";

            model.BaseTaxType = new KeyAndDescriptionReactModel(source.BaseTaxType);
            model.CollectsTitleResearchFee = source.CollectsTitleResearchFee;
            model.CreateTaxSchedule = source.CreateTaxSchedule;
            model.GenerateLisPendens = source.GenerateLisPendens;
            model.MvbaContactPerson = source.MvbaContactPerson ?? "";
            model.PlaintiffLongName = source.PlaintiffLongName ?? "";
            model.TitleResearchFee = source.TitleResearchFee?.ToString() ?? "";
            model.DisplayOrderNumber = source.DisplayOrderNumber;
            model.MayNotice = source.MayNotice;
            model.Client3311 = source.Client3311;
            model.TaxLien = source.TaxLien;
            model.ContractDate = source.ContractDate;
            model.AppraisalLitigationContractDate = source.AppraisalLitigationContractDate ?? "";
            model.LitigationARBName = source.LitigationARBName ?? "";
            model.LitigationJudgmentVersion = source.LitigationJudgmentVersion?.ToString() ?? "";
            model.LitigationPropertyTableVersion = source.LitigationPropertyTableVersion?.ToString() ?? "";
            model.TaxCalcCombinePenaltyAndInterest = source.TaxCalcCombinePenaltyAndInterest;
            model.TaxCalcRoundMoisFeesSeparately = source.TaxCalcRoundMoisFeesSeparately;
            model.SubjurisdictionsArePlaintiffs = source.SubjurisdictionsArePlaintiffs;
            model.BranchOffice = new KeyAndDescriptionReactModel(source.BranchOffice);
            model.FieldOffice = new KeyAndDescriptionReactModel(source.FieldOffice);
            model.SuitContactOffice = new KeyAndDescriptionReactModel(source.SuitContactOffice);
            model.LetterheadOffice = new KeyAndDescriptionReactModel(source.LetterheadOffice);
            model.SigningAttorney = new KeyAndDescriptionReactModel(source.SigningAttorney);
            model.SecondaryAttorney = new KeyAndDescriptionReactModel(source.SecondaryAttorney);
            model.LegalAssistant = new KeyAndDescriptionReactModel(source.LegalAssistant);
            model.PaymentAddressType = new KeyAndDescriptionReactModel(source.PaymentAddressType);
            model.TaxCalcRoundingType = new KeyAndDescriptionReactModel(source.TaxCalcRoundingType);

            model.Subjurisdictions = source.Subjurisdictions
                .OrderBy(x=>x.DisplayOrderNumber)
                .ThenBy(x=>x.SubjurisdictionCode)
                .Select(x => new KeyAndDescriptionReactModel(x))
                .ToList();
            model.NumberOfDaysToPostDateLetters = source.NumberOfDaysToPostDateLetters.ToString();
            model.TacLetterCopies = source.TacLetterCopies;
            model.CoverLetterToTac = source.CoverLetterToTac;
            model.TacPetitionCopy = source.TacPetitionCopy;
            model.SendIntervenorPetition = source.SendIntervenorPetition;
            model.SuitProcessingInstructions = _mediator.TryGetSuitProcessingInstruction(source.Key)?.Instructions ?? "";
            model.JurisdictionDataloadComment = _mediator.Send(new TryGetJurisdictionDataloadCommentByKey.Request(source.Key)).Result?.Comment ?? "";
            model.IgnoreClientSuitCauseNumber = source.IgnoreClientSuitCauseNumber;
            model.IgnoreClientBankruptcyCodes = source.IgnoreClientBankruptcyCodes;
            model.SuitAlternatePhone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.SuitAlternatePhone)).Result;
            if (source.EntityType == JurisdictionEntityType.TaxOffice && !source.IsTaxCollectionJurisdiction)
            {
                source.EntityType = JurisdictionEntityType.AppraisalDistrict;
            }
            else if (source.EntityType == JurisdictionEntityType.AppraisalReviewBoard && !source.IsLitigationJurisdiction)
            {
                source.EntityType = JurisdictionEntityType.TaxOffice;
            }

            model.EntityType = new KeyAndDescriptionReactModel(source.EntityType);

            return model;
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

        protected override JurisdictionReactModel Handle(Request request)
        {
            return Convert(request.Jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionReactModel>
        {
            public Request([NotNull] Jurisdiction jurisdiction)
            {
                Jurisdiction = jurisdiction ?? throw new ArgumentNullException(nameof(jurisdiction));
            }

            public Jurisdiction Jurisdiction { get; }
        }
    }
}