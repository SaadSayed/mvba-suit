using System;
using System.Collections.Generic;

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
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateJurisdictionReact : RequestHandler<PopulateJurisdictionReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateJurisdictionReact(
            IRepository repository,
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _repository = repository;
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Alert Populate(IHavePopulateJurisdictionFieldsReact source, Jurisdiction jurisdiction)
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
            jurisdiction.ClientSoftware = source.ClientSoftwareKey is null ? null : ClientSoftwareType.GetFor(source.ClientSoftwareKey); // checked

            jurisdiction.ContractLongName = source.ContractLongName;
            jurisdiction.ContractSortName = source.ContractSortName;
            // ReSharper disable once AssignNullToNotNullAttribute
            jurisdiction.County = GetCountiesDropDownList.TryGetSelectedCounty(source.CountyKey); // checked

            jurisdiction.TaxCollectorTitle = source.CollectionOfficerTitle;
            jurisdiction.TaxCollectorCourtesyTitle = source.CollectionOfficerCourtesyTitleKey is null ? null : CourtesyTitleType.GetFor(source.CollectionOfficerCourtesyTitleKey); // checked
            jurisdiction.TaxCollectorName = source.CollectionOfficerName;
            jurisdiction.TaxCollectorSurname = source.CollectionOfficerSurname;
            jurisdiction.AppraisalOfficerTitle = source.AppraisalOfficerTitle;
            jurisdiction.AppraisalOfficerCourtesyTitle = source.AppraisalOfficerCourtesyTitleKey is null ? null : CourtesyTitleType.GetFor(source.AppraisalOfficerCourtesyTitleKey); // checked
            jurisdiction.AppraisalOfficerName = source.AppraisalOfficerName;
            jurisdiction.AppraisalOfficerSurname = source.AppraisalOfficerSurname;
            jurisdiction.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            jurisdiction.AlternatePhoneNumber = source.AlternatePhone;
            jurisdiction.AlternateAddress = _mediator.Send(new ConvertToAddress.Request(source.AlternateAddress)).Result;
            jurisdiction.BankruptcyReturnAddress = _mediator.Send(new ConvertToAddress.Request(source.BankruptcyReturnAddress)).Result;
            jurisdiction.MailingAddress = _mediator.Send(new ConvertToAddress.Request(source.MailingAddress)).Result;
            jurisdiction.BaseTaxType = source.BaseTaxTypeKey is null ? null : BaseTaxType.GetFor(source.BaseTaxTypeKey);
            jurisdiction.CollectsTitleResearchFee = source.CollectsTitleResearchFee;
            jurisdiction.CreateTaxSchedule = source.CreateTaxSchedule;
            jurisdiction.GenerateLisPendens = source.GenerateLisPendens;
            jurisdiction.MvbaContactPerson = source.MvbaContactPerson;
            jurisdiction.PlaintiffLongName = source.PlaintiffLongName;
            jurisdiction.TitleResearchFee = source.TitleResearchFee.TryGetDecimal(); // checked
            jurisdiction.DisplayOrderNumber = source.DisplayOrderNumber;
            jurisdiction.SubjurisdictionsArePlaintiffs = source.SubjurisdictionsArePlaintiffs;
            jurisdiction.BranchOffice = source.BranchOfficeKey is null ? null : _mediator.TryGetOffice(source.BranchOfficeKey); // checked
            jurisdiction.FieldOffice = source.FieldOfficeKey is null ? null : _mediator.TryGetOffice(source.FieldOfficeKey); // checked
            jurisdiction.SuitContactOffice = source.SuitContactOfficeKey is null ? null : _mediator.TryGetOffice(source.SuitContactOfficeKey); // checked
            jurisdiction.LetterheadOffice = source.LetterheadOfficeKey is null ? null : _mediator.TryGetOffice(source.LetterheadOfficeKey); // checked
            jurisdiction.SigningAttorney = source.SigningAttorneyKey is null ? null : _mediator.TryGetAttorneyResolveAlias(source.SigningAttorneyKey); // checked
            jurisdiction.SecondaryAttorney = source.SecondaryAttorneyKey is null ? null : _mediator.TryGetAttorneyResolveAlias(source.SecondaryAttorneyKey); // checked
            jurisdiction.LegalAssistant = source.LegalAssistantKey is null ? null : _mediator.TryGetLegalAssistant(source.LegalAssistantKey); // checked
            jurisdiction.SuitAlternatePhone = _mediator.Send(new ConvertToPhone.Request(source.SuitAlternatePhone)).Result;
            jurisdiction.PaymentAddressType = source.PaymentAddressTypeKey is null ? null : PaymentAddressType.GetFor(source.PaymentAddressTypeKey); // checked
            jurisdiction.MayNotice = source.MayNotice;
            jurisdiction.Client3311 = source.Client3311;
            jurisdiction.TaxLien = source.TaxLien;
            jurisdiction.ContractDate = source.ContractDate;
            jurisdiction.AppraisalLitigationContractDate = source.AppraisalLitigationContractDate;
            jurisdiction.NumberOfDaysToPostDateLetters = source.NumberOfDaysToPostDateLetters.ToInt32(); // checked
            jurisdiction.TacLetterCopies = source.TacLetterCopies;
            jurisdiction.CoverLetterToTac = source.CoverLetterToTac;
            jurisdiction.SendIntervenorPetition = source.SendIntervenorPetition;
            jurisdiction.TacPetitionCopy = source.TacPetitionCopy;
            jurisdiction.EntityType = JurisdictionEntityType.GetFor(source.EntityTypeKey); // checked
            jurisdiction.LitigationARBName = source.LitigationARBName;
            jurisdiction.LitigationJudgmentVersion = source.LitigationJudgmentVersion.TryGetInt(); // checked
            jurisdiction.LitigationPropertyTableVersion = source.LitigationPropertyTableVersion.TryGetInt(); // checked

            var suitProcessingInstructions = _mediator.TryGetSuitProcessingInstruction(jurisdiction.Key);
            if (!string.IsNullOrEmpty(source.SuitProcessingInstructions))
            {
                if (suitProcessingInstructions is null)
                {
                    suitProcessingInstructions = new SuitProcessingInstruction
                    {
                        JurisdictionKey = jurisdiction.Key
                    };
                }
                suitProcessingInstructions.Instructions = source.SuitProcessingInstructions;
                _mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(suitProcessingInstructions)).Wait();
            }
            else if (!(suitProcessingInstructions is null))
            {
                suitProcessingInstructions.Instructions = source.SuitProcessingInstructions ?? "";
                _mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(suitProcessingInstructions)).Wait();
            }

            var dataloadComment = _mediator.Send(new TryGetJurisdictionDataloadCommentByKey.Request(jurisdiction.Key)).Result;
            if (!string.IsNullOrEmpty(source.JurisdictionDataloadComment))
            {
                if (dataloadComment is null)
                {
                    dataloadComment = new JurisdictionDataloadComment
                    {
                        JurisdictionKey = jurisdiction.Key
                    };
                }

                dataloadComment.Comment = source.JurisdictionDataloadComment;
                _mediator.Send(new SaveJurisdictionDataloadCommentToRavenDb.Request(dataloadComment)).Wait();
            }
            else if (!(dataloadComment is null))
            {
                dataloadComment.Comment = source.JurisdictionDataloadComment ?? "";
                _mediator.Send(new SaveJurisdictionDataloadCommentToRavenDb.Request(dataloadComment)).Wait();
            }

            jurisdiction.IgnoreClientSuitCauseNumber = source.IgnoreClientSuitCauseNumber;
            jurisdiction.IgnoreClientBankruptcyCodes = source.IgnoreClientBankruptcyCodes;

            var calculationFieldChanged = source.Inactive != jurisdiction.Inactive;
            jurisdiction.Inactive = source.Inactive;

            var taxCalcRoundingTypeBefore = jurisdiction.TaxCalcRoundingType;
            jurisdiction.TaxCalcRoundingType = source.TaxCalcRoundingTypeKey is null ? null : TaxCalcRoundingType.GetFor(source.TaxCalcRoundingTypeKey);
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

        private void UpdateSummaryReportRecipients(IHavePopulateJurisdictionFieldsReact source, Jurisdiction jurisdiction)
        {
            var selectedSummaryReportRecipients = _repository.GetAll(new GetMultipleDomainEntitiesByKey<User>(source.SummaryReportRecipientKeys));
            var collectionSynchronizer = new CollectionSynchronizer<User>(selectedSummaryReportRecipients, jurisdiction.SummaryReportRecipients);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(jurisdiction.SummaryReportRecipients.Add);
            collectionSynchronizer.Removed.ForEach(x => jurisdiction.SummaryReportRecipients.Remove(x));
        }

        private void UpdateFilingCounties(IHavePopulateJurisdictionFieldsReact source, Jurisdiction jurisdiction)
        {
            var selectedFilingCountyKeys = source.FilingCountyKeys;
            var selectedFilingCounties = _repository.GetAll(new GetMultipleDomainEntitiesByKey<County>(selectedFilingCountyKeys));
            var collectionSynchronizer = new CollectionSynchronizer<County>(selectedFilingCounties, jurisdiction.FilingCounties);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(jurisdiction.FilingCounties.Add);
            collectionSynchronizer.Removed.ForEach(x => jurisdiction.FilingCounties.Remove(x));
        }

        private void UpdateDataloadNotificationRecipients(IHavePopulateJurisdictionFieldsReact source, Jurisdiction jurisdiction)
        {
            var selectedDataloadNotificationRecipients = _repository.GetAll(new GetMultipleDomainEntitiesByKey<User>(source.DataloadNotificationRecipientKeys));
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
            public Request(IHavePopulateJurisdictionFieldsReact source, Jurisdiction jurisdiction)
            {
                Source = source;
                Jurisdiction = jurisdiction;
            }

            public IHavePopulateJurisdictionFieldsReact Source { get; }
            public Jurisdiction Jurisdiction { get; }
        }
    }
}