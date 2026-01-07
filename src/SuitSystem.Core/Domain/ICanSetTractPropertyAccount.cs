using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetTractPropertyAccount
	{
        [NotNull]
		TractPropertyAccount TractPropertyAccount { set; }
	}
}