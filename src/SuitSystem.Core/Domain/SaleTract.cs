using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Sale Tract")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class SaleTract : DomainEntity<SaleTract>, IDisplayOrder, ICanSetSale
	{
		public virtual decimal MinimumBid { get; set; }
		public virtual decimal PurchasePrice { get; set; }
		[CanBeNull]
        public virtual Address PurchaserAddress { get; set; }
        [TrimmedValueMaxLength(SaleTractMap.PurchaserNameMaxLength), CanBeNull]
        public virtual string PurchaserName { get; set; }
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual TractSaleStatus Status { get; set; } = null; // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Tract Tract { get; set; } = null;  // not null in the db
        [TrimmedValueMaxLength(SaleTractMap.TrusteeMaxLength), CanBeNull]
        public virtual string Trustee { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Sale Sale { get; set; } = null; // not null in the db
        public virtual int DisplayOrderNumber { get; set; }

		public virtual bool IsWithdrawn()
		{
			return Status == TractSaleStatus.Withdrawn;
		}

		public virtual bool IsReSale()
		{
			var saleTracts = Tract.SaleTracts
                .OrderByDescending(x => x.Sale.SaleDate)
                .SkipWhile(x => x != this)
                .ToList();
			return saleTracts.Count > 1 && saleTracts.Skip(1).Any(x => x.Status == TractSaleStatus.BidInTrust);
		}
	}
}