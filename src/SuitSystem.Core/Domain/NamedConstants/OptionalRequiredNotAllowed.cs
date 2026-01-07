using System;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class OptionalRequiredNotAllowed : NamedConstant<OptionalRequiredNotAllowed>
	{
		public string Description { get; }
		public int DisplayOrderNumber { get; }
		private readonly Func<bool?, bool> _isMatch;
		[DefaultKey]
		public static readonly OptionalRequiredNotAllowed Optional = new OptionalRequiredNotAllowed("optional", "Optional", 1, x=> !x.HasValue);
		public static readonly OptionalRequiredNotAllowed Required = new OptionalRequiredNotAllowed("required", "Required", 2, x=> x == true);
		public static readonly OptionalRequiredNotAllowed NotAllowed = new OptionalRequiredNotAllowed("not-allowed", "NotAllowed", 3, x=> x == false);

		private OptionalRequiredNotAllowed(string key, string description, int displayOrderNumber, Func<bool?, bool> isMatch)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
			_isMatch = isMatch;
		}
		public static OptionalRequiredNotAllowed GetFor(bool? value)
		{
			return GetAll().First(x => x._isMatch(value));
		}
	}
}