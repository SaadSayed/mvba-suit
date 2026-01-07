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
	[DomainEntityUIDescription("Setting")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Setting : DomainEntity<Setting>, IWorkingSetContainer
	{
        [CanBeNull]
		private IList<SettingCase> _cases;
        [CanBeNull]
        private IList<SettingEvent> _settingHistory;
        [CanBeNull]
        private IPersistentList<SettingEvent> _wrappedSettingHistory;
        [NotNull]
		public virtual IList<SettingCase> Cases => _cases ?? (_cases = new List<SettingCase>());

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db

		[NaturalKey]
        [CanBeNull]
        public virtual StateCourt Court { get; set; }

		[NaturalKey]
        [CanBeNull]
		public virtual CourtType CourtType { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SettingType SettingType { get; set; } = null; // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SettingLocationType SettingLocationType { get; set; } = null; // not null in the db
		
		[NaturalKey]
		[TrimmedValueMaxLength(SettingMap.OtherLocationMaxLength)]
        [CanBeNull]
		public virtual string OtherLocation { get; set; }
		public virtual DateTime? CreateDate { get; set; }
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db
		
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        public virtual DateTime SettingDate { get; set; }
		[NotNull]
		public virtual IList<SettingEvent> SettingHistory => (_wrappedSettingHistory ?? (_wrappedSettingHistory = SetupBeforeAndAfterActions(_settingHistory)))
			.SetInternalList(_settingHistory = _settingHistory ?? new List<SettingEvent>());
		[NaturalKey]
		public virtual int? SettingTime { get; set; }

        [NotNull]
	    public virtual string SettingSummary => $"{SettingDate.DisplayAs_09_23_1976()} {SettingTime.GetDisplayTime()}".Trim();

		public virtual void AddCase([NotNull] Case @case)
		{
			var anyMatch = Cases.Any(x => x.Case.Id.Equals(@case.Id));
			if (anyMatch)
			{
				return;
			}
			var judgmentCase = new SettingCase
				                   {
					                   Case = @case,
					                   Setting = this,
					                   DisplayOrderNumber = int.MaxValue
				                   };
			Cases.Add(judgmentCase);
			Cases.NormalizeDisplayOrderNumbers();
		}

        [NotNull]
		public virtual string SearchName => $"{County.Name} {SettingDate.DisplayAs_09_23_1976()}";

		public virtual bool RemoveCase(Case @case)
		{
			var match = Cases.FirstOrDefault(x => x.Case.Equals(@case));
			if (!(match is null))
			{
				Cases.Remove(match);
			}
			return true;
		}

        [NotNull]
		public virtual string SearchTermWithYearAndMonth => $"{County.Name} {SettingDate.Year} {SettingDate:MMMM}";
        [NotNull]
        public virtual string SearchTermWithYear => $"{County.Name} {SettingDate.Year}";
        [NotNull]
        public virtual WorkingSetType WorkingSetType => WorkingSetType.Setting;
        [NotNull]
        public virtual IEnumerable<Case> GetOrderedCases()
		{
			return Cases
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.Case);
		}
        [NotNull]
        public virtual IEnumerable<Case> GetActiveOrderedCases()
		{
			return Cases
				.Where(x => !x.Withdrawn)
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.Case);
		}
        [NotNull]
        public virtual IEnumerable<Case> GetSelectedOrderedCases([NotNull]User user)
		{
			var selectedCases = user.SelectedCases.Select(x => x.Case);
			return Cases
				.Where(x => selectedCases.Contains(x.Case))
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.Case);
		}

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
			where T : class, ICanHaveNaturalKeys, ICanSetSetting
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.Setting = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.Setting = null);
		}
	}
}