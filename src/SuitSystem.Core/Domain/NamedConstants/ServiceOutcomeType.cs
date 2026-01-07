using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ServiceOutcomeType : NamedConstant<ServiceOutcomeType>
	{
		// alphabetical except for Served (first item) and NoOutcome (last item)
		public static readonly ServiceOutcomeType Served = new ServiceOutcomeType("served", "Served", 1);

		public static readonly ServiceOutcomeType BadAddress = new ServiceOutcomeType("badAddress", "Bad Address", 2);
		public static readonly ServiceOutcomeType CitationExpired = new ServiceOutcomeType("CitationExpired", "Citation Expired", 3);
		public static readonly ServiceOutcomeType CitationNotIssued = new ServiceOutcomeType("CitationNotIssued", "Citation Not Issued", 4);
		public static readonly ServiceOutcomeType Deceased = new ServiceOutcomeType("deceased", "Deceased", 5);
		public static readonly ServiceOutcomeType DefectiveService = new ServiceOutcomeType("defectiveService", "Defective Service", 6);
		public static readonly ServiceOutcomeType NoReturnInFile = new ServiceOutcomeType("noReturnInFile", "No Return In File", 7);
		[DefaultKey]
		public static readonly ServiceOutcomeType NotServed = new ServiceOutcomeType("notServed", "Not Served", 8);
		public static readonly ServiceOutcomeType ReturnedUnserved = new ServiceOutcomeType("returned Unserved", "Returned Unserved", 9);
		public static readonly ServiceOutcomeType UnableToForward = new ServiceOutcomeType("unableToForward", "Unable to Forward", 10);
		public static readonly ServiceOutcomeType UnableToLocate = new ServiceOutcomeType("unableToLocate", "Unable To Locate", 11);
		public static readonly ServiceOutcomeType UnableToMakeContact = new ServiceOutcomeType("unableToMakeContact", "Unable to Make Contact", 12);
		public static readonly ServiceOutcomeType Unclaimed = new ServiceOutcomeType("unclaimed", "Unclaimed", 13);

		public static readonly ServiceOutcomeType NoOutcome = new ServiceOutcomeType("nooutcome", "No Outcome", 10000);

		private ServiceOutcomeType(string key, string description, int displayOrder)
		{
			Description = description;
			DisplayOrder = displayOrder;
			Add(key, this);
		}

		public string Description { get; }
		public int DisplayOrder { get; }
	}
}