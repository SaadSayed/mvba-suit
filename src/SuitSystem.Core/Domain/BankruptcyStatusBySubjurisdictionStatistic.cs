using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain
{
	[UsedImplicitly]
	public class BankruptcyStatusBySubjurisdictionStatistic : BasicDomainEntity
	{
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public virtual string AccountNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal BaseTax { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public virtual string CaseNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual DateTime? CreateDate { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public virtual string Details { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual DateTime? EventDate { get; set; }
        [CanBeNull]
        public virtual string EventType { get; set; }
		public virtual int Jurisdiction_Id { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public virtual string Status { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual int Subjurisdiction_Id { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual decimal TotalDue { get; set; }
	}
}