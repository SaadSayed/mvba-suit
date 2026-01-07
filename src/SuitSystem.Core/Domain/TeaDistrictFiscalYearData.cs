using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class TeaDistrictFiscalYearData : BasicDomainEntity
	{
		public virtual string CombinedIdentifier => SchoolDistrict_Id + "_" + FiscalYearEndingDate.Year;
		public virtual DateTime FiscalYearEndingDate { get; set; }
		public virtual int Id { get; set; }
        [CanBeNull]
		public virtual string Name { get; set; }
		public virtual int SchoolDistrict_Id { get; set; }
        [CanBeNull]
        public virtual string CountyName { get; set; }
        [CanBeNull]
        public virtual string Number { get; set; }
	}
}