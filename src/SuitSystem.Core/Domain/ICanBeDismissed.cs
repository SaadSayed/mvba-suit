namespace SuitSystem.Core.Domain
{
	public interface ICanBeDismissed
	{
		bool Inactive { get; set; }
	}

    public interface ICanBeWithdrawn
	{
		bool Withdrawn { get; set; }
	}
}