using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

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
    public sealed class GenerateNewCaseDocument : RequestHandler<GenerateNewCaseDocument.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForCases _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateNewCaseDocument(
            IDocumentGeneratorForCases documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private Tuple<NewCaseDocumentModel, Notification> Convert(DocumentGenerationRequestModel source)
        {
            var documentSelectionType = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType);
            var model = new NewCaseDocumentModel
            {
                DocumentTypes = source.DocumentGeneration.DocumentTypes.Join("/"),
                DocumentSelectorModel = new DocumentSelectorModel
                {
                    DocumentTypes = source.DocumentGeneration.DocumentTypes,
                    DocumentCategory = source.DocumentGeneration.DocumentCategory,
                    DocumentSelectionType = source.DocumentGeneration.EntityType,
                    Referrer = documentSelectionType.ReferrerType.Key,
                    Id = source.DocumentGeneration.EntityId
                }
            };

            var notification = _mediator.Send(new MapDocumentGenerationModel.Request(source, model)).Result;
            return new Tuple<NewCaseDocumentModel, Notification>(model, notification);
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

            var documentModel = notification.Item1;
            documentModel.FileDate = @case?.FileDate;
            if (!string.IsNullOrEmpty(source.LetterDate))
            {
                documentModel.LetterDate = source.LetterDate.TryGetDate();
            }

            var templateData = _mediator.Send(new GetTemplateData.Request(null, @case)).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentModel, templateData, templateAggregateListContainer);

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