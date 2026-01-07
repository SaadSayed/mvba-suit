using System.Collections.Generic;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	public interface ITemplateStatisticRecordingStep : IAsyncPostTemplateGenerationStep
	{
	}

	public interface ISingleCaseTemplateGenerationStep
	{
		DocumentGenerationStepResult Execute(TemplateData.TemplateData templateData, SelectedData selectedData);
	}

	public interface ISaleTemplateGenerationStep
	{
		Notification Execute(TemplateData.TemplateData templateData, SelectedData selectedData);
	}

	public interface IMultipleDefendantsTemplateGenerationStep
	{
		IEnumerable<DocumentGenerationStepResult> Execute(TemplateData.TemplateData templateData, SelectedData selectedData);
	}

	public interface IMultipleCasesTemplateGenerationStep
	{
		Notification Execute(DocumentType documentType, TemplateData.TemplateData templateData, IEnumerable<Case> @case);
	}

	public interface IMultipleJudgmentCasesTemplateGenerationStep
	{
		Notification Execute(DocumentType documentType, TemplateData.TemplateData templateData, Setting setting, IEnumerable<Case> cases);
	}
}