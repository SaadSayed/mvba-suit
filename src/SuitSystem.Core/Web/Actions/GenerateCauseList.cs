using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.Common;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateCauseList : RequestHandler<GenerateCauseList.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForCases _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateCauseList(
            IDocumentGeneratorForCases documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private static CauseListDocumentsModel Convert(Request request)
        {
            var model = new CauseListDocumentsModel
            {
                IncludeAccountNumbers = request.IncludeAccountNumbers,
                CaseDetailsListForEachCase = request.OrderedCases.Select(x => x.CaseDetails).ToList(),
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
            return model;
        }

        private DocumentGenerationResultAngularModel Generate(Request request)
        {
            var documentsModel = Convert(request);
            var templateData = _mediator.Send(new GetTemplateData.Request(null)).Result;
            _templateDataMapper.Map(documentsModel, templateData, new TemplateAggregateListContainer());
            var cases = new List<Case>();
            foreach (var item in request.OrderedCases)
            {
                var (@case, caseAlert) = _mediator.TryGetCaseOrAlert(item.Id.ToString()); // not checked
                if (@case is null)
                {
                    return new DocumentGenerationResultAngularModel
                    {
                        Alert = caseAlert
                    };
                }
                cases.Add(@case);
            }
            var alert = _documentGenerator.GenerateDocument(cases, templateData);

            var model = new DocumentGenerationResultAngularModel
            {
                DocumentTypeResults = new List<DocumentTypeGenerationResultAngularModel>
                {
                    new DocumentTypeGenerationResultAngularModel
                    {
                        DocumentType = GetDocumentTypesDropDownList.GetItem(DocumentType.CauseList),
                        Alert = alert
                    }
                }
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
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationResultAngularModel>
        {
            [TsNotNull, NotNull]
            public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<CaseSetListModel> OrderedCases { get; set; } = new List<CaseSetListModel>();
            public bool IncludeAccountNumbers { get; set; } = true;
        }
    }
}