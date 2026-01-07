using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	public interface IRavenDbUpdater
	{
		void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames);
		bool IsMatch(DomainEntity item);
		void UpdateIndex(DomainEntity item);
		DomainEntity GetAggregateRoot(DomainEntity item);
	}
}