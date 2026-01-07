using SuitSystem.Core.Common.Persistence;

namespace SuitSystem.Core.Domain
{
	public interface ICanBeInactive : IPersistent
	{
		bool Inactive { get; set; }
	}
}