using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Common.Dataload
{
	public class JurisdictionDataloadMappingCodes : IHaveStringId
	{
        public IList<DataloadMappingCode> SubjurisdictionMappingCodes { get; set; } = new List<DataloadMappingCode>();
        public IList<DataloadMappingCode> HoldMappingCodes { get; set; } = new List<DataloadMappingCode>();
        public IList<DataloadMappingCode> CommentMappingCodes { get; set; } = new List<DataloadMappingCode>();
        public IList<DataloadMappingCode> PropertyTypeMappingCodes { get; set; } = new List<DataloadMappingCode>();
        public string Id => JurisdictionKey.ToFullyQualifiedRavenDbId<JurisdictionDataloadMappingCodes>();
		public string JurisdictionKey { get; set; }
		public IList<DataloadMappingCode> BankruptcyMappingCodes { get; set; } = new List<DataloadMappingCode>();
        public IList<DataloadMappingCode> PaidIndicatorCodes { get; set; } = new List<DataloadMappingCode>();
        public IList<DataloadMappingCode> CancelIndicatorCodes { get; set; } = new List<DataloadMappingCode>();
        public IList<DataloadMappingCode> CauseMappingCodes { get; set; } = new List<DataloadMappingCode>();
        public string CommentCodePreCheckReplaceRegex { get; set; }
		public string HoldCodePrePreCheckReplaceRegex { get; set; }
	}
}