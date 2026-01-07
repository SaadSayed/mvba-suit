using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ClientType : NamedConstant<ClientType>
	{
		public static readonly ClientType MvbaClient = new ClientType("mvbaclient", "Mvba Client");
		public static readonly ClientType NonMvbaClient = new ClientType("nonmvbaclient", "Non-Client");

		private ClientType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}