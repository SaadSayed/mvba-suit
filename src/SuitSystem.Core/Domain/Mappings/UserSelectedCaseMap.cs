using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class UserSelectedCaseMap : DomainEntityMap<UserSelectedCase>
	{
		public UserSelectedCaseMap()
		{
			References(x => x.User);
			References(x => x.Case);
		}
	}
}