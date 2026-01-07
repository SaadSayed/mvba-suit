using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Persistence.RavenDb
{
	[RavenDbCollectionName("UserSessionInfo")]
	public class UserSessionInfo : IHaveStringId
	{
		public int UserId { get; set; }
		public string UserLogin { get; set; }
		public string Key { get; set; }
		public object Data { get; set; }
        public string Id { get; set; } = "";
    }

	public class UserSessionInfoIndex : AbstractIndexCreationTask<UserSessionInfo, UserSessionInfoRow>
	{
		public UserSessionInfoIndex()
		{
			Map = userSessionInfos => from u in userSessionInfos
				select new UserSessionInfoRow
				{
					Id = u.Id,
					UserId = u.UserId,
					UserLogin = u.UserLogin,
					Key = u.Key
				};

			StoreAllFields(FieldStorage.Yes);

			Index(x => x.UserId, FieldIndexing.Exact);
			Index(x => x.UserLogin, FieldIndexing.Exact);
			Index(x => x.Key, FieldIndexing.Exact);
		}
	}

	public class UserSessionInfoRow
	{
		public string Id { get; set; }
		public int UserId { get; set; }
		public string UserLogin { get; set; }
		public string Key { get; set; }
	}
}