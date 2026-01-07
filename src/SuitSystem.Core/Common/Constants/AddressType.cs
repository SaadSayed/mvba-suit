using System;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class InformationSource : NamedConstant<InformationSource>
	{
		public static readonly string TaxOfficeKey = "taxoffice";
		public static readonly string MvbaKey = "mvba";
		[DefaultKey]
		public static readonly InformationSource MVBA = new InformationSource(MvbaKey, "MVBA Address", "Mvba", "MVBA", 2);
		public static readonly InformationSource TaxOffice = new InformationSource(TaxOfficeKey, "Tax Office Address", "Tax Office", "Tax Office", 1);

		private InformationSource([NotNull] string key, [NotNull] string description, [NotNull] string databaseKey, [NotNull] string oracleComparisonKey, int displayOrderNumber)
		{
			Add(description, this);
			if (string.Compare(key, oracleComparisonKey, StringComparison.OrdinalIgnoreCase) > 0)
			{
				Add(oracleComparisonKey, this);
			}
			Add(key, this);
			Description = description;
		    OracleComparisonKey = oracleComparisonKey;
		    DisplayOrderNumber = displayOrderNumber;
			DatabaseKey = databaseKey;
		}
		
		public static bool IsTaxOffice([CanBeNull] string addressType)
		{
			if (addressType is null)
			{
				return false;
			}
			return TaxOfficeKey.Equals(addressType, StringComparison.CurrentCultureIgnoreCase) || TaxOffice.DatabaseKey.Equals(addressType, StringComparison.CurrentCultureIgnoreCase);
		}
		
		public static bool IsMvba([CanBeNull] string addressType)
		{
			if (addressType is null)
			{
				return false;
			}
			return MvbaKey.Equals(addressType, StringComparison.CurrentCultureIgnoreCase) || MVBA.DatabaseKey.Equals(addressType, StringComparison.CurrentCultureIgnoreCase);
		}

		[NotNull]
		public string DatabaseKey { get; }

		[NotNull]
		public string Description { get; }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string OracleComparisonKey { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
	}

	public class AddressType : NamedConstant<AddressType>
	{
		[DefaultKey]
		public static readonly AddressType MVBA = new AddressType("mvba", "MVBA Address", "Mvba", "MVBA", 2);
		public static readonly AddressType Return = new AddressType("return", "Post Office", "Return", "Return", 3);
		public static readonly AddressType TaxOffice = new AddressType("taxoffice", "Tax Office Address", "Tax Office", "Tax Office", 1);

		private AddressType([NotNull] string key, [NotNull] string description, [NotNull] string databaseKey, [NotNull] string oracleComparisonKey, int displayOrderNumber)
		{
			Add(description, this);
			if (string.Compare(key, oracleComparisonKey, StringComparison.OrdinalIgnoreCase) > 0)
			{
				Add(oracleComparisonKey, this);
			}
			Add(key, this);
			Description = description;
		    OracleComparisonKey = oracleComparisonKey;
		    DisplayOrderNumber = displayOrderNumber;
			DatabaseKey = databaseKey;
		}

		[NotNull]
		public string DatabaseKey { get; }

		[NotNull]
		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global

		// ReSharper disable once MemberCanBePrivate.Global
		public string OracleComparisonKey { get; }
	    public int DisplayOrderNumber { get; }
	}
}