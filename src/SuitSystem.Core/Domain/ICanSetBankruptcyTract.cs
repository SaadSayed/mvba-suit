using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetBankruptcyTract
	{
        [NotNull]
		BankruptcyTract BankruptcyTract { set; }
	}
}