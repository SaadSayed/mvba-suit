using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Common.Dataload
{
	public class DataloadAccountTaxRecord
	{
        [NotNull]
        public List<DataloadErrorMessage> ErrorMessages { get; } = new List<DataloadErrorMessage>();
        [NotNull]
        public string AccountNumber { get; set; } = "";
		public decimal? Acres { get; set; }
		public string Addition { get; set; }
		public string Bankruptcy { get; set; }
		public decimal BaseTax { get; set; }
		public string Block { get; set; }
		public string CancelIndicator { get; set; }
		public string CauseNumber { get; set; }
		public decimal? DecimalInterest { get; set; }
		public string DelinquencyDate { get; set; }
		public string GeoNumber { get; set; }
		public string HoldIndicator { get; set; }
        [NotNull]
        public string FileLineId { get; set; } = "";
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string SourceFile { get; set; }
		public decimal? InterestSinkingTax { get; set; }
        [CanBeNull]
		public string JudgmentDate { get; set; }
		public string JudgmentFromYear { get; set; }
		public string JudgmentToYear { get; set; }
		public string JurisCause { get; set; }
		[CanBeNull]
        public string JurisdictionCode { get; set; }
		public string LeaseType { get; set; }
		public string LegalDescription { get; set; }
		public string Lot { get; set; }
		[CanBeNull]
        public string MailingCity { get; set; }
		[CanBeNull]
        public string MailingState { get; set; }
        [CanBeNull]
		public string MailingStreet { get; set; }
		[CanBeNull]
        public string MailingZipCode { get; set; }
		public string MailingZipPlus { get; set; }
		public decimal? MaintenanceOperationsTax { get; set; }
		public decimal? MineralInterest { get; set; }
		public string MineralLeaseNumber { get; set; }
		public string MvbaAccountNumber { get; set; }
        [CanBeNull]
		public string Name1 { get; set; }
		public string Name2 { get; set; }
		public decimal? OriginalTax { get; set; }
		public string PaidIndicator { get; set; }
		public string PayoutDate { get; set; }
		public string PropertyLoadComment { get; set; }
		public string PropertyType { get; set; }
		public string Receipt { get; set; }
		public string ReturnIndicator { get; set; }
		public string RollbackIndicator { get; set; }
		public string SelectFlag { get; set; }
		public string SitusCity { get; set; }
		public string SitusState { get; set; }
		public string SitusStreet { get; set; }
        [CanBeNull]
		public string SitusZipCode { get; set; }
        [CanBeNull]
		public string SitusZipPlus { get; set; }
        [NotNull]
        public string SubjurisdictionCode { get; set; } = "";
		public string TaxRollKey { get; set; }
        [NotNull]
        public string TaxYear { get; set; } = "";
        public int? TaxYearAsInt { get; set; }
        public string Tract { get; set; }
		public string TypeInterest { get; set; }
		public int DataloadPipId { get; set; }
		/// <summary>
		/// ravendb id
		/// </summary>
		public string Id => (AccountNumber + "_" + SubjurisdictionCode + "_" + TaxYear+"_"+FileLineId).ToFullyQualifiedRavenDbId<DataloadAccountTaxRecord>();

		public int Hash
		{
			get
			{
				var sb = new StringBuilder();
				foreach (var property in typeof(DataloadAccountTaxRecord).GetProperties().OrderBy(x=>x.Name))
				{
					if (property.Name == Reflection.GetPropertyName((DataloadAccountTaxRecord x) =>x.Hash) || // this property
					    property.Name == Reflection.GetPropertyName((DataloadAccountTaxRecord x) =>x.ErrorMessages) // not populated
					)
					{
						continue;
					}

					sb.Append(JsonReaderWriter.SerializeForComparison(property.GetValue(this)));
				}
				return sb.ToString().GetHashCode();
			}
		}
		public string FileDate { get; set; }
	}
}