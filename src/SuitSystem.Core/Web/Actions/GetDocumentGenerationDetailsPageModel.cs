using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using TypeGen.Core.TypeAnnotations;

using CreditsForCase = SuitSystem.Core.Web.Models.JSON.CreditsForCase;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetDocumentGenerationDetailsPageModel : RequestHandler<GetDocumentGenerationDetailsPageModel.Request, DocumentGenerationDetailsPageModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDocumentGenerationDetailsPageModel(
            IMediator mediator,
            IDropDownListValueService dropDownListValueService,
            IRepository repository,
            IValidationService validationService)
        {
            _mediator = mediator;
            _dropDownListValueService = dropDownListValueService;
            _repository = repository;
            _validationService = validationService;
        }

        private DocumentGenerationDetailsPageModel Get(Request request)
        {
            var documentSelectionType = DocumentSelectionType.GetFor(request.EntityType);
            var entityId = documentSelectionType.GetIntId(_mediator, request.EntityId);
            if (!documentSelectionType.IsValidEntity(_mediator, entityId))
            {
                return new DocumentGenerationDetailsPageModel
                {
                    Alert = Alert.Failure($"{documentSelectionType.Description} doesn't exist in the system.")
                };
            }

            var cases = documentSelectionType.GetOrderedCases(_mediator, entityId, request.SelectedItems.Select(x => x.ToInt32()).ToList()).ToList();

            if (!request.IsReleaseOfLisPendens && (documentSelectionType == DocumentSelectionType.Case || documentSelectionType == DocumentSelectionType.CaseSet))
            {
                if (cases.All(x => x.Inactive))
                {
                    return new DocumentGenerationDetailsPageModel
                    {
                        Alert = Alert.Failure("Only Release of Lis Pendens can be generated at this point.")
                    };
                }
            }

            var documentTypes = request.DocumentTypes.Select(DocumentType.GetFor).ToList();
            var currentDate = _mediator.CurrentDateTime();

            var documentGenerationModel = _mediator.Send(new GetDocumentGenerationModel.Request(documentSelectionType, documentTypes, request.DocumentCategory, entityId)).Result;
            if (!documentGenerationModel.Alert.IsSuccess())
            {
                return new DocumentGenerationDetailsPageModel
                {
                    Alert = documentGenerationModel.Alert
                };
            }
            var model = new DocumentGenerationDetailsPageModel
            {
                DocumentGeneration = documentGenerationModel
            };

            var orderedCases = new List<Case>();
            Case defaultCase;
            IList<Defendant> activeDefendants;
            IList<Tract> activeTracts;
            List<CaseAttorney> caseAttorneys;
            List<NonMvbaAttorney> nonMvbaClientAttorneys = null;
            List<NonMvbaAttorney> defendantAttorneys = null;
            Setting setting = null;

            var selectRule106Defendants = true;
            var adLitemAttorneys = new List<NonMvbaAttorney>();
            if (documentSelectionType == DocumentSelectionType.Case)
            {
                var (@case, caseAlert) = _mediator.TryGetCaseOrAlert(request.EntityId); // not checked
                if (@case is null)
                {
                    return new DocumentGenerationDetailsPageModel
                    {
                        Alert = caseAlert
                    };
                }

                defaultCase = @case;
                orderedCases.Add(@case);
                selectRule106Defendants = false;
                activeDefendants = defaultCase.ActiveDefendants.OrderBy(x => x.DisplayOrderNumber).ToList();
                activeTracts = defaultCase.ActiveTracts.OrderBy(x => x.DisplayOrderNumber).ToList();
                nonMvbaClientAttorneys = _mediator.Send(new GetNonMvbaClientAttorneys.Request(@case)).Result.ToList();
                caseAttorneys = _mediator.Send(new GetCaseAttorneys.Request(orderedCases)).Result.ToList();
                defendantAttorneys = _mediator.Send(new GetDefendantAttorneys.Request(@case)).Result;
                var adLitemAttorney = _mediator.Send(new GetAdLitemAttorney.Request(@case)).Result;
                adLitemAttorneys = adLitemAttorney is null
                    ? new List<NonMvbaAttorney>()
                    : new List<NonMvbaAttorney>
                    {
                        adLitemAttorney
                    };
            }
            else if (documentSelectionType == DocumentSelectionType.Sale)
            {
                var sale = _mediator.GetSale(entityId);
                var orderedCasesDictionary = sale.GetOrderedCases().Distinct()
                    .Select((c, i) => new { @case = c, index = i })
                    .ToDictionary(x => x.@case, x => x.index);

                orderedCases = sale.Tracts
                    .Where(x => x.Status != TractSaleStatus.Withdrawn)
                    .Select(x => x.Tract.Case)
                    .Distinct()
                    .OrderBy(x => orderedCasesDictionary[x])
                    .ToList();

                var saleDefendants = orderedCases.SelectMany(x => x.ActiveDefendants);
                activeDefendants = _mediator.Send(new GetDefendants.Request(orderedCases)).Result.ToList().Intersect(saleDefendants).ToList();
                caseAttorneys = _mediator.Send(new GetCaseAttorneys.Request(orderedCases)).Result.ToList();
                defaultCase = null;
                activeTracts = null;
            }
            else if (documentSelectionType == DocumentSelectionType.Setting)
            {
                setting = _mediator.GetSetting(entityId);
                model.SettingDate = setting.SettingDate;
                model.SettingTime = setting.SettingTime.GetDisplayTime();
                model.OtherLocation = setting.OtherLocation;
                model.ShowOtherLocation = !string.IsNullOrEmpty(setting.OtherLocation);
                model.HideServiceAddressColumn = true;
                orderedCases = cases;
                defaultCase = orderedCases.FirstOrDefault();
                activeDefendants = orderedCases.SelectMany(x => x.ActiveDefendants).ToList();
                activeTracts = orderedCases.SelectMany(x => x.ActiveTracts).ToList();
                caseAttorneys = _mediator.Send(new GetCaseAttorneys.Request(orderedCases)).Result.ToList();
            }
            else
            {
                orderedCases = cases;
                defaultCase = orderedCases.FirstOrDefault();
                model.HasOrderedCases = true;
                activeDefendants = orderedCases.SelectMany(x => x.ActiveDefendants).ToList();
                activeTracts = orderedCases.SelectMany(x => x.ActiveTracts).ToList();
                caseAttorneys = _mediator.Send(new GetCaseAttorneys.Request(orderedCases)).Result.ToList();
            }

            model.OrderedCases = _mediator.Send(new GetOrderedCasesForDocumentGeneration.Request(orderedCases, documentTypes)).Result;
            model.HasOrderedCases = model.OrderedCases.Any();

            // alphabetical please
            SetAbstractOfJudgmentRecordingInformation(model, documentTypes);
            SetAdLitemAttorney(model, documentTypes, adLitemAttorneys);
            SetAlternateServiceMethodText(model, documentTypes);
            SetClerkOrAttorneySignatureSelection(model, documentTypes);
            SetCredits(model, documentTypes, orderedCases);
            SetDeadlineDate(model, documentTypes);
            SetDefendantAttorneys(model, documentTypes, defendantAttorneys);
            SetDefendantsForWaiverOfService(model, documentTypes, orderedCases);
            SetDefendantsToDismissOrRelease(model, documentTypes, activeDefendants);
            SetFileDate(model, documentTypes);
            SetFirstPublicationDate(model, documentTypes);
            SetHideAnswerColumn(model, documentTypes);
            SetJudgmentDate(model, documentTypes, documentSelectionType, request);
            SetInterventionAmendNumber(model, documentTypes, defaultCase);
            SetIssueDate(model, documentTypes, currentDate);
            SetIssueTime(model, documentTypes);
            SetLetterDate(model, documentTypes, currentDate);
            SetDismissDate(model, documentTypes, currentDate);
            SetLisPendensRecordingInformation(model, documentTypes);
            SetNewspaper(model, documentTypes, defaultCase);
            SetNotaryCounty(model, documentTypes);
            SetNonMvbaClientAttorneys(model, documentTypes, nonMvbaClientAttorneys);
            SetOptionToGenerateCertificateOfService(model, documentTypes);
            SetOptionToGenerateTaxSchedule(model, documentTypes, activeTracts);
            SetOptionToGenerateWithoutDocuments(model, documentTypes);
            SetOptionToIncludeCoverLetter(model, documentTypes);
            SetOptionToIncludeSignature(model, documentTypes);
            SetOptionToUseBlankLineForFileDate(model, documentTypes);
            SetOverrideTrialCourt(model, documentTypes, defaultCase, setting);
            SetPetitionAmendNumber(model, documentTypes, defaultCase);
            SetReasonToRetain(model, documentTypes, orderedCases);
            SetReference(model, documentTypes);
            SetReturnDate(model, documentTypes, currentDate);
            SetSaleDate(model, documentTypes, currentDate);
            SetSaleOfficerAndDeputy(model, documentTypes, defaultCase);
            SetSaleTime(model, documentTypes);
            SetSecondPublicationDate(model, documentTypes);
            SetSecondaryAttorneyDropDown(model, documentTypes, defaultCase);
            SetSecondaryAttorneyName(model, documentTypes, defaultCase);
            SetSeizureDate(model, documentTypes, currentDate);
            SetSelectedAttorneys(model, documentTypes, caseAttorneys);
            SetSelectedDefendantsForCitation(model, documentTypes, activeDefendants);
            SetSelectedDefendantsForCitationByPosting(model, documentTypes, activeDefendants);
            SetSelectedDefendantsForCitationByPublication(model, documentTypes, activeDefendants);
            SetSelectedDefendantsForMilitaryServiceAffidavit(model, documentTypes, activeDefendants);
            SetSelectedDefendantsForNotice(model, documentTypes, activeDefendants);
            SetSelectedDefendantsForRule106MotionAndOrder(model, documentTypes, activeDefendants, selectRule106Defendants);
            SetSelectedDefendantsMaintainOrder(model, documentTypes, orderedCases);
            SetSelectedDefendantsWithoutAttorney(model, documentTypes, orderedCases);
            SetSelectedTracts(model, documentTypes, activeTracts);
            SetSelectedTractsForLisPendens(model, documentTypes, activeTracts);
            SetSelectedTractsForCTASchedule(model, documentTypes, activeTracts);
            SetHasDateTime(model, documentTypes);
            SetShowTaxWarrantDismissalMessage(model, documentTypes);
            SetSignDayMonthYear(model, documentTypes, currentDate);
            SetSigningAttorney(model, documentTypes, defaultCase);
            SetSubjectPremises(model, documentTypes);
            SetTaxCalculationMonthAndYear(model, documentTypes, currentDate);
            SetTaxYearToBeExcluded(model, documentTypes);
            SetTractsToDismissOrRelease(model, documentTypes, activeTracts);
            // alphabetical please

            var validations = _validationService.For<DocumentGenerationDetailsPageModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);

            return model;
        }

        private static void SetAbstractOfJudgmentRecordingInformation(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasAbstractOfJudgmentRecordingInformation = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedAbstractOfJudgmentRecordingInformation>(documentTypes);
        }

        private static void SetAdLitemAttorney(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<NonMvbaAttorney> adLitemAttorneys)
        {
            model.HasAdLitemAttorney = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedAdLitemAttorney>(documentTypes);
            if (!model.HasAdLitemAttorney)
            {
                return;
            }

            model.AdLitemAttorneys = adLitemAttorneys.Select(x => new KeyValue(x.BarNumber, x.Name)).ToList();
        }

        private static void SetNonMvbaClientAttorneys(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<NonMvbaAttorney> nonMvbaClientAttorneys)
        {
            model.HasNonMvbaClientAttorneys = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedNonMvbaClientAttorneys>(documentTypes);
            if (!model.HasNonMvbaClientAttorneys || nonMvbaClientAttorneys is null)
            {
                return;
            }

            model.NonMvbaClientAttorneys = nonMvbaClientAttorneys.Select(x => new KeyValue(x.BarNumber, x.Name)).ToList();
        }

        private static void SetAlternateServiceMethodText(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasAlternateServiceMethodText = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedAlternateServiceMethodText>(documentTypes);
            if (!model.HasAlternateServiceMethodText)
            {
                return;
            }

            model.AlternateServiceMethod = "leaving a true copy of the citation with anyone over sixteen years of age at the location(s) described in the Officer's Affidavit, which is the Defendant's usual place of abode, or if no one over sixteen years of age is at said location, by affixing to the front door or front entry of the Defendant's usual place of abode";
        }

        private void SetClerkOrAttorneySignatureSelection(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasClerkOrAttorneySignatureSelection = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedClerkOrAttorneySignatureSelection>(documentTypes);
            if (!model.HasClerkOrAttorneySignatureSelection)
            {
                return;
            }

            model.ClerkOrAttorneySignatureSelection = _mediator.Send(new GetClerkOrAttorneySignatureTypesRadioButtonList.Request(ClerkOrAttorneySignatureType.Clerk)).Result;
        }

        private static void SetCredits(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Case> orderedCases)
        {
            model.HasCredits = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedCredits>(documentTypes);

            model.CreditsForCases = orderedCases
                .Select(GetCreditsForCase)
                .ToList();
        }

        private static CreditsForCase GetCreditsForCase(Case x)
        {
            return new CreditsForCase
            {
                CaseId = x.Id,
                CaseDetails = x.GetCaseDetails()
            };
        }

        private static void SetDeadlineDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasDeadlineDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedDeadlineDate>(documentTypes);
        }

        private static void SetDefendantAttorneys(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<NonMvbaAttorney> defendantAttorneys)
        {
            model.HasDefendantAttorneys = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedDefendantAttorneys>(documentTypes);
            if (!model.HasDefendantAttorneys || defendantAttorneys is null)
            {
                return;
            }

            model.DefendantAttorneys = defendantAttorneys.Select(x => new KeyValue(x.BarNumber, x.Name)).ToList();
        }

        private static void SetSelectedDefendantsForMilitaryServiceAffidavit(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Defendant> activeDefendants)
        {
            model.HasSelectedDefendantsForMilitaryServiceAffidavit = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsForMilitaryServiceAffidavit>(documentTypes);
            if (!model.HasSelectedDefendantsForMilitaryServiceAffidavit)
            {
                return;
            }

            model.MilitaryServiceAffidavitDefendants = DocumentType.GetDefendantsForMilitaryServiceAffidavit(activeDefendants).Select(x => new KeyValue(x.Id, x.Name, true)).ToList();
        }

        private void SetDefendantsForWaiverOfService(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, List<Case> orderedCases)
        {
            model.HasDefendantsForWaiverOfService = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedDefendantsForWaiverOfService>(documentTypes);
            if (!model.HasDefendantsForWaiverOfService)
            {
                return;
            }

            model.DefendantsForWaiverOfService = _mediator.Send(new GetWaiverOfServiceDefendantsForDocumentGeneration.Request(orderedCases)).Result;
        }

        private static void SetDefendantsToDismissOrRelease(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Defendant> activeDefendants)
        {
            model.HasDefendantsToDismissOrRelease = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedDefendantsToDismissOrRelease>(documentTypes);
            if (!model.HasDefendantsToDismissOrRelease)
            {
                return;
            }

            model.DefendantsToDismissOrRelease = activeDefendants.Select(x => new KeyValue(x.Id, x.Name)).ToList();
        }

        private static void SetFileDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasFileDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedFileDate>(documentTypes);
        }

        private static void SetFirstPublicationDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasFirstPublicationDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedFirstPublicationDate>(documentTypes);
        }

        private static void SetHideAnswerColumn(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HideAnswerColumn = documentTypes.All(x => x.Category == DocumentCategory.Miscellaneous);
        }

        private static void SetInterventionAmendNumber(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, Case defaultCase)
        {
            model.HasInterventionAmendNumber = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedInterventionAmendNumber>(documentTypes);
            if (!model.HasInterventionAmendNumber)
            {
                return;
            }

            if (model.HasOrderedCases)
            {
                foreach (var @case in model.OrderedCases)
                {
                    @case.HasInterventionAmendNumber = true;
                }
            }

            model.InterventionAmendNumber = defaultCase.InterventionAmendNumber;
        }

        private void SetIssueDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasIssueDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedIssueDate>(documentTypes);
            if (!model.HasIssueDate)
            {
                return;
            }

            model.IssueDay = _mediator.Send(new GetDaysDropDownList.Request()).Result;
            model.IssueMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result;
            model.IssueYear = currentDate.Year;
        }

        private static void SetIssueTime(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasIssueTime = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedIssueDateTime>(documentTypes);
        }

        private static void SetLetterDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasLetterDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedLetterDate>(documentTypes);
            if (!model.HasLetterDate)
            {
                return;
            }

            model.LetterDate = currentDate;
        }

        private static void SetDismissDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasDismissDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedDismissDate>(documentTypes);
            if (!model.HasDismissDate)
            {
                return;
            }

            model.DismissDate = currentDate;
        }

        private void SetJudgmentDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DocumentSelectionType documentSelectionType, Request documentSelectorModel)
        {
            model.HasJudgmentDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedJudgmentDate>(documentTypes);
            if (!model.HasJudgmentDate)
            {
                return;
            }

            if (documentSelectionType == DocumentSelectionType.Setting)
            {
                var id = documentSelectionType.GetIntId(_mediator, documentSelectorModel.EntityId);
                var setting = _mediator.GetSetting(id);
                model.JudgmentDate = setting.SettingDate;
            }
        }

        private static void SetLisPendensRecordingInformation(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.ShowTaxWarrantDismissalMessage = documentTypes.Contains(DocumentType.DismissalAndDissolution);
        }

        private void SetNewspaper(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, Case defaultCase)
        {
            model.HasNewspaper = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedNewspaper>(documentTypes);
            if (!model.HasNewspaper || defaultCase is null)
            {
                return;
            }

            model.Newspaper = new DropDownListModel
            {
                Values = defaultCase.FilingCounty is null 
                    ? new List<KeyValue>() 
                    : GetActiveNewspapersAndCaseNewspaperOrderedByName(defaultCase.FilingCounty)
                        .Select(x => new KeyValue(x.Id, x.Name))
                        .ToList()
            };
        }

        private IOrderedEnumerable<Newspaper> GetActiveNewspapersAndCaseNewspaperOrderedByName(County county)
        {
            return _repository.GetAll(new GetNewspapersByCountyQuery(county))
                .WhereActiveOrInUse()
                .OrderBy(x => x.Name);
        }

        private static void SetNotaryCounty(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasNotaryCounty = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedNotaryCounty>(documentTypes);
        }

        private static void SetOptionToGenerateCertificateOfService(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasOptionToGenerateCertificateOfService = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToGenerateCertificateOfService>(documentTypes);
        }

        private static void SetOptionToGenerateTaxSchedule(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IList<Tract> activeTracts)
        {
            model.HasOptionToGenerateTaxSchedule = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToGenerateTaxSchedule>(documentTypes);
            if (!model.HasOptionToGenerateTaxSchedule || !activeTracts.Any())
            {
                return;
            }

            model.GenerateTaxSchedule = TractPropertyAccountFilter.Active.GetFrom(activeTracts.FirstOrDefault().ToNonNull())
                .FirstOrDefault()?.Jurisdiction.CreateTaxSchedule ?? false;
        }

        private static void SetOptionToGenerateWithoutDocuments(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasOptionToGenerateWithoutDocuments = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToGenerateWithoutDocuments>(documentTypes);
        }

        private static void SetOptionToIncludeCoverLetter(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasOptionToIncludeCoverLetter = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToIncludeCoverLetter>(documentTypes);
            if (!model.HasOptionToIncludeCoverLetter)
            {
                return;
            }

            model.IncludeCoverLetter = true;
        }

        private static void SetOptionToIncludeSignature(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasOptionToIncludeSignature = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToIncludeSignature>(documentTypes);
        }

        private static void SetOptionToUseBlankLineForFileDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasOptionToUseBlankLineForFileDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToUseBlankLineForFileDate>(documentTypes);
        }

        private void SetOverrideTrialCourt(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, Case defaultCase, [CanBeNull] Setting setting)
        {
            model.HasOverrideTrialCourt = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOverrideTrialCourt>(documentTypes);
            if (!model.HasOverrideTrialCourt)
            {
                return;
            }

            model.SettingLocation = _mediator.Send(new GetSettingLocationTypesDropDownList.Request(SettingLocationType.GetDefault())).Result;
            if (!(setting is null))
            {
                model.SettingLocation.SelectedValue = GetSettingLocationTypesDropDownList.GetItem(setting.SettingLocationType.OrDefault());
            }

            model.CourtType = _mediator.Send(new GetCourtTypesDropDownList.Request(setting?.CourtType ?? defaultCase.FilingCourtType)).Result;
            model.CourtNumber = new DropDownListModel
            {
                Values = _mediator.Send(new GetActiveStateCourtsAndCaseCourtInCountyOrderedByCourtNumber.Request(defaultCase.FilingCounty, defaultCase.FilingCourt)).Result
                    .Select(x => new KeyValue(x.Id, x.CourtNumber)).ToList(),
            };
            if (!(setting?.Court is null))
            {
                model.CourtNumber.SelectedValue = new KeyValue(setting.Court.Id, setting.Court.CourtNumber);
            }
            else if (!(defaultCase.FilingCourt is null))
            {
                model.CourtNumber.SelectedValue = new KeyValue(defaultCase.FilingCourt.Id, defaultCase.FilingCourt.CourtNumber);
            }
        }

        private static void SetPetitionAmendNumber(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, Case defaultCase)
        {
            model.HasPetitionAmendNumber = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedPetitionAmendNumber>(documentTypes);
            if (!model.HasPetitionAmendNumber)
            {
                return;
            }

            if (model.HasOrderedCases)
            {
                foreach (var @case in model.OrderedCases)
                {
                    @case.HasPetitionAmendNumber = true;
                }
            }

            model.PetitionAmendNumber = defaultCase.PetitionAmendNumber;
        }

        private static void SetReasonToRetain(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Case> orderedCases)
        {
            model.HasReasonToRetain = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedReasonToRetain>(documentTypes);
            model.RetainReasons = new DropDownListModel
            {
                Values = RetainReason.GetAll().Select(x => new KeyValue(x.Key, x.Description)).ToList()
            };
            model.ReasonToRetainForCases = orderedCases
                .Select(GetReasonToRetainForCase)
                .ToList();
        }

        private static ReasonToRetainForCase GetReasonToRetainForCase(Case x)
        {
            return new ReasonToRetainForCase
            {
                CaseId = x.Id,
                CaseDetails = x.GetCaseDetails(),
                RetainReason = new KeyValue(RetainReason.ActivelyProsecuting.Key, RetainReason.ActivelyProsecuting.Description)
            };
        }

        private static void SetReference(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasReference = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedReference>(documentTypes);
        }

        private void SetReturnDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasReturnDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedReturnDate>(documentTypes);
            if (!model.HasReturnDate)
            {
                return;
            }

            model.ReturnDay = _mediator.Send(new GetDaysDropDownList.Request()).Result;
            model.ReturnMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result;
            model.ReturnYear = currentDate.Year;
        }

        private void SetSaleDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasSaleDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSaleDayMonthYear>(documentTypes);
            if (!model.HasSaleDate)
            {
                return;
            }

            model.SaleDay = _mediator.Send(new GetDaysDropDownList.Request()).Result;
            model.SaleMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result;
            model.SaleYear = currentDate.Year;
        }

        private void SetSaleOfficerAndDeputy(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, Case defaultCase)
        {
            model.HasSaleOfficerAndDeputy = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSaleOfficerAndDeputy>(documentTypes);
            if (!model.HasSaleOfficerAndDeputy || defaultCase is null)
            {
                return;
            }

            model.SaleOfficer = new DropDownListModel
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                Values = _dropDownListValueService.GetActiveLawOfficersInCountyAndCaseLawOfficerOrderedByName(defaultCase.FilingCounty, null)
                    .Select(x => new KeyValue(x.Id, $"{x.LawOfficerType.Description}: {x.Name}")).ToList()
            };
        }

        private static void SetSaleTime(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasSaleTime = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSaleTime>(documentTypes);
        }

        private void SetSecondaryAttorneyDropDown(DocumentGenerationDetailsPageModel model, IList<DocumentType> documentTypes, [CanBeNull] Case defaultCase)
        {
            model.HasSecondaryAttorneyDropDown = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSigningAttorney>(documentTypes) && GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSecondaryAttorney>(documentTypes);

            if (!model.HasSecondaryAttorneyDropDown)
            {
                return;
            }

            var secondaryAttorney = defaultCase?.SecondaryAttorney;

            model.SecondaryAttorney = _mediator.Send(new GetActiveAndSelectedAttorneysDropDownList.Request(secondaryAttorney)).Result;
        }

        private static void SetSecondaryAttorneyName(DocumentGenerationDetailsPageModel model, IList<DocumentType> documentTypes, [CanBeNull] Case defaultCase)
        {
            model.HasSecondaryAttorneyName = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSigningAttorney>(documentTypes) && GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSecondaryAttorney>(documentTypes);

            if (!model.HasSecondaryAttorneyName)
            {
                return;
            }

            model.SecondaryAttorneyName = "None";
            var secondaryAttorney = defaultCase?.SecondaryAttorney;
            if (!(secondaryAttorney is null))
            {
                model.SecondaryAttorneyName = defaultCase.SecondaryAttorneyDisplay;
            }
        }

        private static void SetSecondPublicationDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasSecondPublicationDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSecondPublicationDate>(documentTypes);
        }

        private void SetSeizureDate(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasSeizureDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSeizureDayMonthYear>(documentTypes);
            if (!model.HasSeizureDate)
            {
                return;
            }

            model.SeizureDay = _mediator.Send(new GetDaysDropDownList.Request()).Result;
            model.SeizureMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result;
            model.SeizureYear = currentDate.Year;
        }

        private static void SetSelectedAttorneys(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<CaseAttorney> caseAttorneys)
        {
            model.HasSelectedAttorneys = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedAttorneys>(documentTypes);
            if (!model.HasSelectedAttorneys)
            {
                return;
            }

            model.Attorneys = caseAttorneys
                .Where(x => x.Attorney != null) // *** do not replace != with is check here
                .Select(GetLetterAttorneyModel)
                .ToList();
        }

        private static LetterAttorneyModel GetLetterAttorneyModel(CaseAttorney x)
        {
            return new LetterAttorneyModel
            {
                Key = x.CreateKey().ToString(),
                Name = x.Attorney.Name,
                Address = x.Attorney.Address?.FormatUsingCommaSeparator() ?? "",
                CauseNumber = x.Case.GetCaseNumber()
            };
        }

        private static void SetSelectedDefendantsForCitation(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Defendant> activeDefendants)
        {
            model.HasSelectedDefendantsForCitation = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsForCitation>(documentTypes);
            if (!model.HasSelectedDefendantsForCitation)
            {
                return;
            }

            model.CitationsFor = DocumentType.GetDefendantsForCitationsFrom(activeDefendants).ToList().Select(x => new KeyValue(x.Id, x.Name, true)).ToList();
        }

        private static void SetSelectedDefendantsForCitationByPosting(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Defendant> activeDefendants)
        {
            model.HasSelectedDefendantsForCitationByPosting = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsForCitationByPosting>(documentTypes);
            if (!model.HasSelectedDefendantsForCitationByPosting)
            {
                return;
            }

            model.CitationsByPostingFor = DocumentType.GetDefendantsForCitationsByPostingFrom(activeDefendants).ToList().Select(x => new KeyValue(x.Id, x.Name, true)).ToList();
        }

        private static void SetSelectedDefendantsForCitationByPublication(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Defendant> activeDefendants)
        {
            model.HasSelectedDefendantsForCitationByPublication = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsForCitationByPublication>(documentTypes);
            if (!model.HasSelectedDefendantsForCitationByPublication)
            {
                return;
            }

            model.CitationsByPublicationFor = DocumentType.GetDefendantsForCitationsByPublicationFrom(activeDefendants).ToList().Select(x => new KeyValue(x.Id, x.Name, true)).ToList();
        }

        private static void SetSelectedDefendantsForNotice(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Defendant> activeDefendants)
        {
            model.HasSelectedDefendantsForNotice = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsForNotice>(documentTypes);
            if (!model.HasSelectedDefendantsForNotice)
            {
                return;
            }

            model.DefendantsForNotice = DocumentType
                .GetDefendantsForNoticeOfOrderFrom(activeDefendants)
                .Select(x => new KeyValue(x.Id, x.Name, true))
                .ToList();
        }

        private static void SetSelectedDefendantsForRule106MotionAndOrder(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Defendant> activeDefendants, bool selectRule106Defendants)
        {
            model.HasSelectedDefendantsForRule106MotionAndOrder = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsForRule106MotionAndOrder>(documentTypes);
            if (!model.HasSelectedDefendantsForRule106MotionAndOrder)
            {
                return;
            }

            model.Rule106Defendants = DocumentType.GetDefendantsForRule106From(activeDefendants).ToList().Select(x => new KeyValue(x.Id, x.Name, selectRule106Defendants)).ToList();
        }

        private void SetSelectedDefendantsMaintainOrder(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, List<Case> orderedCases)
        {
            model.HasSelectedDefendantsMaintainOrder = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsMaintainOrder>(documentTypes);
            if (!model.HasSelectedDefendantsMaintainOrder)
            {
                return;
            }

            if (!orderedCases.SelectMany(x=>x.ActiveDefendants).Any())
            {
                model.Alert = Alert.Warning("Cannot generate letters because there are no active defendants.", 422);
            }

            if (!_mediator.Send(new GetDefendantsWithAttorneys.Request(orderedCases)).Result.Any())
            {
                model.Alert = Alert.Warning("Cannot generate letters because no defendants have mailing addresses or Answer attorneys.", 422);
            }

            model.Defendants = _mediator.Send(new GetDefendantsForDocumentGeneration.Request(orderedCases)).Result;
        }

        private void SetSelectedDefendantsWithoutAttorney(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, List<Case> orderedCases)
        {
            model.HasSelectedDefendantsWithoutAttorney = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedDefendantsWithoutAttorneys>(documentTypes);
            if (!model.HasSelectedDefendantsWithoutAttorney)
            {
                return;
            }

            model.DefendantsWithoutAttorneys = _mediator.Send(new GetDefendantsWithoutAttorneysForDocumentGeneration.Request(orderedCases)).Result;
        }

        private static void SetSelectedTracts(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Tract> activeTracts)
        {
            model.HasSelectedTracts = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedTracts>(documentTypes);
            if (!model.HasSelectedTracts)
            {
                return;
            }

            model.Tracts = activeTracts.Select(x => new KeyValue(x.Id, $"{x.AccountNumber}: {x.LegalDescription}", true)).ToList();
        }

        private static void SetSelectedTractsForLisPendens(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Tract> activeTracts)
        {
            model.HasSelectedTractsForLisPendens = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedTractsForLisPendens>(documentTypes);
            if (!model.HasSelectedTractsForLisPendens)
            {
                return;
            }

            model.TractsForLisPendens = DocumentTypeTractsForTemplateType.GetTractsForLisPendensFrom(activeTracts).Select(x => new KeyValue(x.Id, $"{x.AccountNumber}: {x.LegalDescription}", true)).ToList();
        }

        private static void SetSelectedTractsForCTASchedule(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Tract> activeTracts)
        {
            model.HasSelectedTractsForCTASchedule = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedTractsForCTASchedule>(documentTypes);
            if (!model.HasSelectedTractsForCTASchedule)
            {
                return;
            }

            model.CTAScheduleFor = activeTracts
                .Select(x => new KeyValue(x.Id, $"{x.AccountNumber}: {x.LegalDescription}", true)).ToList();
        }

        private static void SetHasDateTime(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasSetDateTime = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSetDateTime>(documentTypes);
        }

        private static void SetShowTaxWarrantDismissalMessage(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasLisPendensRecordingInformation = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedLisPendensRecordingInformation>(documentTypes);
        }

        private void SetSignDayMonthYear(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasSignDayMonthYear = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSignDayMonthYear>(documentTypes);
            if (!model.HasSignDayMonthYear)
            {
                return;
            }

            model.SignDay = _mediator.Send(new GetDaysDropDownList.Request()).Result;
            model.SignMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result;
            model.SignYear = currentDate.Year;
        }

        private void SetSigningAttorney(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, [CanBeNull] Case defaultCase)
        {
            model.HasSigningAttorney = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSigningAttorney>(documentTypes);
            if (!model.HasSigningAttorney)
            {
                return;
            }

            model.SigningAttorney = _mediator.Send(new GetActiveAndSelectedAttorneysDropDownList.Request(defaultCase?.SigningAttorney)).Result;
        }

        private static void SetSubjectPremises(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasSubjectPremises = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSubjectPremises>(documentTypes);
        }

        private void SetTaxCalculationMonthAndYear(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, DateTime currentDate)
        {
            model.HasTaxCalculationMonthAndYear = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedTaxCalculationMonthAndYear>(documentTypes);
            if (!model.HasTaxCalculationMonthAndYear)
            {
                return;
            }

            var currentMonth = _mediator.Send(new GetMonth.Request(currentDate.Month)).Result;
            model.TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(currentMonth)).Result;
            model.TaxCalculationYear = currentDate.Year;
        }

        private static void SetTaxYearToBeExcluded(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes)
        {
            model.HasTaxYearToBeExcluded = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedTaxYearToBeExcluded>(documentTypes);
            model.TaxYearToBeExcluded = null;
        }

        private static void SetTractsToDismissOrRelease(DocumentGenerationDetailsPageModel model, IEnumerable<DocumentType> documentTypes, IEnumerable<Tract> activeTracts)
        {
            model.HasTractsToDismissOrRelease = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedTractsToDismissOrRelease>(documentTypes);
            if (!model.HasTractsToDismissOrRelease)
            {
                return;
            }

            model.TractsToDismissOrRelease = activeTracts.Select(x => new KeyValue(x.Id, $"{x.AccountNumber}: {x.LegalDescription}")).ToList();
        }

        protected override DocumentGenerationDetailsPageModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DocumentGenerationDetailsPageModel
                {
                    Alert = alert
                };
            }
            return Get(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationDetailsPageModel>
        {
            public bool IsReleaseOfLisPendens { get; set; }
            [TsNotNull, NotNull]
            public string EntityId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(DocumentSelectionType))]
            public string EntityType { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(DocumentType)), ValidationFieldLabel("Document Type")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> DocumentTypes { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Digits)] // case ids
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SelectedItems { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(DocumentCategory))]
            public string DocumentCategory { get; set; } = "";
        }
    }
}