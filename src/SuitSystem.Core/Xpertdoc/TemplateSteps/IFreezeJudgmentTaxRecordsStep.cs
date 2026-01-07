using System;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Xpertdoc.TemplateSteps
{
	public interface IFreezeJudgmentTaxRecordsStep : ISingleCaseTemplateGenerationStep, IPostVerificationTemplateGenerationStep
	{
		void Freeze(DateTime? judgmentDate, CalculationDate calculationDate, Case @case);
	}

	public interface IFreezeBankruptcyClaimTaxRecordsStep : ISingleCaseTemplateGenerationStep, IPreVerificationTemplateGenerationStep
	{
	}

	public interface IVerifySelectedDataHasClaimant : ISingleCaseTemplateGenerationStep, IVerifyTemplateGenerationStep
	{
	}
}