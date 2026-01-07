using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetTract
	{
        [NotNull]
		Tract Tract { set; }
	}

	public interface ICanSetCommonDefendant
	{
        [NotNull]
		CommonDefendant CommonDefendant { set; }
	}

	public interface ICanSetEFileTexasFilingCode
	{
        [NotNull]
		EFileTexasFilingCodeConfiguration EFileTexasFilingCodeConfiguration { set; }
	}

	public interface ICanSetEFileTexasDocumentFiling
	{
        [NotNull]
		EFileTexasDocumentFiling EFileTexasDocumentFiling { set; }
	}

	public interface ICanSetEFileTexasCaseFilingEnvelope
	{
        [NotNull]
		EFileTexasCaseFilingEnvelope EFileTexasCaseFilingEnvelope { set; }
	}

	public interface ICanSetCommonCoPlaintiff
	{
        [NotNull]
		CommonCoPlaintiff CommonCoPlaintiff { set; }
	}

	public interface ICanSetTractCoPlaintiff
	{
        [NotNull]
		TractCoPlaintiff TractCoPlaintiff { set; }
	}
}