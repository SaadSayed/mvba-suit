using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain
{
	public abstract class KeyEntity<T> : DomainEntity<T>, IHaveKey
		where T : KeyEntity<T>
	{
		public abstract string Key{ get; set; }
	}

}