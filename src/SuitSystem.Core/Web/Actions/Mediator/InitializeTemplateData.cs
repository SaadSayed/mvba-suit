using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class InitializeTemplateData : RequestHandler<InitializeTemplateData.Request, TemplateData>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public InitializeTemplateData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TemplateData Initialize([CanBeNull] DocumentSelectorModel documentSelectorModel, [CanBeNull] Case @case, [CanBeNull] BankruptcyCase bankruptcyCase)
        {
            var currentDate = _mediator.CurrentDateTime();

            var templateData = new TemplateData
            {
                SignDay = null,
                SignMonth = null,
                TaxCalculationMonth = _mediator.Send(new GetMonth.Request(currentDate.Month)).Result,
                TaxCalculationYear = currentDate.Year,
                GenerateWithoutDocument = false
            };

            if (!(documentSelectorModel is null))
            {
                templateData.SignYear = currentDate.Year;
                templateData.ReturnYear = currentDate.Year;
                templateData.IssueYear = currentDate.Year;
                templateData.SeizureYear = currentDate.Year;
                templateData.SaleYear = currentDate.Year;
                templateData.DocumentCategory = DocumentCategory.GetFor(documentSelectorModel.DocumentCategory);
                if (documentSelectorModel.Referrer == DocumentSelectionReferrerType.Setting.Key && !(@case is null))
                {
                    templateData.JudgmentDate = @case.GetActiveJudgment()?.SettingDate;
                }
            }

            if (!(@case is null))
            {
                templateData.PetitionAmendNumber = GetPetitionAmendNumber(@case);
                templateData.InterventionAmendNumber = GetInterventionAmendNumber(@case);
                templateData.FileDate = @case.FileDate;
                templateData.SecondaryAttorney = @case.SecondaryAttorney;
                templateData.SigningAttorney = @case.SigningAttorney;
                if (templateData.DocumentCategory == DocumentCategory.Judgments)
                {
                    templateData.NonMvbaClientAttorneys = _mediator.Send(new GetNonMvbaClientAttorneys.Request(@case)).Result.Select(x => x.BarNumber).ToList();
                    templateData.AdLitemAttorney = _mediator.Send(new GetAdLitemAttorney.Request(@case)).Result?.BarNumber;
                    templateData.CreateTaxStatement = TractPropertyAccountFilter.Active.GetFrom(@case.ActiveTracts.FirstOrDefault().ToNonNull()).FirstOrDefault()?.Jurisdiction.CreateTaxSchedule ?? false;
                }
            }

            if (!(bankruptcyCase is null))
            {
                templateData.SigningAttorney = bankruptcyCase.SigningAttorney;
            }

            return templateData;
        }

        private static int GetPetitionAmendNumber(Case @case)
        {
            return @case.PetitionAmendNumber;
        }

        private static int GetInterventionAmendNumber(Case @case)
        {
            return @case.InterventionAmendNumber;
        }

        protected override TemplateData Handle(Request request)
        {
            return Initialize(request.DocumentSelectorModel, request.Case, request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TemplateData>
        {
            public Request(DocumentSelectorModel documentSelectorModel, Case @case, BankruptcyCase bankruptcyCase)
            {
                DocumentSelectorModel = documentSelectorModel;
                Case = @case;
                BankruptcyCase = bankruptcyCase;
            }

            public DocumentSelectorModel DocumentSelectorModel { get; }
            public Case Case { get; }
            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}