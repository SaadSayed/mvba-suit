using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetSubjurisdiction
	{
        [NotNull]
		Subjurisdiction Subjurisdiction { set; }
	}
}