using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetSetting
	{
        [NotNull]
		Setting Setting { set; }
	}
}