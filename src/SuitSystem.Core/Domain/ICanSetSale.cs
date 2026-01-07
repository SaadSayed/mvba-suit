using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetSale
	{
        [NotNull]
		Sale Sale { set; }
	}
}