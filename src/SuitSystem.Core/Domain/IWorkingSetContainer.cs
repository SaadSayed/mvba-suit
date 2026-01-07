using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	public interface IWorkingSetContainer
	{
		int Id { get; }
		string SearchName { get; }
		WorkingSetType WorkingSetType { get; }
		void AddCase(Case @case);
		IEnumerable<Case> GetOrderedCases();
		bool RemoveCase(Case @case);
	}
}