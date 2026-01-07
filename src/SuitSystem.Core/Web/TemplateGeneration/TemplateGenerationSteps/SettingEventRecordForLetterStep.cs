using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SettingEventRecordForLetterStep : ISettingEventRecordForLetterStep
    {
        private readonly IRavenDbMessageRepository _messageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public SettingEventRecordForLetterStep(
            IRavenDbMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = new Notification();
            var defendants = selectedData.Defendants.Union(selectedData.CaseAttorneys.SelectMany(x => x.Defendants)).ToList();
            var cases = defendants.Select(x => x.Case).Distinct();
            foreach (var @case in cases)
            {
                var setting = @case.SettingCases.FirstOrDefault(x => !x.Withdrawn)?.Setting;
                if (!(setting is null))
                {
                    var caseDefendants = defendants.Where(x => x.Case == @case).Select(x => x.Name).ToList();
                    var messageObject = new UpdateJudgmentEventRecordAsync.Request
                    {
                        CreatedById = templateData.CreatedBy.Id,
                        CreateDate = templateData.CreateDate,
                        CaseId = @case.Id,
                        DocumentType = selectedData.DocumentType.Key,
                        SettingId = setting.Id
                    };
                    if (caseDefendants.Count < 10)
                    {
                        messageObject.Details = caseDefendants.CombineAsEnglishSentence();
                    }
                    else
                    {
                        var remainingDefendantsCount = caseDefendants.Count - 10;
                        messageObject.Details = $"{caseDefendants.Take(10).ToList().CombineAsEnglishSentence()}, and {remainingDefendantsCount} more.";
                    }

                    _messageRepository.Save(messageObject, templateData.CreatedBy.LoginName);
                }
            }

            return new List<DocumentGenerationStepResult>
            {
                new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Defendants = defendants,
                    Result = notification
                }
            };
        }
    }
}