using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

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
    public sealed class GenerateCertifiedMail : RequestHandler<GenerateCertifiedMail.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForDefendantsAndAttorneys _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateCertifiedMail(
            IDocumentGeneratorForDefendantsAndAttorneys documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private static LetterModel Convert(Request request)
        {
            var model = new LetterModel
            {
                Reference = request.Reference,
                GenerateCertificateOfService = request.GenerateCertificateOfService,
                SelectedDefendants = request.Defendants.Where(x => x.Selected).Select(x => x.Id).ToList(),
                SelectedAttorneys = request.Attorneys.Where(x => x.Selected).Select(x => x.Key).ToList(),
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
            var documentSelectionType = DocumentSelectionType.GetFor(request.DocumentGeneration.EntityType);
            var id = documentSelectionType.GetIntId(_mediator, request.DocumentGeneration.EntityId);
            var orderedCases = documentSelectionType.GetOrderedCases(_mediator, id, null);
            var templateData = _mediator.Send(new GetLetterTemplateData.Request(orderedCases.FirstOrDefault())).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            var documentsModel = Convert(request);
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
            public bool GenerateCertificateOfService { get; [UsedImplicitly] set; }
            public string Reference { get; [UsedImplicitly] set; }
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<LetterDefendantModel> Defendants { get; [UsedImplicitly] set; } = new List<LetterDefendantModel>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<LetterAttorneyModel> Attorneys { get; [UsedImplicitly] set; } = new List<LetterAttorneyModel>();
            [TsNotNull, NotNull]
            public DocumentGenerationRequestComponentModel DocumentGeneration { get; [UsedImplicitly] set; } = new DocumentGenerationRequestComponentModel();
        }
    }
}