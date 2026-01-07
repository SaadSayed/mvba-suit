using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetLetterTemplateData : RequestHandler<GetLetterTemplateData.Request, TemplateData>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLetterTemplateData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TemplateData Get(Case @case, DocumentSelectorModel documentSelectorModel = null)
        {
            var templateData = _mediator.Send(new InitializeTemplateData.Request(documentSelectorModel, @case, null)).Result;
            templateData.LetterDate = _mediator.CurrentDateTime();

            if (!(documentSelectorModel is null))
            {
                if (documentSelectorModel.DocumentSelectionType == DocumentSelectionType.Setting.Key)
                {
                    var settingId = DocumentSelectionType.Setting.GetIntId(_mediator, documentSelectorModel.Id);
                    var settingWorkingSet = _mediator.TryGetSetting(settingId) ?? new Setting();
                    templateData.SetDate = settingWorkingSet.SettingDate;
                    templateData.SetTime = settingWorkingSet.SettingTime.GetDisplayTime();
                    templateData.SettingLocationType = settingWorkingSet.SettingLocationType;
                    templateData.TrialCourtType = settingWorkingSet.CourtType;
                    templateData.TrialCourt = settingWorkingSet.Court;
                    templateData.OtherLocation = settingWorkingSet.OtherLocation;
                }

                var documentCategory = DocumentCategory.GetFor(documentSelectorModel.DocumentCategory);
                var documentTypes = templateData.DocumentTypes = documentSelectorModel.DocumentTypes.Select(DocumentType.GetFor).ToList();
                if (documentCategory == DocumentCategory.CertifiedMail)
                {
                    documentTypes.ForEach(x =>
                        templateData.DocumentTypes.AddRange(DocumentCategory.CertifiedMail.Documents
                            .Where(documentType => documentType.DependsOn == x)));
                }
            }

            return templateData;
        }

        protected override TemplateData Handle(Request request)
        {
            return Get(request.Case, request.DocumentSelectorModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TemplateData>
        {
            public Request(Case @case, DocumentSelectorModel documentSelectorModel = null)
            {
                Case = @case;
                DocumentSelectorModel = documentSelectorModel;
            }

            public Case Case { get; }
            public DocumentSelectorModel DocumentSelectorModel { get; }
        }
    }
}