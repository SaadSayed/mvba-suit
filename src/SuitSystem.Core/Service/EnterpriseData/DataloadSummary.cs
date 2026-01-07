using System;
using System.Collections.Generic;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.EnterpriseData
{
	[RavenDbCollectionName("DataloadSummary")]
	public class DataloadSummary : IHaveStringId
	{
		public string JurisdictionKey { get; set; }
		public string DataloadKey { get; set; }
		public DateTime DataloadFileDate { get; set; }
		public List<DataloadSummaryRow> Data { get; set; }
		public string Id => DataloadKey.ToFullyQualifiedRavenDbId<DataloadSummary>();
	}

    [Serializable]
	public class DataloadSummaryRow
	{
        public PropertyAccountType PropertyType { get; set; }
		public string SubjurisdictionKey { get; set; }
		public int TaxYear { get; set; }
		public CancelIndicatorType CancelIndicator { get; set; }
		public PaidIndicatorType PaidIndicator { get; set; }
		public RollbackIndicatorType RollbackIndicator { get; set; }
		public string DelinquencyDate { get; set; }
		public IList<string> AccountNumbers { get; set; } = new List<string>();
        [JsonIgnore]
		public int NumberOfAccounts => AccountNumbers.Count;
		public decimal BaseTax { get; set; }
		public int TaxRecordCount { get; set; }
		public bool AllTaxRecordsPaidOrCanceled { get; set; }
		[JsonIgnore]
		public bool IsInsolvent => CancelIndicatorType.Insolvent == CancelIndicator;
	}
}