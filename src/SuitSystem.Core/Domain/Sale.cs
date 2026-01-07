using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Sale : DomainEntity<Sale>, IWorkingSetContainer
	{
        [CanBeNull]
        [UsedImplicitly]
        private IList<SaleCase> _cases;
        [CanBeNull]
        [UsedImplicitly]
		private IList<SaleEvent> _saleHistory;
        [CanBeNull]
        [UsedImplicitly]
        private IList<SaleTract> _tracts;
        [CanBeNull]
        private IPersistentList<SaleEvent> _wrappedSaleHistory;
        [CanBeNull]
        private IPersistentList<SaleTract> _wrappedTracts;
        [NotNull]
		public virtual IList<SaleTract> ActiveTracts
		{
			get { return Tracts.Where(x => x.Status != TractSaleStatus.Withdrawn).ToList(); }
		}
        [NotNull]
		public virtual IList<SaleCase> Cases => _cases ?? (_cases = new List<SaleCase>());
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db
		public virtual DateTime? CreateDate { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [TrimmedValueMaxLength(SaleMap.DeputySaleOfficerMaxLength)]
        [CanBeNull]
		public virtual string DeputySaleOfficer { get; set; }

		public virtual int? IssueDay { get; set; }
		public virtual int? IssueMonth { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public virtual int? IssueYear { get; set; }
        [CanBeNull]
        public virtual Newspaper Newspaper { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual DateTime? PublicationDate1 { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual DateTime? PublicationDate2 { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual DateTime? PublicationDate3 { get; set; }

		public virtual int? ReturnDay { get; set; }
		public virtual int? ReturnMonth { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public virtual int? ReturnYear { get; set; }
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        public virtual DateTime SaleDate { get; set; }
		[NotNull]
		public virtual IList<SaleEvent> SaleHistory => (_wrappedSaleHistory ?? (_wrappedSaleHistory = SetupBeforeAndAfterActions(_saleHistory)))
			.SetInternalList(_saleHistory = _saleHistory ?? new List<SaleEvent>());
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(SaleMap.SaleLocationMaxLength)]
        [CanBeNull]
        public virtual string SaleLocation { get; set; }

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual LawOfficer SaleOfficer { get; set; } = null; // not null in the db
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(SaleMap.SaleTimeMaxLength)]
        [CanBeNull]
        public virtual string SaleTime { get; set; }

        [NotNull]
		public virtual IList<SaleTract> Tracts
		{
			get
			{
				return (_wrappedTracts ?? (_wrappedTracts = SetupBeforeAndAfterActions(_tracts)))
					.SetInternalList(_tracts = _tracts ?? new List<SaleTract>())
					.Sort((x, y) => x.DisplayOrderNumber.CompareTo(y.DisplayOrderNumber));
			}
		}

        [NotNull]
		public virtual string SearchName => $"{County.Name} {SaleDate.DisplayAs_09_23_1976()}";

        [NotNull]
        public virtual string SearchTermWithYearAndMonth => $"{County.Name} {SaleDate.Year} {SaleDate:MMMM}";

        [NotNull]
        public virtual string SearchTermWithYear => $"{County.Name} {SaleDate.Year}";

		public virtual void AddCase(Case @case)
		{
			var anyMatch = Cases.Any(x => x.Case.Id.Equals(@case.Id));
			if (anyMatch)
			{
				return;
			}
			var saleCase = new SaleCase
				               {
					               Case = @case,
					               Sale = this,
					               DisplayOrderNumber = int.MaxValue
				               };
			Cases.Add(saleCase);
			Cases.NormalizeDisplayOrderNumbers();
		}

		public virtual bool RemoveCase([NotNull] Case @case)
		{
			var match = Cases.FirstOrDefault(x => x.Case.Equals(@case));
			if (!(match is null))
			{
				if (Tracts.All(y => y.Tract.Case != match.Case))
				{
					Cases.Remove(match);
					return true; // not in use, removed
				}
				return false; // in use, cannot remove
			}
			return true;  // not here
		}

        [NotNull]
		public virtual WorkingSetType WorkingSetType => WorkingSetType.Sale;

        [NotNull]
        public virtual IEnumerable<Case> GetOrderedCases()
		{
			return Cases
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.Case);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual bool UseBlankDeputy { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SaleType SaleType { get; set; } = null; // not null in the db

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
			where T : class, ICanHaveNaturalKeys, ICanSetSale
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.Sale = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.Sale = null);
		}
	}
}