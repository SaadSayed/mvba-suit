using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Common.Persistence.Domain
{
	public abstract class RavenAggregateRoot : IHaveStringId
	{
		/// <summary>
		/// raven id
		/// </summary>
		public string Id => GetDbId().ToFullyQualifiedRavenDbId(GetType());

		public abstract int GetDbId();
	}
}