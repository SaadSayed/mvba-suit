using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class TeaData : DomainEntity<TeaData>, ITeaDataFiscalYear
	{
		public virtual int Amount { get; set; }
		[NaturalKey]
		public virtual DateTime FiscalYearEndingDate { get; set; }
		[NaturalKey]
		public virtual int SchoolDistrict_Id { get; set; }
        [NaturalKey]
        [TrimmedValueMaxLength(TeaDataMap.TypeMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Type { get; set; } = null; // not null in the db
		[NaturalKey]
		public virtual int Year { get; set; }
	}

	[UsedImplicitly]
	public class TeaDataYear : BasicDomainEntity, ITeaDataFiscalYear
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual DateTime FiscalYearEndingDate { get; set; }
	}

	public interface ITeaDataFiscalYear
	{
		DateTime FiscalYearEndingDate { get; }
	}
}