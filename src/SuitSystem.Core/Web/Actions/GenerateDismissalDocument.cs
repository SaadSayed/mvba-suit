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

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateDismissalDocument : RequestHandler<GenerateDismissalDocument.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForCases _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateDismissalDocument(
            IDocumentGeneratorForCases documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private Tuple<DismissalAndReleaseDocumentsModel, Notification> Convert(DocumentGenerationRequestModel source)
        {
            var documentSelectionType = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType);
            var model = new DismissalAndReleaseDocumentsModel
            {
                CaseDetails = documentSelectionType == DocumentSelectionType.Case ? source.DocumentGeneration.Details : "",
                DocumentTypes = source.DocumentGeneration.DocumentTypes.Join("/"),
                DocumentSelectorModel = new DocumentSelectorModel
                {
                    DocumentTypes = source.DocumentGeneration.DocumentTypes,
                    DocumentCategory = source.DocumentGeneration.DocumentCategory,
                    DocumentSelectionType = documentSelectionType.Key,
                    Referrer = documentSelectionType.ReferrerType.Key,
                    Id = source.DocumentGeneration.EntityId
                }
            };

            var notification = _mediator.Send(new MapDocumentGenerationModel.Request(source, model)).Result;
            return new Tuple<DismissalAndReleaseDocumentsModel, Notification>(model, notification);
        }

        private DocumentGenerationResultAngularModel Generate(DocumentGenerationRequestModel source)
        {
            var notification = Convert(source);
            if (!notification.Item2.IsValid)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = notification.Item2.ToAlert()
                };
            }

            var documentModel = notification.Item1;
            var cases = new List<Case>();
            foreach (var m in source.OrderedCases)
            {
                var (@case, caseAlert) = _mediator.TryGetCaseOrAlert(m.Id.ToString()); // not checked
                if (@case is null)
                {
                    return new DocumentGenerationResultAngularModel
                    {
                        Alert = caseAlert
                    };
                }
                cases.Add(@case);
            }
            var templateData = _mediator.Send(new GetTemplateData.Request(null, cases.FirstOrDefault())).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentModel, templateData, templateAggregateListContainer);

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
            model.CannotGenerateMoreDocuments = model.DocumentTypeResults.Any(x => x.Alert.IsSuccess()) &&
                                                templateData.DocumentTypes.Any(x => x != DocumentType.PartialDismissal
                                                                                    || x != DocumentType.PartialNonSuit
                                                                                    || x != DocumentType.PartialReleaseOfJudgment);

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

            if (!request.DocumentsRequestModel.IsValidRequestComponent(out var componentAlert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = componentAlert
                };
            }

            if (!request.DocumentsRequestModel.DocumentGeneration.IsValidRequestComponent(out var subComponentAlert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = subComponentAlert
                };
            }
            return Generate(request.DocumentsRequestModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationResultAngularModel>
        {
            public Request(DocumentGenerationRequestModel documentsRequestModel)
            {
                DocumentsRequestModel = documentsRequestModel;
            }

            [TsNotNull, NotNull]
            public DocumentGenerationRequestModel DocumentsRequestModel { get; }
        }
    }
}