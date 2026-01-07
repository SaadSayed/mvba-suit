using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class DefendantCategory : NamedConstant<DefendantCategory>
	{
		public static readonly DefendantCategory Corporation = new DefendantCategory("corp");
		public static readonly DefendantCategory Government = new DefendantCategory("gov");
		public static readonly DefendantCategory Individual = new DefendantCategory("ind");

		private DefendantCategory(string key)
		{
			Add(key, this);
		}
	}
}