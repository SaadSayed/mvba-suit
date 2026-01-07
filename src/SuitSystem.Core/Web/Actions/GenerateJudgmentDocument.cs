using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.Common;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateJudgmentDocument : RequestHandler<GenerateJudgmentDocument.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForCases _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateJudgmentDocument(
            IDocumentGeneratorForCases documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private Tuple<JudgmentDocumentsModel,Alert> Convert(Request request)
        {
            var model = new JudgmentDocumentsModel();
            if (!(request.JudgmentDate is null))
            {
                model.JudgmentDate = request.JudgmentDate.GetDate();
            }
            model.SigningAttorney = request.SigningAttorney?.SelectedValue?.Id;
            if (!(request.TaxCalculationMonth is null))
            {
                model.TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.TaxCalculationMonth)?.MonthNumber;
            }
            
            if (!(request.TaxCalculationYear is null))
            {
                model.TaxCalculationYear = request.TaxCalculationYear.GetYear();
            }

            if (!(request.SignDay is null))
            {
                var selectedId = GetDaysDropDownList.TryGetSelectedDayNumber(request.SignDay.SelectedValue);
                if (!(selectedId is null))
                {
                    model.SignDay = GenerateLetter.GetDay(selectedId.Value);
                }
            }

            if (!(request.SignMonth is null))
            {
                model.SignMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.SignMonth)?.MonthName;
            }

            if (request.SignYear == "0")
            {
                request.SignYear = "";
            }
            if (!string.IsNullOrEmpty(request.SignYear))
            {
                model.SignYear = request.SignYear.GetYear();
            }
            model.GenerateWithoutDocument = request.GenerateWithoutDocument;
            model.CreateTaxSchedule = request.GenerateTaxSchedule;
            model.IncludeSignature = request.IncludeSignature;
            model.ClerkOrAttorneySignatureSelection = request.ClerkOrAttorneySignatureSelection?.SelectedKey;
            model.NotaryCounty = request.NotaryCounty;
            model.DocumentTypes = request.DocumentGeneration.DocumentTypes.Join("/");
            model.AdLitemAttorneys = request.AdLitemAttorneys.Select(x => x.Key).ToList();
            model.NonMvbaClientAttorneys = request.NonMvbaClientAttorneys.Select(x => x.Key).ToList();
            model.CtaScheduleFor = request.CTAScheduleFor.Select(x => x.Id).ToList();
            model.MilitaryServiceAffidavitDefendants = request.MilitaryServiceAffidavitDefendants.Select(x => x.Id).ToList();
            model.DefendantAttorneys = request.DefendantAttorneys.Select(x => x.Key).ToList();
            model.InActiveTracts = request.TractsToDismissOrRelease.Where(x => x.Selected).Select(x => x.Id).ToList();
            model.InActiveDefendants = request.DefendantsToDismissOrRelease.Where(x => x.Selected).Select(x => x.Id).ToList();
            model.CaseDetails = request.DocumentGeneration.EntityType == DocumentSelectionType.Case.Key ? request.DocumentGeneration.Details : "";
            model.ReasonToRetainForCases = request.ReasonToRetainForCases;
            model.DocumentSelectorModel = new DocumentSelectorModel
            {
                DocumentTypes = request.DocumentGeneration.DocumentTypes,
                DocumentCategory = request.DocumentGeneration.DocumentCategory,
                DocumentSelectionType = request.DocumentGeneration.EntityType,
                Referrer = DocumentSelectionType.GetFor(request.DocumentGeneration.EntityType).ReferrerType.Key,
                Id = request.DocumentGeneration.EntityId
            };
            return new Tuple<JudgmentDocumentsModel, Alert>(model, null);
        }

        private static Notification ValidateTaxCalculationYear(int? taxCalculationYear)
        {
            return taxCalculationYear < Core.Constants.Years.MinDateYear || taxCalculationYear > Core.Constants.Years.MaxDateYear
                ? Notification.ErrorFor("Invalid Tax Calculation Year")
                : Notification.Empty;
        }

        private DocumentGenerationResultAngularModel Generate(Request request)
        {

            var (documentsModel, documentsModelAlert) = Convert(request);
            if (documentsModel is null)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = documentsModelAlert
                };
            }
            var notification = Notification.Empty;

            if (request.HasTaxCalculationMonthAndYear)
            {
                notification.Add(ValidateTaxCalculationYear(documentsModel.TaxCalculationYear));
            }

            if (!notification.IsValid)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = notification.ToAlert()
                };
            }

            var cases = new List<Case>();
            foreach (var judgmentCase2 in request.OrderedCases)
            {
                var @case = _mediator.GetSuitCase(judgmentCase2.Id); // checked
                cases.Add(@case);
            }

            var templateData = _mediator.Send(new GetTemplateData.Request(null, cases.FirstOrDefault())).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);

            var documentGenerationStepResults = _documentGenerator.GenerateDocuments(cases, templateData, templateAggregateListContainer);
            var model = new DocumentGenerationResultAngularModel
            {
                DocumentTypeResults = documentGenerationStepResults
                    .Select(x =>
                    {
                        var result = new DocumentTypeGenerationResultAngularModel
                        {
                            DocumentType = GetDocumentTypesDropDownList.GetItem(x.DocumentType),
                            Alert = x.Result.ToAlert("Success")
                        };
                        if (!(x.Case is null))
                        {
                            result.Entity = new KeyValue(x.Case.Id, x.Case.GetCaseNumber());
                        }

                        return result;
                    })
                    .ToList(),
                Alert = Alert.Success("")
            };
            return model;
        }

        protected override DocumentGenerationResultAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = alert
                };
            }

            if (!request.DocumentGeneration.IsValidRequestComponent(out var componentAlert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = componentAlert
                };
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationResultAngularModel>
        {
            [TsNull, CanBeNull]
            public DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; }
            public bool HasTaxCalculationMonthAndYear { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SignDay { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SignMonth { get; set; }
            [TsNull, CanBeNull]
            public RadioButtonListRequestModelHavingSelectedKey ClerkOrAttorneySignatureSelection { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceZeroValueWithNull]
            public string SignYear { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationYear { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string JudgmentDate { get; set; }
            public bool IncludeSignature { get; set; }
            public bool GenerateWithoutDocument { get; set; }
            public bool GenerateTaxSchedule { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithId> OrderedCases { get; set; } = new List<SelectedValueWithId>();
            [TsNull, CanBeNull]
            public string NotaryCounty { get; set; }
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithIdAndSelected> TractsToDismissOrRelease { get; set; } = new List<SelectedValueWithIdAndSelected>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithIdAndSelected> DefendantsToDismissOrRelease { get; set; } = new List<SelectedValueWithIdAndSelected>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithKey> NonMvbaClientAttorneys { get; set; } = new List<SelectedValueWithKey>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithKey> AdLitemAttorneys { get; set; } = new List<SelectedValueWithKey>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithKey> DefendantAttorneys { get; set; } = new List<SelectedValueWithKey>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithId> MilitaryServiceAffidavitDefendants { get; set; } = new List<SelectedValueWithId>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithId> CTAScheduleFor { get; set; } = new List<SelectedValueWithId>();
            [TsNotNull, NotNull]
            public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
            [TsNotNull, NotNull]
            public IList<ReasonToRetainForCase> ReasonToRetainForCases { get; set; } = new List<ReasonToRetainForCase>();
        }
    }
}