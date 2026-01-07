namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	public interface IVerifyThatDefendantsWereSelected : ISingleCaseTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}

	public interface IVerifyThatDefendantsAndAttorneysWereSelected : IMultipleDefendantsTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}

	public interface IVerifyThatWaiverOfServiceDefendantsWereSelected : IMultipleDefendantsTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}
}