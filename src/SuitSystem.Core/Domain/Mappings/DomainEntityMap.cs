using FluentNHibernate.Mapping;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Mappings
{
	public class DomainEntityMap<T> : ClassMap<T>
		where T : DomainEntity<T>
	{
		protected DomainEntityMap()
		{
// ReSharper disable once DoNotCallOverridableMethodsInConstructor
			Id(x => x.Id);
		}
	}
}