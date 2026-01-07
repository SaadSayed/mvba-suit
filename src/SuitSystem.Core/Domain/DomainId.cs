using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain
{
	[UsedImplicitly]
	public class DomainId : BasicDomainEntity
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int Id { get; set; }
	}
}