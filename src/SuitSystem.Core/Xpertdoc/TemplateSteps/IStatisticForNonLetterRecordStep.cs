namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	public interface IStatisticForNonLetterRecordStep : ISingleCaseTemplateGenerationStep, ITemplateStatisticRecordingStep
	{
	}

	public interface ICoPlaintiffStatisticForNonLetterRecordStep : ISingleCaseTemplateGenerationStep, ITemplateStatisticRecordingStep
	{
	}

	public interface IStatisticForLetterRecordStep : IMultipleDefendantsTemplateGenerationStep, ITemplateStatisticRecordingStep
	{
	}

	public interface ICoPlaintiffStatisticForLetterRecordStep : IMultipleDefendantsTemplateGenerationStep, ITemplateStatisticRecordingStep
	{
	}

	public interface IStatisticForBankruptcyRecordStep : ISingleCaseTemplateGenerationStep, ITemplateStatisticRecordingStep
	{
	}
}