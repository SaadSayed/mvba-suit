using System.Collections.Generic;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public class UserPreferenceSearchIndex : AbstractIndexCreationTask<RavenUserPreference, UserPreferenceSearchIndex.UserPreferenceRow>
    {
        public UserPreferenceSearchIndex()
        {
            Map = userPreferences =>
                from userPreference in userPreferences
                select new UserPreferenceRow
                {
                    Id = userPreference.Id,
                    User = userPreference.User,
                    DomainId = userPreference.DomainId,
                    SettingIds = userPreference.SettingIds,
                    Type = userPreference.Type,
                    Version = userPreference.Version
                };

            Store(x=>x.User, FieldStorage.No);
            Store(x=>x.DomainId, FieldStorage.No);
            Store(x=>x.Id, FieldStorage.No);
        }

        public class UserPreferenceRow
        {
            public string Id { get; set; }
            public string User { get; set; }
            public string DomainId { get; set; }
            public IList<string> SettingIds { get; set; }
            public string Type { get; set; }
            public string Version { get; set; }
        }
    }
}