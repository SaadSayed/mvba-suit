using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetJurisdiction
	{
        [NotNull]
		Jurisdiction Jurisdiction { set; }
	}
}