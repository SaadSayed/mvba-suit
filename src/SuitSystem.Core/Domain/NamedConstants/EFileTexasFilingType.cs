using System;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class EFileTexasFilingType : NamedConstant<EFileTexasFilingType>
	{
		[DefaultKey]
		public static readonly EFileTexasFilingType Both = new EFileTexasFilingType("both", "Both", "Initial, Subsequent", 3, (initial, subsequent) => initial && subsequent);
		public static readonly EFileTexasFilingType Initial = new EFileTexasFilingType("initial", "Initial", "Initial", 1, (initial, subsequent) => initial && !subsequent);
		public static readonly EFileTexasFilingType None = new EFileTexasFilingType("none", "None", "None", 4, (initial, subsequent) => !initial && !subsequent);
		public static readonly EFileTexasFilingType Subsequent = new EFileTexasFilingType("subsequent", "Subsequent", "Subsequent", 2, (initial, subsequent) => !initial && subsequent);
		private readonly Func<bool, bool, bool> _isMatch;

		private EFileTexasFilingType(string key, string description, string displayDescription, int displayOrder, Func<bool, bool, bool> isMatch)
		{
			_isMatch = isMatch;
			Description = description;
			DisplayDescription = displayDescription;
			DisplayOrder = displayOrder;
			Add(key, this);
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string DisplayDescription { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrder { get; }

		public static EFileTexasFilingType GetFor(bool isInitial, bool isSubsequent)
		{
			return GetAll().SingleOrDefault(x => x._isMatch(isInitial, isSubsequent));
		}

		public bool IsMatch(EFileTexasFilingType other)
		{
			if (this == Both && other != None ||
				other == Both && this != None)
			{
				return true;
			}
			return this == other;
		}
	}
}