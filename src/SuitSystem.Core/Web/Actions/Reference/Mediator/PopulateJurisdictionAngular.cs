using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateJurisdictionAngular : RequestHandler<PopulateJurisdictionAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateJurisdictionAngular(
            IRepository repository,
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _repository = repository;
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Alert Populate(IHavePopulateJurisdictionFieldsAngular source, Jurisdiction jurisdiction)
        {
            if (!source.IsValid<Jurisdiction>(out var alert))
            {
                return alert;
            }

            UpdateSummaryReportRecipients(source, jurisdiction);
            UpdateDataloadNotificationRecipients(source, jurisdiction);
            UpdateFilingCounties(source, jurisdiction);

            jurisdiction.IsTaxCollectionJurisdiction = source.IsTaxCollectionJurisdiction;
            jurisdiction.IsLitigationJurisdiction = source.IsLitigationJurisdiction;
            jurisdiction.LitigationClientName = source.LitigationClientName;
            jurisdiction.LitigationClientAcronym = source.LitigationClientAcronym;
            jurisdiction.LitigationOfficerName = source.LitigationOfficerName;

            jurisdiction.SendSummaryReportQuarterly = source.SendSummaryReportQuarterly;
            jurisdiction.IncludeSuitFeesForMassMail = source.IncludeSuitFeesForMassMail;
            jurisdiction.AlternateReturnAddress = _mediator.Send(new ConvertToAddress.Request(source.AlternateReturnAddress)).Result;
            jurisdiction.ClientSoftware = source.ClientSoftware?.SelectedValue?.Key is null ? null : ClientSoftwareType.GetFor(source.ClientSoftware.SelectedValue.Key);

            jurisdiction.ContractLongName = source.ContractLongName ?? "";
            jurisdiction.ContractSortName = source.ContractSortName;
            // ReSharper disable once AssignNullToNotNullAttribute
            jurisdiction.County = GetCountiesDropDownList.TryGetSelectedCounty(source.County);
            jurisdiction.TaxCollectorTitle = source.CollectionOfficerTitle;
            jurisdiction.TaxCollectorCourtesyTitle = source.CollectionOfficerCourtesyTitle?.SelectedValue?.Key is null ? null : CourtesyTitleType.GetFor(source.CollectionOfficerCourtesyTitle.SelectedValue.Key);
            jurisdiction.TaxCollectorName = source.CollectionOfficerName;
            jurisdiction.TaxCollectorSurname = source.CollectionOfficerSurname;
            jurisdiction.AppraisalOfficerTitle = source.AppraisalOfficerTitle;
            jurisdiction.AppraisalOfficerCourtesyTitle = source.AppraisalOfficerCourtesyTitle?.SelectedValue?.Key is null ? null : CourtesyTitleType.GetFor(source.AppraisalOfficerCourtesyTitle.SelectedValue.Key);
            jurisdiction.AppraisalOfficerName = source.AppraisalOfficerName;
            jurisdiction.AppraisalOfficerSurname = source.AppraisalOfficerSurname;
            jurisdiction.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            jurisdiction.AlternatePhoneNumber = source.AlternatePhone;
            jurisdiction.AlternateAddress = _mediator.Send(new ConvertToAddress.Request(source.AlternateAddress)).Result;
            jurisdiction.BankruptcyReturnAddress = _mediator.Send(new ConvertToAddress.Request(source.BankruptcyReturnAddress)).Result;
            jurisdiction.MailingAddress = _mediator.Send(new ConvertToAddress.Request(source.MailingAddress)).Result;
            jurisdiction.BaseTaxType = source.BaseTaxType?.SelectedValue?.Key is null ? null : BaseTaxType.GetFor(source.BaseTaxType.SelectedValue.Key);
            jurisdiction.CollectsTitleResearchFee = source.CollectsTitleResearchFee;
            jurisdiction.CreateTaxSchedule = source.CreateTaxSchedule;
            jurisdiction.GenerateLisPendens = source.GenerateLisPendens;
            jurisdiction.MvbaContactPerson = source.MvbaContactPerson;
            jurisdiction.PlaintiffLongName = source.PlaintiffLongName;
            jurisdiction.TitleResearchFee = source.TitleResearchFee;
            jurisdiction.DisplayOrderNumber = source.DisplayOrderNumber;
            jurisdiction.SubjurisdictionsArePlaintiffs = source.SubjurisdictionsArePlaintiffs;
            jurisdiction.BranchOffice = source.BranchOffice?.SelectedValue?.Key is null ? null : _mediator.TryGetOffice(source.BranchOffice.SelectedValue.Key);
            jurisdiction.FieldOffice = source.FieldOffice?.SelectedValue?.Key is null ? null : _mediator.TryGetOffice(source.FieldOffice.SelectedValue.Key);
            jurisdiction.SuitContactOffice = source.SuitContactOffice?.SelectedValue?.Key is null ? null : _mediator.TryGetOffice(source.SuitContactOffice.SelectedValue.Key);
            jurisdiction.LetterheadOffice = source.LetterheadOffice?.SelectedValue?.Key is null ? null : _mediator.TryGetOffice(source.LetterheadOffice.SelectedValue.Key);
            jurisdiction.SigningAttorney = source.SigningAttorney?.SelectedValue?.Key is null ? null : _mediator.TryGetAttorneyResolveAlias(source.SigningAttorney.SelectedValue.Key);
            jurisdiction.SecondaryAttorney = source.SecondaryAttorney?.SelectedValue?.Key is null ? null : _mediator.TryGetAttorneyResolveAlias(source.SecondaryAttorney.SelectedValue.Key);
            jurisdiction.LegalAssistant = source.LegalAssistant?.SelectedValue?.Key is null ? null : _mediator.TryGetLegalAssistant(source.LegalAssistant.SelectedValue.Key);
            jurisdiction.SuitAlternatePhone = _mediator.Send(new ConvertToPhone.Request(source.SuitAlternatePhone)).Result;
            jurisdiction.PaymentAddressType = source.PaymentAddressType?.SelectedValue?.Key is null ? null : PaymentAddressType.GetFor(source.PaymentAddressType.SelectedValue.Key);
            jurisdiction.MayNotice = source.MayNotice;
            jurisdiction.Client3311 = source.Client3311;
            jurisdiction.TaxLien = source.TaxLien;
            jurisdiction.ContractDate = source.ContractDate;
            jurisdiction.AppraisalLitigationContractDate = source.AppraisalLitigationContractDate;
            jurisdiction.NumberOfDaysToPostDateLetters = source.NumberOfDaysToPostDateLetters;
            jurisdiction.TacLetterCopies = source.TacLetterCopies;
            jurisdiction.CoverLetterToTac = source.CoverLetterToTac;
            jurisdiction.SendIntervenorPetition = source.SendIntervenorPetition;
            jurisdiction.TacPetitionCopy = source.TacPetitionCopy;
            jurisdiction.EntityType = JurisdictionEntityType.GetFor(source.EntityTypeKey);
            jurisdiction.LitigationARBName = source.LitigationARBName;
            jurisdiction.LitigationJudgmentVersion = source.LitigationJudgmentVersion;
            jurisdiction.LitigationPropertyTableVersion = source.LitigationPropertyTableVersion;

            var suitProcessingInstructions = _mediator.TryGetSuitProcessingInstruction(jurisdiction.Key);
            if (suitProcessingInstructions is null && !string.IsNullOrEmpty(source.SuitProcessingInstructions))
            {
                suitProcessingInstructions = new SuitProcessingInstruction
                {
                    JurisdictionKey = jurisdiction.Key
                };
            }

            if (!(suitProcessingInstructions is null))
            {
                suitProcessingInstructions.Instructions = source.SuitProcessingInstructions;
                _mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(suitProcessingInstructions)).Wait();
            }

            var dataloadComment = _mediator.Send(new TryGetJurisdictionDataloadCommentByKey.Request(jurisdiction.Key)).Result;
            if (dataloadComment is null && !string.IsNullOrEmpty(source.JurisdictionDataloadComment))
            {
                dataloadComment = new JurisdictionDataloadComment
                {
                    JurisdictionKey = jurisdiction.Key
                };
            }

            if (!(dataloadComment is null))
            {
                dataloadComment.Comment = source.JurisdictionDataloadComment;
                _mediator.Send(new SaveJurisdictionDataloadCommentToRavenDb.Request(dataloadComment)).Wait();
            }

            jurisdiction.IgnoreClientSuitCauseNumber = source.IgnoreClientSuitCauseNumber;
            jurisdiction.IgnoreClientBankruptcyCodes = source.IgnoreClientBankruptcyCodes;

            var calculationFieldChanged = source.Inactive != jurisdiction.Inactive;
            jurisdiction.Inactive = source.Inactive;

            var taxCalcRoundingTypeBefore = jurisdiction.TaxCalcRoundingType;
            jurisdiction.TaxCalcRoundingType = source.TaxCalcRoundingType?.SelectedValue?.Key is null ? null : TaxCalcRoundingType.GetFor(source.TaxCalcRoundingType.SelectedValue.Key);
            calculationFieldChanged |= taxCalcRoundingTypeBefore != jurisdiction.TaxCalcRoundingType;

            calculationFieldChanged |= source.TaxCalcCombinePenaltyAndInterest != jurisdiction.TaxCalcCombinePenaltyAndInterest;
            jurisdiction.TaxCalcCombinePenaltyAndInterest = source.TaxCalcCombinePenaltyAndInterest;

            calculationFieldChanged |= source.TaxCalcRoundMoisFeesSeparately != jurisdiction.TaxCalcRoundMoisFeesSeparately;
            jurisdiction.TaxCalcRoundMoisFeesSeparately = source.TaxCalcRoundMoisFeesSeparately;

            if (calculationFieldChanged)
            {
                var request = new RecalculateTaxesForJurisdictionOrSubjurisdictionAsync.Request(jurisdiction.JurisdictionCode, reason:RecalculateTaxesForJurisdictionOrSubjurisdictionAsync.RecalcReasonFieldChanged);
                var currentDateTime = _mediator.CurrentDateTime();
                var runAt = currentDateTime.AddMinutes(5);
                _ravenDbMessageRepository.Save(request,
                    _mediator.CurrentUser().LoginName,
                    runAt > currentDateTime ? runAt : (DateTime?)null,
                    nameof(RecalculateTaxesForJurisdictionOrSubjurisdictionAsync) + "_" + jurisdiction.Key);
            }

            return Alert.Empty();
        }

        private static void UpdateSummaryReportRecipients(IHavePopulateJurisdictionFieldsAngular source, Jurisdiction jurisdiction)
        {
            var selectedSummaryReportRecipients = GetUsersMultiSelect.TryGetSelectedUsers(source.SummaryReportRecipients);
            var collectionSynchronizer = new CollectionSynchronizer<User>(selectedSummaryReportRecipients, jurisdiction.SummaryReportRecipients);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(jurisdiction.SummaryReportRecipients.Add);
            collectionSynchronizer.Removed.ForEach(x => jurisdiction.SummaryReportRecipients.Remove(x));
        }

        private void UpdateFilingCounties(IHavePopulateJurisdictionFieldsAngular source, Jurisdiction jurisdiction)
        {
            var selectedFilingCountyIds = source.FilingCounties.SelectedValues.Select(x => x.Id).ToList();
            var selectedFilingCounties = _repository.GetAll(new GetMultipleDomainEntitiesById<County>(selectedFilingCountyIds));
            var collectionSynchronizer = new CollectionSynchronizer<County>(selectedFilingCounties, jurisdiction.FilingCounties);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(jurisdiction.FilingCounties.Add);
            collectionSynchronizer.Removed.ForEach(x => jurisdiction.FilingCounties.Remove(x));
        }

        private static void UpdateDataloadNotificationRecipients(IHavePopulateJurisdictionFieldsAngular source, Jurisdiction jurisdiction)
        {
            var selectedDataloadNotificationRecipients = GetUsersMultiSelect.TryGetSelectedUsers(source.DataloadNotificationRecipients);
            var collectionSynchronizer = new CollectionSynchronizer<User>(selectedDataloadNotificationRecipients, jurisdiction.DataloadNotificationRecipients);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(jurisdiction.DataloadNotificationRecipients.Add);
            collectionSynchronizer.Removed.ForEach(x => jurisdiction.DataloadNotificationRecipients.Remove(x));
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateJurisdictionFieldsAngular source, Jurisdiction jurisdiction)
            {
                Source = source;
                Jurisdiction = jurisdiction;
            }

            public IHavePopulateJurisdictionFieldsAngular Source { get; }
            public Jurisdiction Jurisdiction { get; }
        }
    }
}