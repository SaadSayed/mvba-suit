using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class BasicOperation : NamedConstant<BasicOperation>
	{
		public new static readonly BasicOperation Add = new BasicOperation("add", "add", "added");
		public static readonly BasicOperation Deactivate = new BasicOperation("deactivate", "de-activate", "de-activated");
		public static readonly BasicOperation Delete = new BasicOperation("delete", "delete", "deleted");
		public static readonly BasicOperation Dismiss = new BasicOperation("dismiss", "dismiss", "dismissed");
		public static readonly BasicOperation Reactivate = new BasicOperation("reactivate", "re-activate", "re-activated");
		public static readonly BasicOperation Remove = new BasicOperation("remove", "remove", "removed");
		public static readonly BasicOperation Save = new BasicOperation("save", "save", "saved");

		private BasicOperation(string key, string presentTense, string pastTense)
		{
			PresentTense = presentTense;
			PastTense = pastTense;
			Add(key, this);
		}

		public string PastTense { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string PresentTense { get; }
	}
}