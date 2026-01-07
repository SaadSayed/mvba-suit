using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class EditSaleDocument : RequestHandler<EditSaleDocument.Request, SaleDocumentGenerationModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public EditSaleDocument(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private SaleDocumentGenerationModel Edit(DocumentSelectorComponentModel documentSelectorModel)
        {
            var documentTypes = documentSelectorModel.DocumentTypes.Select(DocumentType.GetFor).ToList();
            var currentDate = _mediator.CurrentDateTime();
            var documentSelectionType = DocumentSelectionType.GetFor(documentSelectorModel.EntityType);

            var documentGenerationModel = _mediator.Send(new GetDocumentGenerationModel.Request(documentSelectionType, documentTypes, documentSelectorModel.DocumentCategory, documentSelectorModel.EntityId)).Result;
            if (!documentGenerationModel.Alert.IsSuccess())
            {
                return new SaleDocumentGenerationModel
                {
                    Alert = documentGenerationModel.Alert
                };
            }
            var model = new SaleDocumentGenerationModel
            {
                DocumentGeneration = documentGenerationModel,
                HasIssueDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedIssueDate>(documentTypes),
                HasLetterDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedLetterDate>(documentTypes),
                HasSignDayMonthYear = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSignDayMonthYear>(documentTypes),
                HasOptionToIncludeWithdrawnTracts = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToIncludeWithdrawnTracts>(documentTypes),
                HasOptionToInclude34015ParagraphInBidSheetInformation = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToInclude34015ParagraphInBidSheetInformation>(documentTypes),
                HasSelectedTractsForOrderOfSale = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedTractsForOrderOfSale>(documentTypes),
                HasSelectedDefendantsMaintainOrder = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedDefendantsMaintainOrder>(documentTypes),
                HasSelectedAttorneys = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedAttorneys>(documentTypes),
                IssueDay = _mediator.Send(new GetDaysDropDownList.Request()).Result,
                IssueMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result,
                SignDay = _mediator.Send(new GetDaysDropDownList.Request()).Result,
                SignMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result,
                SignYear = currentDate.Year
            };

            var orderedCases = documentSelectionType.GetOrderedCases(_mediator, documentSelectorModel.EntityId, documentSelectorModel.SelectedItems.Select(x=>x.ToInt32()).ToList()).ToList();
            model.OrderedCases = orderedCases.Select(x => x.Id).ToList();
            if (documentSelectionType == DocumentSelectionType.Sale)
            {
                var sale = _mediator.GetSale(documentSelectorModel.EntityId);
                var saleDefendants = DocumentSelectionType.Sale.GetSaleDefendants(_mediator, sale.Id)
                    .Where(x => model.OrderedCases.Contains(x.Case.Id))
                    .ToList();
                model.Defendants = _mediator.Send(new GetLetterDefendantsForDocumentGeneration.Request(saleDefendants)).Result;
                var saleAttorneys = DocumentSelectionType.Sale.GetSaleAttorneys(_mediator, saleDefendants, sale.Id)
                    .Where(x => model.OrderedCases.Contains(x.Case.Id));
                model.Attorneys = _mediator.Send(new GetLetterAttorneys.Request(saleAttorneys)).Result;
                model.HideServiceAddressColumn = true;

                if (sale.IssueDay.HasValue)
                {
                    model.IssueDay.SelectedValue = GetDaysDropDownList.GetItem(sale.IssueDay);
                }

                if (sale.IssueMonth.HasValue)
                {
                    model.IssueMonth.SelectedValue = GetMonthsDropDownList.GetItem(sale.IssueMonth.Value);
                }

                if (sale.IssueYear.HasValue)
                {
                    model.IssueYear = sale.IssueYear;
                }

                model.Tracts = sale.ActiveTracts
                    .Where(x => x.Tract.AccountType != PropertyAccountType.Personal)
                    .Where(x => x.Status != TractSaleStatus.Withdrawn)
                    .Where(x => !x.Tract.IsReSale())
                    .Where(x => model.OrderedCases.Contains(x.Tract.Case.Id))
                    .Select(x => new KeyValue(x.Id, $"{x.Tract.AccountNumber}: {x.Tract.LegalDescription}", true)).ToList();
            }
            else
            {
                model.Tracts = orderedCases
                    .SelectMany(x => x.ActiveTracts)
                    .Where(x => x.AccountType != PropertyAccountType.Personal)
                    .Select(x => new KeyValue(x.Id, $"{x.AccountNumber}: {x.LegalDescription}", true)).ToList();
            }

            var validations = _validationService.For<SaleDocumentGenerationModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override SaleDocumentGenerationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SaleDocumentGenerationModel
                {
                    Alert = alert
                };
            }

            if (!request.Model.IsValidRequestComponent(out var componentAlert))
            {
                return new SaleDocumentGenerationModel
                {
                    Alert = componentAlert
                };
            }
            return Edit(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleDocumentGenerationModel>
        {
            public Request(DocumentSelectorComponentModel model)
            {
                Model = model;
            }

            [TsNotNull, NotNull]
            public DocumentSelectorComponentModel Model { get; }
        }
    }
}