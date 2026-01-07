using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class CaseSet : DomainEntity<CaseSet>, IWorkingSetContainer
	{
        [CanBeNull]
		private IList<CaseSetCase> _cases;

        [NotNull]
		public virtual IList<CaseSetCase> Cases => _cases ?? (_cases = new List<CaseSetCase>());

		public virtual void AddCase([NotNull] Case @case)
		{
			var anyMatch = Cases.Any(x => x.Case.Id.Equals(@case.Id));
			if (anyMatch)
			{
				return;
			}
			var caseSetCase = new CaseSetCase
				                  {
					                  Case = @case,
					                  CaseSet = this,
					                  DisplayOrderNumber = int.MaxValue
				                  };
			Cases.Add(caseSetCase);
			Cases.NormalizeDisplayOrderNumbers();
		}

		public virtual string SearchName => throw new NotImplementedException();

		public virtual bool RemoveCase([CanBeNull] Case @case)
		{
			var match = Cases.FirstOrDefault(x => x.Case.Equals(@case));
			if (!(match is null))
			{
				Cases.Remove(match);
			}
			return true;
		}

		public virtual WorkingSetType WorkingSetType => WorkingSetType.Normal;

        [NotNull]
		public virtual IEnumerable<Case> GetOrderedCases()
		{
			return Cases
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.Case);
		}

        [NotNull]
        public virtual IEnumerable<Case> GetSelectedOrderedCases([NotNull] User user)
		{
			var selectedCases = user.SelectedCases.Select(x => x.Case).ToList();
			return Cases
				.Where(x => selectedCases.Count == 0 || selectedCases.Contains(x.Case))
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.Case);
		}
	}
}