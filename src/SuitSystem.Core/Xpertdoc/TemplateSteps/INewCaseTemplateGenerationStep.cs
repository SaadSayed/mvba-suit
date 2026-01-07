namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	public interface INewCaseTemplateGenerationStep : ISingleCaseTemplateGenerationStep, ITemplateGenerationStep
	{
	}

	public interface IBankruptcyTemplateGenerationStep : ISingleCaseTemplateGenerationStep, ITemplateGenerationStep
	{
	}

	public interface IChangePotentialClaimantsToClaimants : ISingleCaseTemplateGenerationStep, IPostVerificationTemplateGenerationStep
	{
	}
}