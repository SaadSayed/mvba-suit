using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class IncludeExcludeOptions : NamedConstant<IncludeExcludeOptions>
	{
		public static readonly IncludeExcludeOptions Include = new IncludeExcludeOptions("include", "Include", 1, Option_IncludeExclude.Include);
		public static readonly IncludeExcludeOptions Exclude = new IncludeExcludeOptions("exclude", "Exclude", 2, Option_IncludeExclude.Exclude);

		private IncludeExcludeOptions(string key, string description, int displayOrderNumber, Option_IncludeExclude option)
		{
			Add(key, this);
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Option = option;
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
		public Option_IncludeExclude Option { get; }

		public static IncludeExcludeOptions GetFor(bool value)
		{
			return value ? Include : Exclude;
		}
		public static IncludeExcludeOptions GetFor(Option_IncludeExclude value)
		{
			return GetAll().First(x=>x.Option == value);
		}
	}

	public enum Option_IncludeExclude
	{
		Exclude = 0,
		Include = 1
	}
}