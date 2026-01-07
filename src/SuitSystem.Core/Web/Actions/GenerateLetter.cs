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
    public sealed class GenerateLetter : RequestHandler<GenerateLetter.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForDefendantsAndAttorneys _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateLetter(
            IDocumentGeneratorForDefendantsAndAttorneys documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private static Tuple<LetterModel,Alert> Convert(Request request)
        {
            var model = new LetterModel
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

            if (request.HasLetterDate) // only means box was displayed
            {
                if (!string.IsNullOrEmpty(request.LetterDate))
                {
                    var (date, _) = request.LetterDate.TryGetDateOrAlert("Letter Date"); // checked
                    model.LetterDate = date;
                }
            }

            if (request.HasDeadlineDate) // only means box was displayed
            {
                if (!string.IsNullOrEmpty(request.DeadlineDate))
                {
                    var (date, _) = request.DeadlineDate.TryGetDateOrAlert("Deadline Date"); // checked
                    model.DeadlineDate = date;
                }
            }

            if (request.HasSigningAttorney)
            {
                if (request.SigningAttorney?.SelectedValue is null)
                {
                    return new Tuple<LetterModel, Alert>(null, Alert.Failure("Signing Attorney is required"));
                }
                model.SigningAttorney = request.SigningAttorney.SelectedValue.Id;
            }

            if (request.HasTaxYearToBeExcluded)
            {
                model.TaxYearToBeExcluded = request.TaxYearToBeExcluded.TryGetYear(); // checked
            }

            if (request.HasTaxCalculationMonthAndYear)
            {
                model.TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.TaxCalculationMonth)?.MonthNumber;
                // ReSharper disable once AssignNullToNotNullAttribute
                model.TaxCalculationYear = request.TaxCalculationYear.GetYear(); // checked
            }

            if (request.HasSelectedDefendantsMaintainOrder) // only means box was displayed
            {
                if (!(request.Defendants is null))
                {
                    model.SelectedDefendants = request.Defendants.Where(x => x.Selected).Select(x => x.Id).ToList();
                }
            }

            if (request.HasSelectedAttorneys) // only means box was displayed
            {
                if (!(request.Attorneys is null))
                {
                    model.SelectedAttorneys = request.Attorneys.Where(x => x.Selected).Select(x => x.Key).ToList();
                }
            }

            return new Tuple<LetterModel, Alert>(model, null);
        }

        private static Notification ValidateDeadlineDate(bool hasDeadlineDate, DateTime? deadlineDate)
        {
            return hasDeadlineDate && !deadlineDate.HasValue
                ? Notification.ErrorFor("Deadline date is required")
                : Notification.Empty;
        }

        private static Notification ValidateLetterDate(bool hasLetterDate, DateTime? letterDate)
        {
            return hasLetterDate && !letterDate.HasValue
                ? Notification.ErrorFor("Letter date is required")
                : Notification.Empty;
        }

        public static int? GetDay(int value)
        {
            return value == 0 ? (int?)null : value;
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

            if (request.HasDeadlineDate)
            {
                notification.Add(ValidateDeadlineDate(request.HasDeadlineDate, documentsModel.DeadlineDate));
            }

            if (request.HasLetterDate)
            {
                notification.Add(ValidateLetterDate(request.HasLetterDate, documentsModel.LetterDate));
            }

            if (!notification.IsValid)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = notification.ToAlert()
                };
            }

            var orderedCases = new List<Case>();
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (!(request.OrderedCases is null))
            {
                foreach (var selected in request.OrderedCases)
                {
                    var @case = _mediator.GetSuitCase(selected.Id); // checked
                    orderedCases.Add(@case);
                }
            }

            var templateData = _mediator.Send(new GetLetterTemplateData.Request(orderedCases.FirstOrDefault())).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);
            var documentGenerationStepResults = _documentGenerator.GenerateDocuments(templateData, templateAggregateListContainer);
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

        public static string GetAnswerType(IEnumerable<Answer> answers)
        {
            var answer = answers.OrderByDescending(x => x.AnswerDate).FirstOrDefault();
            return answer?.AnswerType is null ? "" : answer.AnswerType.Symbol;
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
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<LetterDefendantModel> Defendants { get; set; }
            [TsNull, CanBeNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<LetterAttorneyModel> Attorneys { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string LetterDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxYearToBeExcluded { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
            [TsNull, CanBeNull]
            public DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId TaxCalculationMonth { get; set; }
            public bool HasSelectedDefendantsMaintainOrder { get; set; }
            public bool HasSelectedAttorneys { get; set; }
            public bool HasLetterDate { get; set; }
            public bool HasTaxCalculationMonthAndYear { get; set; }
            public bool HasTaxYearToBeExcluded { get; set; }
            public bool HasSigningAttorney { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Case)), ValidationReplaceZeroValueWithNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithId> OrderedCases { get; set; } = new List<SelectedValueWithId>();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string DeadlineDate { get; set; }
            public bool HasDeadlineDate { get; set; }
            [TsNotNull, NotNull]
            public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
        }
    }
}