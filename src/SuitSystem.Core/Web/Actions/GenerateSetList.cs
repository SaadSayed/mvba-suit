using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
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
    public sealed class GenerateSetList : RequestHandler<GenerateSetList.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForJudgment _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSetList(
            IDocumentGeneratorForJudgment documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private static SetListDocumentsModel Convert(Request request)
        {
            var model = new SetListDocumentsModel
            {
                SetDate = request.SettingDate,
                SetTime = request.SettingTime,
                County = request.County,
                Court = request.Court,
                IncludeAccountNumbers = request.IncludeAccountNumbers,
                CaseDetailsListForEachCase = request.OrderedCases
                    .Select(GetJudgmentCaseDetailsListModel)
                    .ToList(),
                DocumentTypes = request.DocumentGeneration.DocumentTypes.Join("/"),
                DocumentCategory = request.DocumentGeneration.DocumentCategory,
                DocumentSelectorModel = new DocumentSelectorModel
                {
                    DocumentTypes = request.DocumentGeneration.DocumentTypes,
                    DocumentCategory = request.DocumentGeneration.DocumentCategory,
                    DocumentSelectionType = DocumentSelectionType.Sale.Key,
                    Referrer = DocumentSelectionReferrerType.Sale.Key,
                    Id = request.DocumentGeneration.EntityId
                }
            };
            return model;
        }

        private static JudgmentCaseDetailsListModel GetJudgmentCaseDetailsListModel(SettingCaseComponentModel x)
        {
            return new JudgmentCaseDetailsListModel
            {
                CaseDetails = x.CaseDetails,
                CitationByPostingOrPublication = x.CitationByPostingOrPublication,
                Answer = x.Answers,
                NonMvbaClients = x.NonMvbaClients,
                JudgmentStatus = x.JudgmentStatus
            };
        }

        private DocumentGenerationResultAngularModel Generate(Setting setting, Request request)
        {
            var orderedCases = new List<Case>();
            foreach (var settingCase2 in request.OrderedCases)
            {
                var @case = _mediator.GetSuitCase(settingCase2.Id); // checked
                orderedCases.Add(@case);
            }

            var templateData = _mediator.Send(new GetTemplateData.Request(null)).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            var documentsModel = Convert(request);
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);
            var documentGenerationStepResults = _documentGenerator.GenerateDocument(templateData, setting, orderedCases);
            var model = new DocumentGenerationResultAngularModel
            {
                DocumentTypeResults = new List<DocumentTypeGenerationResultAngularModel>
                {
                    new DocumentTypeGenerationResultAngularModel
                    {
                        DocumentType = GetDocumentTypesDropDownList.GetItem(DocumentType.SetList),
                        Alert = documentGenerationStepResults
                    }
                },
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

            foreach (var item in request.OrderedCases)
            {
                if (!item.IsValidRequestComponent(out var subComponentAlert))
                {
                    return new DocumentGenerationResultAngularModel
                    {
                        Alert = subComponentAlert
                    };
                }
            }

            var (setting, settingAlert) = _mediator.TryGetSettingOrAlert(request.DocumentGeneration.EntityId); // not checked
            if (setting is null)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = settingAlert
                };
            }

            return Generate(setting, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationResultAngularModel>
        {
            [TsNull, CanBeNull]
            public string County { get; set; } // county name
            [TsNull, CanBeNull]
            public string Court { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string SettingDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Time)]
            public string SettingTime { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SettingCaseComponentModel> OrderedCases { get; set; } = new List<SettingCaseComponentModel>();
            [TsNotNull, NotNull]
            public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
            public bool IncludeAccountNumbers { get; set; } = true;
        }
    }
}