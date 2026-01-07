namespace SuitSystem.Core.Domain
{
	public interface ICanSetCounty
	{
        // can be null on some, not null on others
		County County { set; }
	}
}