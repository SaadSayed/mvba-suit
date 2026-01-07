using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class OfficeType : NamedConstant<OfficeType>
	{
		[DefaultKey]
		public static readonly OfficeType Branch = new OfficeType("Branch", "Branch Office");
		public static readonly OfficeType Field = new OfficeType("Field", "Field Office");
		public static readonly OfficeType Main = new OfficeType("Main", "Main Office");

		private OfficeType(string key, string description)
		{
			Description = description;
			Add(key, this);
            Add(description, this);
		}

		public string Description { get; }
	}
}