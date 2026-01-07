using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	[UsedImplicitly]
	public class VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens : IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens
	{
		public const string Message = "Case has been dismissed. Only Release of Lis Pendens can be generated.";

		public DocumentGenerationStepResult Execute(TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			return new DocumentGenerationStepResult
			{
				Case = selectedData.Case,
				DocumentType = selectedData.DocumentType,
				Result = selectedData.Case.Inactive && selectedData.DocumentType != DocumentType.ReleaseOfLisPendens
					? Notification.ErrorFor(Message)
					: Notification.Empty
			};
		}
	}
}