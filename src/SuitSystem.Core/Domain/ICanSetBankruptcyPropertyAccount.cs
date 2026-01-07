using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetBankruptcyPropertyAccount
	{
        [NotNull]
		BankruptcyPropertyAccount BankruptcyPropertyAccount { set; }
	}
}