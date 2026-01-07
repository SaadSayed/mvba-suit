using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.Common;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;
using SuitSystem.Core.Xpertdoc.TemplateData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateSaleDocument : RequestHandler<GenerateSaleDocument.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForCases _documentGeneratorForCases;
        private readonly IDocumentGeneratorForSale _documentGeneratorForSale;
        private readonly IMediator _mediator;

        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSaleDocument(
            IMediator mediator,
            ITemplateDataMapper templateDataMapper,
            IDocumentGeneratorForCases documentGeneratorForCases,
            IDocumentGeneratorForSale documentGeneratorForSale)
        {
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
            _documentGeneratorForCases = documentGeneratorForCases;
            _documentGeneratorForSale = documentGeneratorForSale;
        }

        private DocumentGenerationResultAngularModel Generate(SaleDocumentGenerationComponentModel source)
        {
            var templateData = _mediator.Send(new GetTemplateData.Request(null)).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            var results = new List<DocumentGenerationStepResult>();
            var documentsModel = Convert(source);
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);

            var sale = templateData.Sale;
            var notification = Notification.Empty;
            if (!(sale is null))
            {
                var dateChanged = false;
                if (templateData.IssueDay.HasValue)
                {
                    sale.IssueDay = templateData.IssueDay;
                    dateChanged = true;
                }

                if (!string.IsNullOrEmpty(templateData.IssueMonth))
                {
                    sale.IssueMonth = _mediator.Send(new GetMonth.Request(templateData.IssueMonth)).Result.MonthNumber;
                    dateChanged = true;
                }

                if (templateData.IssueYear.HasValue)
                {
                    sale.IssueYear = templateData.IssueYear;
                    dateChanged = true;
                }

                if (dateChanged)
                {
                    notification.Add(_mediator.SaveToSqlServer(sale).ToNotification());
                }
            }

            if (!notification.IsValid)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = Alert.Failure(notification.Errors)
                };
            }

            if (source.DocumentGeneration.DocumentTypes.Any(x => x == DocumentType.OrderOfSale.Key))
            {
                documentsModel.DocumentTypes = DocumentType.OrderOfSale.Key;
                templateAggregateListContainer = new TemplateAggregateListContainer();
                _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);

                var orderOfSaleResults = _documentGeneratorForCases.GenerateDocuments(templateAggregateListContainer.SelectedTracts.Select(x => x.Case).Distinct().ToList(), templateData, templateAggregateListContainer);
                if (orderOfSaleResults.Any())
                {
                    results.AddRange(orderOfSaleResults);
                }
                else
                {
                    results.Add(new DocumentGenerationStepResult
                    {
                        DocumentType = DocumentType.OrderOfSale,
                        Result = Notification.ErrorFor("No tracts selected.")
                    });
                }
            }

            if (source.DocumentGeneration.DocumentTypes.Any(x => x != DocumentType.OrderOfSale.Key))
            {
                documentsModel.DocumentTypes = source.DocumentGeneration.DocumentTypes.Where(x => x != DocumentType.OrderOfSale.Key).Join("/");
                templateAggregateListContainer = new TemplateAggregateListContainer();
                _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);

                var saleDocumentsResults = _documentGeneratorForSale.GenerateDocuments(templateData, templateAggregateListContainer);
                results.AddRange(saleDocumentsResults);
            }

            var model = new DocumentGenerationResultAngularModel
            {
                DocumentTypeResults = results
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

        private SaleDocumentsModel Convert(SaleDocumentGenerationComponentModel source)
        {
            var referrerType = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType).ReferrerType;
            var model = new SaleDocumentsModel
            {
                IssueDay = GetDaysDropDownList.TryGetSelectedDayNumber(source.IssueDay?.SelectedValue),
                IssueMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.IssueMonth)?.MonthName,
                IssueYear = source.IssueYear.TryGetYear(),
                IncludeWithdrawnTracts = source.IncludeWithdrawnTracts,
                SignDay = GetDaysDropDownList.TryGetSelectedDayNumber(source.SignDay?.SelectedValue),
                SignMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.SignMonth)?.MonthName,
                SignYear = source.SignYear.TryGetYear(),
                LetterDate = source.LetterDate.TryGetDate(),
                Include34015Paragraph = source.Include34015,
                SelectedDefendants = source.Defendants.Where(x => x.Selected).Select(x => x.Id).ToList(),
                SelectedAttorneys = source.Attorneys.Where(x => x.Selected).Select(x => x.Key).ToList(),
                DocumentTypes = source.DocumentGeneration.DocumentTypes.Join("/"),
                DocumentSelectorModel = new DocumentSelectorModel
                {
                    DocumentTypes = source.DocumentGeneration.DocumentTypes,
                    DocumentCategory = source.DocumentGeneration.DocumentCategory,
                    DocumentSelectionType = source.DocumentGeneration.EntityType,
                    Referrer = referrerType.Key,
                    Id = source.DocumentGeneration.EntityId
                },
                SelectedCaseIds = source.OrderedCases,
                SelectedTracts = source.Tracts.Where(x => x.Selected).Select(x => x.Id).ToList()
            };

            if (referrerType == DocumentSelectionReferrerType.Sale && source.IncludeWithdrawnTracts)
            {
                model.SelectedWithdrawnTracts = DocumentSelectionType.Sale
                    .GetOrderOfSaleTracts(_mediator, int.Parse(source.DocumentGeneration.EntityId), true, DocumentSelectionReferrerType.Sale)
                    .Where(x => x.AccountType != PropertyAccountType.Personal)
                    .Where(x => source.OrderedCases.Contains(x.Case.Id))
                    .Select(x => x.Id).ToList();
            }

            var documentSelectionType = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType);
            if (documentSelectionType != DocumentSelectionType.Sale)
            {
                model.SelectedTracts = source.Tracts.Where(x => x.Selected).Select(x => x.Id).ToList();
                model.SelectedWithdrawnTracts = model.SelectedTracts;
            }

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

            if (!request.DocumentsModel.IsValidRequestComponent(out var componentAlert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = componentAlert
                };
            }

            if (!request.DocumentsModel.DocumentGeneration.IsValidRequestComponent(out var subComponentAlert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = subComponentAlert
                };
            }
            return Generate(request.DocumentsModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationResultAngularModel>
        {
            public Request(SaleDocumentGenerationComponentModel documentsModel)
            {
                DocumentsModel = documentsModel;
            }

            [TsNotNull, NotNull]
            public SaleDocumentGenerationComponentModel DocumentsModel { get; }
        }
    }
}