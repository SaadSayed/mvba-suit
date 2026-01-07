namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	public interface IVerifyThatCaseHasDefendants : ISingleCaseTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}

	public interface IVerifyThatSuitFiledDateIsValid : ISingleCaseTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}

	public interface IVerifyThatJudgmentDateIsValid : ISingleCaseTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}

	public interface IVerifyThatPublicationDatesAreValid : ISingleCaseTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}
}