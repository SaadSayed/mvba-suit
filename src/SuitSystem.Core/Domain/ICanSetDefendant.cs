using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetDefendant
	{
        [NotNull]
		Defendant Defendant { set; }
	}
}