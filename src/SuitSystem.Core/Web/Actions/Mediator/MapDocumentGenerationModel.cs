using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

using IHaveAbstractOfJudgmentRecordingInformation = SuitSystem.Core.Web.Models.JSON.IHaveAbstractOfJudgmentRecordingInformation;
using IHaveCredits = SuitSystem.Core.Web.Models.JSON.IHaveCredits;
using IHaveFileDate = SuitSystem.Core.Web.Models.JSON.IHaveFileDate;
using IHaveIssueDate = SuitSystem.Core.Web.Models.JSON.IHaveIssueDate;
using IHaveLisPendensRecordingInformation = SuitSystem.Core.Web.Models.JSON.IHaveLisPendensRecordingInformation;
using IHaveNewspaper = SuitSystem.Core.Web.Models.JSON.IHaveNewspaper;
using IHaveNotaryCounty = SuitSystem.Core.Web.Models.JSON.IHaveNotaryCounty;
using IHaveReturnDate = SuitSystem.Core.Web.Models.JSON.IHaveReturnDate;
using IHaveSigningAttorney = SuitSystem.Core.Web.Models.JSON.IHaveSigningAttorney;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class MapDocumentGenerationModel : RequestHandler<MapDocumentGenerationModel.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapDocumentGenerationModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Map(DocumentGenerationRequestModel source, IDocumentGenerationModel model)
        {
            var notification = new Notification();

            // alphabetical please
            MapAbstractOfJudgmentRecordingInformation(source, model);
            MapAlternateServiceMethodText(source, model);
            MapCredits(source, model);
            MapDefendantsForWaiverOfService(source, model);
            MapDefendantsToDismissOrRelease(source, model);
            MapFileDate(source, model);
            MapFirstPublicationDate(source, model);
            MapInterventionAmendNumber(source, model);
            MapIssueDate(source, model);
            MapLetterDate(source, model);
            MapDismissDate(source, model);
            MapLisPendensRecordingInformation(source, model);
            MapNewspaper(source, model);
            MapNotaryCounty(source, model, notification);
            MapOptionToGenerateWithoutDocuments(source, model);
            MapOptionToIncludeCoverLetter(source, model);
            MapOptionToIncludeSignature(source, model);
            MapOptionToUseBlankLineForFileDate(source, model);
            MapPetitionAmendNumber(source, model);
            MapReturnDayMonthYear(source, model);
            MapSecondPublicationDate(source, model);
            MapSecondaryAttorney(source, model);
            MapSelectedAttorneys(source, model);
            MapSelectedDefendantsForCitation(source, model);
            MapSelectedDefendantsForCitationByPosting(source, model);
            MapSelectedDefendantsForCitationByPublication(source, model);
            MapSelectedDefendantsForRule106MotionAndOrder(source, model);
            MapSelectedDefendantsWithoutAttorney(source, model);
            MapSelectedTractsForLisPendens(source, model);
            MapSignDayMonthYear(source, model, notification);
            MapSigningAttorney(source, model, notification);
            MapTaxCalculationMonthAndYear(source, model);
            MapTractsToDismissOrRelease(source, model);
            // alphabetical please

            return notification;
        }

        private static void MapAbstractOfJudgmentRecordingInformation(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasAbstractOfJudgmentRecordingInformation || !(documentGenerationModel is IHaveAbstractOfJudgmentRecordingInformation model))
            {
                return;
            }

            model.AbstractOfJudgmentRecordingInformation = source.AbstractOfJudgmentRecordingInformation;
        }

        private static void MapAlternateServiceMethodText(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasAlternateServiceMethodText || !(documentGenerationModel is IHaveAlternateServiceMethodText model))
            {
                return;
            }

            model.AlternateServiceMethods = source.AlternateServiceMethod;
        }

        private static void MapCredits(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasCredits || !(documentGenerationModel is IHaveCredits model))
            {
                return;
            }

            model.CreditsForCases = source.CreditsForCases;
        }

        private static void MapDefendantsForWaiverOfService(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasDefendantsForWaiverOfService || !(documentGenerationModel is IHaveDefendantsForWaiverOfService model))
            {
                return;
            }

            model.SelectedDefendantsForWaiverOfService = source.DefendantsForWaiverOfService.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void MapDefendantsToDismissOrRelease(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasDefendantsToDismissOrRelease || !(documentGenerationModel is IHaveInactiveDefendants model) || source.DefendantsToDismissOrRelease is null)
            {
                return;
            }

            model.InActiveDefendants = source.DefendantsToDismissOrRelease.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void MapFileDate(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasFileDate || !(documentGenerationModel is IHaveFileDate model))
            {
                return;
            }

            model.FileDate = source.FileDate.TryGetDate();
        }

        private static void MapFirstPublicationDate(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasFirstPublicationDate || !(documentGenerationModel is IHaveFirstPublicationDate model))
            {
                return;
            }

            model.FirstPublicationDate = source.FirstPublicationDate.TryGetDate();
        }

        private static void MapInterventionAmendNumber(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasInterventionAmendNumber || !(documentGenerationModel is IHaveInterventionAmendNumber model))
            {
                return;
            }

            if (source.DocumentGeneration.EntityType == DocumentSelectionType.CaseSet.Key)
            {
                model.InterventionAmendNumbers = source.OrderedCases.Select(x => x.InterventionAmendNumber).ToList();
            }
            else
            {
                model.InterventionAmendNumber = source.InterventionAmendNumber;
            }
        }

        private static void MapIssueDate(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasIssueDate || !(documentGenerationModel is IHaveIssueDate model))
            {
                return;
            }

            model.IssueYear = source.IssueYear.TryGetYear();

            if (source.IssueDay is null)
            {
                return;
            }

            var issueDay = GetDaysDropDownList.TryGetSelectedDayNumber(source.IssueDay.SelectedValue);
            if (!(issueDay is null))
            {
                model.IssueDay = GenerateLetter.GetDay(issueDay.Value);
            }

            model.IssueMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.IssueMonth)?.MonthName;
        }

        private static void MapLetterDate(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasLetterDate || !(documentGenerationModel is IHaveLetterDate model))
            {
                return;
            }

            model.LetterDate = source.LetterDate.TryGetDate();
        }

        private static void MapDismissDate(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasDismissDate || !(documentGenerationModel is IHaveDismissDate model))
            {
                return;
            }

            model.DismissDate = source.DismissDate.TryGetDate();
        }

        private static void MapLisPendensRecordingInformation(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasLisPendensRecordingInformation || !(documentGenerationModel is IHaveLisPendensRecordingInformation model))
            {
                return;
            }

            model.LisPendensRecordingInformation = source.LisPendensRecordingInformation;
        }

        private static void MapNewspaper(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasNewspaper || !(documentGenerationModel is IHaveNewspaper model) || source.Newspaper?.SelectedValue is null)
            {
                return;
            }

            model.Newspaper = source.Newspaper.SelectedValue.Id;
        }

        private void MapNotaryCounty(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel, NotificationBase notification)
        {
            if (!source.HasNotaryCounty || !(documentGenerationModel is IHaveNotaryCounty model))
            {
                return;
            }

            model.NotaryCounty = source.NotaryCounty;
            VerifyNotaryCountyName(model.NotaryCounty, notification);
        }

        private static void MapOptionToGenerateWithoutDocuments(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasOptionToGenerateWithoutDocuments || !(documentGenerationModel is IHaveOptionToGenerateWithoutDocuments model))
            {
                return;
            }

            model.GenerateWithoutDocument = source.GenerateWithoutDocuments;
        }

        private static void MapOptionToIncludeCoverLetter(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasOptionToIncludeCoverLetter || !(documentGenerationModel is IHaveOptionToIncludeCoverLetter model))
            {
                return;
            }

            model.IncludeCoverLetter = source.IncludeCoverLetter;
        }

        private static void MapOptionToIncludeSignature(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasOptionToIncludeSignature || !(documentGenerationModel is IHaveOptionToIncludeSignature model))
            {
                return;
            }

            model.IncludeSignature = source.IncludeSignature;
        }

        private static void MapOptionToUseBlankLineForFileDate(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (source.HasOptionToUseBlankLineForFileDate && documentGenerationModel is IHaveOptionToUseBlankLineForFileDate model)
            {
                model.UseBlankForFileDate = source.UseBlankLineForFileDate;
            }
        }

        private static void MapPetitionAmendNumber(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasPetitionAmendNumber || !(documentGenerationModel is IHavePetitionAmendNumber model))
            {
                return;
            }

            if (source.DocumentGeneration.EntityType == DocumentSelectionType.CaseSet.Key)
            {
                model.PetitionAmendNumbers = source.OrderedCases.Select(x => x.PetitionAmendNumber).ToList();
            }
            else
            {
                model.PetitionAmendNumber = source.PetitionAmendNumber;
            }
        }

        private static void MapReturnDayMonthYear(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasReturnDate || !(documentGenerationModel is IHaveReturnDate model))
            {
                return;
            }

            model.ReturnYear = source.ReturnYear.TryGetYear();
            if (source.ReturnDay is null || source.ReturnMonth is null)
            {
                return;
            }

            var returnDay = GetDaysDropDownList.TryGetSelectedDayNumber(source.ReturnDay.SelectedValue);
            if (!(returnDay is null))
            {
                model.ReturnDay = GenerateLetter.GetDay(returnDay.Value);
            }

            model.ReturnMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.ReturnMonth)?.MonthName;
        }

        private static void MapSecondaryAttorney(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSecondaryAttorneyDropDown || !(documentGenerationModel is IHaveSecondaryAttorneyDropDown model) || source.SecondaryAttorney?.SelectedValue is null)
            {
                return;
            }

            model.SecondaryAttorney = source.SecondaryAttorney.SelectedValue.Id;
        }

        private static void MapSecondPublicationDate(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSecondPublicationDate || !(documentGenerationModel is IHaveSecondPublicationDate model))
            {
                return;
            }

            model.SecondPublicationDate = source.SecondPublicationDate.TryGetDate();
        }

        private static void MapSelectedAttorneys(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSelectedAttorneys || !(documentGenerationModel is IHaveSelectedAttorneys model))
            {
                return;
            }

            model.SelectedAttorneys = source.Attorneys.Where(x => x.Selected).Select(x => x.Key).ToList();
        }

        private static void MapSelectedDefendantsForCitation(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSelectedDefendantsForCitation || !(documentGenerationModel is IHaveSelectedDefendantsForCitation model))
            {
                return;
            }

            model.CitationsFor = source.CitationsFor.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void MapSelectedDefendantsForCitationByPosting(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSelectedDefendantsForCitationByPosting || !(documentGenerationModel is IHaveSelectedDefendantsForCitationByPosting model))
            {
                return;
            }

            model.CitationsByPostingFor = source.CitationsByPostingFor.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void MapSelectedDefendantsForCitationByPublication(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSelectedDefendantsForCitationByPublication || !(documentGenerationModel is IHaveSelectedDefendantsForCitationByPublication model))
            {
                return;
            }

            model.CitationsByPublicationFor = source.CitationsByPublicationFor.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void MapSelectedDefendantsForRule106MotionAndOrder(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSelectedDefendantsForRule106MotionAndOrder || !(documentGenerationModel is IHaveSelectedDefendantsForRule106MotionAndOrder model))
            {
                return;
            }

            model.Rule106Defendants = source.Rule106Defendants.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void MapSelectedDefendantsWithoutAttorney(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSelectedDefendantsWithoutAttorney || !(documentGenerationModel is IHaveSelectedDefendantsWithoutAttorney model))
            {
                return;
            }

            model.SelectedDefendantsWithoutAttorney = source.DefendantsWithoutAttorneys.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void MapSelectedTractsForLisPendens(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasSelectedTractsForLisPendens || !(documentGenerationModel is IHaveSelectedTractsForLisPendens model))
            {
                return;
            }

            model.LisPendensFor = source.TractsForLisPendens.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private void MapSignDayMonthYear(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel, NotificationBase notification)
        {
            if (!source.HasSignDayMonthYear || !(documentGenerationModel is IHaveSignDayMonthYear model))
            {
                return;
            }

            model.SignYear = source.SignYear.TryGetYear();
            if (source.SignDay?.SelectedValue is null || source.SignMonth?.SelectedValue is null)
            {
                return;
            }

            var signDay = GetDaysDropDownList.TryGetSelectedDayNumber(source.SignDay.SelectedValue);
            if (!(signDay is null))
            {
                model.SignDay = GenerateLetter.GetDay(signDay.Value);
            }

            model.SignMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.SignMonth)?.MonthName;

            var result = _mediator.Send(new ValidateDate.Request(model.SignYear, model.SignMonth, model.SignDay, "Sign Date")).Result;
            notification.Add(result);
        }

        private static void MapSigningAttorney(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel, NotificationBase notification)
        {
            if (!source.HasSigningAttorney || !(documentGenerationModel is IHaveSigningAttorney model) || source.SigningAttorney?.SelectedValue is null)
            {
                return;
            }

            model.SigningAttorney = source.SigningAttorney.SelectedValue.Id;
            ValidateSigningAttorney(model.SigningAttorney, notification);
        }

        private static void MapTaxCalculationMonthAndYear(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasTaxCalculationMonthAndYear || !(documentGenerationModel is IHaveTaxCalculationMonthAndYear model))
            {
                return;
            }

            if (!(source.TaxCalculationMonth?.SelectedValue?.Key is null))
            {
                model.TaxCalculationMonth = source.TaxCalculationMonth.SelectedValue.Key.TryGetMonth();
            }

            model.TaxCalculationYear = source.TaxCalculationYear.TryGetYear();
        }

        private static void MapTractsToDismissOrRelease(DocumentGenerationRequestModel source, IDocumentGenerationModel documentGenerationModel)
        {
            if (!source.HasTractsToDismissOrRelease || !(documentGenerationModel is IHaveInactiveTracts model))
            {
                return;
            }

            model.InActiveTracts = source.TractsToDismissOrRelease.Where(x => x.Selected).Select(x => x.Id).ToList();
        }

        private static void ValidateSigningAttorney(int signingAttorney, NotificationBase notification)
        {
            if (signingAttorney == 0)
            {
                notification.Add(Notification.ErrorFor("Please select a signing attorney"));
            }
        }

        private void VerifyNotaryCountyName(string countyName, NotificationBase notification)
        {
            if (string.IsNullOrEmpty(countyName))
            {
                return;
            }

            var county = _mediator.Send(new TryGetCountyByKey.Request(County.CreateKey(countyName))).Result;
            if (!(county is null))
            {
                return;
            }

            notification.Add(Notification.ErrorFor("Invalid Notary County name."));
        }

        protected override Notification Handle(Request request)
        {
            return Map(request.Source, request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(DocumentGenerationRequestModel source, IDocumentGenerationModel model)
            {
                Source = source;
                Model = model;
            }

            public IDocumentGenerationModel Model { get; }

            public DocumentGenerationRequestModel Source { get; }
        }
    }
}