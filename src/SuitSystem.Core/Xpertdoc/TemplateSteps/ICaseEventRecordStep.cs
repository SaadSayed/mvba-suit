namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	public interface ICaseEventRecordStep : ISingleCaseTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface IOrderOfSaleSaleEventRecordStep : ISingleCaseTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ISettingEventRecordStep : ISingleCaseTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ICaseEventRecordForLetterStep : IMultipleDefendantsTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ISettingEventRecordForLetterStep : IMultipleDefendantsTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ISheriffDeedCaseEventRecordStep : ISaleTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface INoticeOfSaleCoverLetterCaseEventRecordStep : ISaleTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ICaseEventRecordStepForSale : ISaleTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ISaleDocumentGenerationStep : ISaleTemplateGenerationStep, ITemplateGenerationStep
	{
	}

	public interface ISaleExportGenerationStep : ISaleTemplateGenerationStep, ITemplateGenerationStep
	{
	}

	public interface ISaleEventRecordStep : ISaleTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface IBankruptcyClaimsCaseEventRecordStep : ISingleCaseTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface IBankruptcyRecordClaimantCaseEventRecordStep : ISingleCaseTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface IBankruptcyRecordClaimantsCaseEventRecordStep : ISingleCaseTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface IBankruptcyRecordDropBalanceWithCheckLetterCaseEventRecordStep : ISingleCaseTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ISheriffReturnSaleEventRecordStep : ISaleTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface INoticeOfSaleCoverLetterSaleEventRecordStep : ISaleTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}

	public interface ISheriffDeedSaleEventRecordStep : ISaleTemplateGenerationStep, IPostTemplateGenerationStep
	{
	}
}