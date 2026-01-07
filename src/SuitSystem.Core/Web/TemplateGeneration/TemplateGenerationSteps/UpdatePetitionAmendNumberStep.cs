using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class UpdatePetitionAmendNumberStep : IUpdatePetitionAmendNumberStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdatePetitionAmendNumberStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = Notification.InfoFor("Not an amended petition/intervention");

            var @case = selectedData.Case;
            if (selectedData.GenerateAll)
            {
                if (@case.FileDate.HasValue)
                {
                    @case.PetitionAmendNumber += 1;
                    notification = _mediator.SaveToSqlServer(@case).ToNotification();
                }
            }
            else if (@case.PetitionAmendNumber != templateData.PetitionAmendNumber)
            {
                @case.PetitionAmendNumber = templateData.PetitionAmendNumber;
                notification = _mediator.SaveToSqlServer(@case).ToNotification();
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