using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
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
    public sealed class GenerateTaxWarrantDocument : RequestHandler<GenerateTaxWarrantDocument.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForCases _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateTaxWarrantDocument(
            IDocumentGeneratorForCases documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private static TaxWarrantDocumentsModel Convert(Request request)
        {
            var model = new TaxWarrantDocumentsModel
            {
                DocumentTypes = request.DocumentGeneration.DocumentTypes.Join("/"),
                DocumentSelectorModel = new DocumentSelectorModel
                {
                    DocumentTypes = request.DocumentGeneration.DocumentTypes,
                    DocumentCategory = request.DocumentGeneration.DocumentCategory,
                    DocumentSelectionType = request.DocumentGeneration.EntityType,
                    Referrer = DocumentSelectionType.GetFor(request.DocumentGeneration.EntityType).ReferrerType.Key,
                    Id = request.DocumentGeneration.EntityId
                }
            };

            if (request.HasSigningAttorney)
            {
                model.SigningAttorney = request.SigningAttorney?.SelectedValue?.Id??0;
            }

            if (request.HasTaxCalculationMonthAndYear)
            {
                model.TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.TaxCalculationMonth)?.MonthNumber;
                // ReSharper disable once AssignNullToNotNullAttribute
                model.TaxCalculationYear = request.TaxCalculationYear.GetYear();
            }

            if (request.HasSignDayMonthYear)
            {
                var signDay = GetDaysDropDownList.TryGetSelectedDayNumber(request.SignDay?.SelectedValue);
                if (!(signDay is null))
                {
                    model.SignDay = GenerateLetter.GetDay(signDay.Value);
                }

                model.SignMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.SignMonth)?.MonthName;
                // ReSharper disable once AssignNullToNotNullAttribute
                model.SignYear = request.SignYear.GetYear();
            }

            if (request.HasIssueDate)
            {
                var issueDay = GetDaysDropDownList.TryGetSelectedDayNumber(request.IssueDay?.SelectedValue);
                if (!(issueDay is null))
                {
                    model.IssueDay = GenerateLetter.GetDay(issueDay.Value);
                }

                model.IssueMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.IssueMonth)?.MonthName;
                // ReSharper disable once AssignNullToNotNullAttribute
                model.IssueYear = request.IssueYear.GetYear();
            }

            if (request.HasSaleDate)
            {
                var saleDay = GetDaysDropDownList.TryGetSelectedDayNumber(request.SaleDay?.SelectedValue);
                if (!(saleDay is null))
                {
                    model.SaleDay = GenerateLetter.GetDay(saleDay.Value);
                }

                model.SaleMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.SaleMonth)?.MonthName;
                // ReSharper disable once AssignNullToNotNullAttribute
                model.SaleYear = request.SaleYear.GetYear();
            }

            if (request.HasSeizureDate)
            {
                var seizureDay = GetDaysDropDownList.TryGetSelectedDayNumber(request.SeizureDay?.SelectedValue);
                if (!(seizureDay is null))
                {
                    model.SeizureDay = GenerateLetter.GetDay(seizureDay.Value);
                }

                model.SeizureMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.SeizureMonth)?.MonthName;
                // ReSharper disable once AssignNullToNotNullAttribute
                model.SeizureYear = request.SeizureYear.GetYear();
            }

            if (request.HasOptionToGenerateWithoutDocuments)
            {
                model.GenerateWithoutDocument = request.GenerateWithoutDocuments;
            }

            if (request.HasOptionToIncludeSignature)
            {
                model.IncludeSignature = request.IncludeSignature;
            }

            if (request.HasSaleOfficerAndDeputy &&  // only means it was displayed
                !(request.SaleOfficer?.SelectedValue is null)) 
            {
                // ReSharper disable PossibleNullReferenceException
                model.SaleOfficerId = request.SaleOfficer.SelectedValue.Id;
                // ReSharper restore PossibleNullReferenceException
                model.DeputySaleOfficer = request.DeputyName;
            }

            if (request.HasOptionToGenerateTaxSchedule)
            {
                model.CreateTaxSchedule = request.GenerateTaxSchedule;
            }

            if (request.HasIssueTime)
            {
                model.IssueTime = request.IssueTime;
            }

            if (request.HasSaleTime)
            {
                model.SaleTime = request.SaleTime;
            }

            if (request.HasSubjectPremises)
            {
                model.SubjectPremises = request.SubjectPremises;
            }

            if (request.HasSelectedDefendantsForNotice)
            {
                model.NoticesFor = request.DefendantsForNotice.Where(x => x.Selected).Select(x => x.Id).ToList();
            }

            if (request.HasSelectedTracts)
            {
                model.SelectedTracts = request.Tracts.Where(x => x.Selected).Select(x => x.Id).ToList();
            }

            return model;
        }

        private DocumentGenerationResultAngularModel Generate(Request request)
        {
            var documentSelectionType = DocumentSelectionType.GetFor(request.DocumentGeneration.EntityType);
            var id = documentSelectionType.GetIntId(_mediator, request.DocumentGeneration.EntityId);
            var orderedCases = documentSelectionType.GetOrderedCases(_mediator, id, request.OrderedCases.Select(x => x.Id).ToList()).ToList();
            var @case = orderedCases.FirstOrDefault();
            var documentsModel = Convert(request);

            var notification = Notification.Empty;
            if (request.HasSigningAttorney)
            {
                notification = ValidateSigningAttorney(documentsModel.SigningAttorney);
            }

            if (!notification.IsValid)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = notification.ToAlert()
                };
            }

            var templateData = _mediator.Send(new GetTemplateData.Request(null, @case)).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);

            var documentGenerationStepResults = _documentGenerator.GenerateDocuments(orderedCases, templateData, templateAggregateListContainer);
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

        private static Notification ValidateSigningAttorney(int signingAttorney)
        {
            return signingAttorney == 0
                ? Notification.ErrorFor("Please select a signing attorney")
                : Notification.Empty;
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
            public bool HasTaxCalculationMonthAndYear { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
            [TsNull, CanBeNull]
            public DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            public bool HasSigningAttorney { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SignDay { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SignMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string SignYear { get; set; }
            public bool HasSignDayMonthYear { get; set; }

            [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SeizureDay { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SeizureMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceZeroValueWithNull]
            public string SeizureYear { get; set; }
            public bool HasSeizureDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId IssueDay { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId IssueMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string IssueYear { get; set; }
            public bool HasIssueDate { get; set; }

            public bool HasSaleDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SaleDay { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId SaleMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string SaleYear { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Time)]
            public string SaleTime { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Time)]
            public string IssueTime { get; set; }
            [TsNull, CanBeNull]
            public string SubjectPremises { get; set; }
            [TsNull, CanBeNull]
            public string DeputyName { get; set; }
            [TsNull, CanBeNull]
            public DropDownListRequestModelHavingSelectedValueWithId SaleOfficer { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();

            public bool IncludeSignature { get; set; }
            public bool GenerateTaxSchedule { get; set; }
            public bool HasOptionToGenerateTaxSchedule { get; set; }
            public bool HasOptionToIncludeSignature { get; set; }
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithIdAndSelected> DefendantsForNotice { get; set; } = new List<SelectedValueWithIdAndSelected>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithIdAndSelected> Tracts { get; set; } = new List<SelectedValueWithIdAndSelected>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<OrderedCaseModel> OrderedCases { get; set; } = new List<OrderedCaseModel>();
            public bool HasSelectedDefendantsForNotice { get; set; }
            public bool HasSelectedTracts { get; set; }
            public bool HasOptionToGenerateWithoutDocuments { get; set; }
            public bool HasSubjectPremises { get; set; }
            public bool HasIssueTime { get; set; }
            public bool HasSaleOfficerAndDeputy { get; set; }
            public bool HasSaleTime { get; set; }
            public bool GenerateWithoutDocuments { get; set; }
            [TsNotNull, NotNull]
            public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
        }
    }
}