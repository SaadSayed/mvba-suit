using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.Common;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator;
using SuitSystem.Core.Xpertdoc.TemplateData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateMiscellaneousDocument : RequestHandler<GenerateMiscellaneousDocument.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForCases _documentGeneratorForCases;

        private readonly IDocumentGeneratorForDefendantsAndAttorneys _documentGeneratorForDefendantsAndAttorneys;
        private readonly IMediator _mediator;

        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMiscellaneousDocument(
            IDocumentGeneratorForDefendantsAndAttorneys documentGeneratorForDefendantsAndAttorneys,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator,
            IDocumentGeneratorForCases documentGeneratorForCases)
        {
            _documentGeneratorForDefendantsAndAttorneys = documentGeneratorForDefendantsAndAttorneys;
            _mediator = mediator;
            _documentGeneratorForCases = documentGeneratorForCases;
            _templateDataMapper = templateDataMapper;
        }

        private Tuple<MiscellaneousDocumentsModel, Notification> Convert(DocumentGenerationRequestModel source)
        {
            var model = new MiscellaneousDocumentsModel
            {
                DocumentTypes = source.DocumentGeneration.DocumentTypes.Join("/"),
                SelectedDefendantsForEachCase = source.Defendants.Where(x => x.Selected).Select(x => x.Id).ToList(),
                DocumentSelectorModel = new DocumentSelectorModel
                {
                    DocumentTypes = source.DocumentGeneration.DocumentTypes,
                    DocumentCategory = source.DocumentGeneration.DocumentCategory,
                    DocumentSelectionType = source.DocumentGeneration.EntityType,
                    Referrer = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType).ReferrerType.Key,
                    Id = source.DocumentGeneration.EntityId
                }
            };

            if (source.HasSelectedDefendantsWithoutAttorney)
            {
                model.SelectedDefendantsWithoutAttorney = source.DefendantsWithoutAttorneys.Where(x => x.Selected).Select(x => x.Id).ToList();
            }

            var notification = _mediator.Send(new MapDocumentGenerationModel.Request(source, model)).Result;
            return new Tuple<MiscellaneousDocumentsModel, Notification>(model, notification);
        }

        private DocumentGenerationResultAngularModel Generate(DocumentGenerationRequestModel source)
        {
            var documentSelectionType = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType);
            var id = documentSelectionType.GetIntId(_mediator, source.DocumentGeneration.EntityId);
            var orderedCases = documentSelectionType.GetOrderedCases(_mediator, id, source.OrderedCases.Select(x => x.Id).ToList()).ToList();
            var @case = orderedCases.FirstOrDefault();
            var notification = Convert(source);
            if (!notification.Item2.IsValid)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = notification.Item2.ToAlert()
                };
            }

            var documentsModel = notification.Item1;

            var templateData = _mediator.Send(new GetTemplateData.Request(null, @case)).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);

            var docTypes = templateData.DocumentTypes;
            templateData.DocumentGenerationStepResults = new List<DocumentGenerationStepResult>();

            if (templateData.DocumentTypes.Contains(DocumentType.WritOfExecution))
            {
                templateData.DocumentTypes = new List<DocumentType>
                {
                    DocumentType.WritOfExecution
                };

                templateData.DocumentGenerationStepResults.AddRange(_documentGeneratorForCases.GenerateDocuments(orderedCases, templateData, templateAggregateListContainer));
                templateData.DocumentTypes = docTypes.Where(x => x != DocumentType.WritOfExecution).ToList();
            }

            if (templateData.DocumentTypes.Any())
            {
                templateData.DocumentGenerationStepResults.AddRange(_documentGeneratorForDefendantsAndAttorneys.GenerateDocuments(templateData, templateAggregateListContainer));
            }

            templateData.DocumentTypes = docTypes;

            var model = new DocumentGenerationResultAngularModel
            {
                DocumentTypeResults = templateData.DocumentGenerationStepResults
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
            public Request(DocumentGenerationRequestModel documentsModel)
            {
                DocumentsModel = documentsModel;
            }

            [TsNotNull, NotNull]
            public DocumentGenerationRequestModel DocumentsModel { get; }
        }
    }
}