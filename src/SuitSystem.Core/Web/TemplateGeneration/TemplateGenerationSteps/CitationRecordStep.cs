using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CitationRecordStep : ICitationRecordStep
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [DebuggerStepThrough]
        public CitationRecordStep(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = new Notification();
            var issueDate = _mediator.Send(new GetDateIfComplete.Request(templateData.IssueDay, templateData.IssueMonth, templateData.IssueYear)).Result;
            var returnDate = _mediator.Send(new GetDateIfComplete.Request(templateData.ReturnDay, templateData.ReturnMonth, templateData.ReturnYear)).Result;
            var citationDate = _mediator.CurrentDateTime();
            var defendantNumber = 0;
            foreach (var defendant in selectedData.Defendants)
            {
                var citation = _mediator.Send(new CreateSuitCaseDefendantCitation.Request(citationDate, defendant, issueDate, returnDate, templateData.FirstPublicationDate, templateData.SecondPublicationDate, templateData.Newspaper, defendant.ServiceParty, defendant.ServicePartyType, defendant.ServiceType, defendant.SecretaryOfStateType, defendant.ServiceAddress?.FormatUsingCommaSeparator() ?? "")).Result;
                if (citation is null)
                {
                    continue; // duplicate -- shouldn't happen
                }
                var result = _mediator.SaveToSqlServer(citation);
                if (!result.IsSuccess())
                {
                    var request = new AddDefendantCitationAsync.Request(citationDate, issueDate, returnDate, templateData.FirstPublicationDate, templateData.SecondPublicationDate, templateData.Newspaper?.Id ?? 0, defendant.Id, selectedData.Case.GetCaseNumber(), selectedData.DocumentType.Description, defendant.ServiceParty, defendant.ServicePartyType, defendant.ServiceType, defendant.SecretaryOfStateType, defendant.ServiceAddress?.FormatUsingCommaSeparator() ?? "");
                    // save async request and try again later
                    _ravenDbMessageRepository.Save(request,
                        _mediator.CurrentUser().LoginName,
                        runAfter:_mediator.CurrentDateTime().AddSeconds(30 + 5*defendantNumber)); // give some time between calls
                }

                defendantNumber++;
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}