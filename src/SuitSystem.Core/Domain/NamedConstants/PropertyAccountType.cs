using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class PropertyAccountType : NamedConstant<PropertyAccountType>
	{
		public static readonly PropertyAccountType MobileHome = new PropertyAccountType("mobilehome", "Mobile Home", "H", 4);
		public static readonly PropertyAccountType Oil = new PropertyAccountType("oil", "Oil", "O", 3);
		public static readonly PropertyAccountType Other = new PropertyAccountType("other", "Other", "X", 5);
		public static readonly PropertyAccountType Personal = new PropertyAccountType("personal", "Personal", "P", 2);
		[DefaultKey]
		public static readonly PropertyAccountType Real = new PropertyAccountType("real", "Real", "R", 1);
		public static readonly PropertyAccountType Unknown = new PropertyAccountType("unknown", "Unknown", "U", 6);

		private PropertyAccountType(string databaseKey, string description, string dataLoadFileCode, int displayOrderNumber)
		{
			Add(dataLoadFileCode, this);
			if (string.Compare(databaseKey, description, StringComparison.OrdinalIgnoreCase) != 0)
			{
				Add(description, this);
			}
			Add(databaseKey, this);
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			DataloadFileCode = dataLoadFileCode;
		}

		public string DataloadFileCode { get; }

		public string Description { get; }

		public int DisplayOrderNumber { get; }
	}
}