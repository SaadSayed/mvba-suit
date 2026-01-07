using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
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
    public sealed class GenerateNoticeOfTrialDocument : RequestHandler<GenerateNoticeOfTrialDocument.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IDocumentGeneratorForDefendantsAndAttorneys _documentGenerator;
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateNoticeOfTrialDocument(
            IDocumentGeneratorForDefendantsAndAttorneys documentGenerator,
            ITemplateDataMapper templateDataMapper,
            IMediator mediator)
        {
            _documentGenerator = documentGenerator;
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private static LetterModel Convert(NoticeOfTrialDocumentGenerationComponentModel source)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var model = new LetterModel();
            model.LetterDate = source.LetterDate.TryGetDate(); // checked
            model.SetDate = source.SettingDate.TryGetDate(); // checked
            model.SetTime = source.SettingTime;
            model.TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.TaxCalculationMonth)?.MonthNumber;
            model.TaxCalculationYear = source.TaxCalculationYear.GetYear(); // checked
            model.TaxYearToBeExcluded = source.TaxYearToBeExcluded.TryGetYear(); // checked
            model.SigningAttorney = source.SigningAttorney?.SelectedValue?.Id??0;
            model.TrialCourtType = source.CourtType?.SelectedValue?.Key;
            model.TrialCourt = source.CourtNumber?.SelectedValue?.Id??0;
            model.SettingLocationType = source.SettingLocation?.SelectedValue?.Key;
            model.OtherLocation = source.OtherLocation;
            model.SelectedDefendants = source.Defendants.Where(x => x.Selected).Select(x => x.Id).ToList();
            model.SelectedAttorneys = source.Attorneys.Where(x => x.Selected).Select(x => x.Key).ToList();
            model.DocumentTypes = source.DocumentGeneration.DocumentTypes.Join("/");
            model.DocumentSelectorModel = new DocumentSelectorModel
            {
                DocumentTypes = source.DocumentGeneration.DocumentTypes,
                DocumentCategory = source.DocumentGeneration.DocumentCategory,
                DocumentSelectionType = source.DocumentGeneration.EntityType,
                Referrer = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType).ReferrerType.Key,
                Id = source.DocumentGeneration.EntityId
            };
            // ReSharper restore UseObjectOrCollectionInitializer
            return model;
        }

        private DocumentGenerationResultAngularModel Generate(NoticeOfTrialDocumentGenerationComponentModel source)
        {
            var documentSelectionType = DocumentSelectionType.GetFor(source.DocumentGeneration.EntityType);
            var id = documentSelectionType.GetIntId(_mediator, source.DocumentGeneration.EntityId);
            var templateData = _mediator.Send(new GetLetterTemplateData.Request(documentSelectionType.GetOrderedCases(_mediator, id, source.OrderedCases).FirstOrDefault())).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            var documentsModel = Convert(source);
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
            public Request(NoticeOfTrialDocumentGenerationComponentModel documentsModel)
            {
                DocumentsModel = documentsModel;
            }

            [TsNotNull, NotNull]
            public NoticeOfTrialDocumentGenerationComponentModel DocumentsModel { get; }
        }
    }
}