using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetBankruptcyCase
    {
        [NotNull]
        BankruptcyCase BankruptcyCase { set; }
	}
}