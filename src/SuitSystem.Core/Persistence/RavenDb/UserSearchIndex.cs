using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public class UserSearchIndex : AbstractIndexCreationTask<RavenUser, UserSearchIndex.UserSearchFields>
    {
        public UserSearchIndex()
        {
            Map = users =>
                from user in users
                select new UserSearchFields
                {
                    Id = user.Id,
                    DisplayName = user.DisplayName,
                    Key = user.Key,
                    UserId = user.UserId,
                    Active = user.Active,
                    Alias = user.Alias,
                    HasFieldsNeededToFileCase = user.HasFieldsNeededToFileCase,
                    Email = user.Email,
                    LoginName = user.LoginName
                };
            Analyzers = new Dictionary<Expression<Func<UserSearchFields, object>>, string>
            {
                // see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
                { x => x.DisplayName, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
                { x => x.Alias, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
                { x => x.Key, "Lucene.Net.Analysis.Standard.StandardAnalyzer" }
            };
            Index(x=>x.DisplayName, FieldIndexing.Search);
            Index(x=>x.Alias, FieldIndexing.Exact);
            Index(x=>x.Active, FieldIndexing.Exact);
            Index(x=>x.HasFieldsNeededToFileCase, FieldIndexing.Exact);
        }

        public class UserSearchFields
        {
            public string DisplayName { get; set; }
            public string Key { get; set; }
            public int UserId { get; set; }
            public string Id { get; set; }
            public bool Active { get; set; }
            public string Alias { get; set; }
            public bool HasFieldsNeededToFileCase { get; set; }
            public string Email { get; set; }
            public string LoginName { get; set; }
        }
    }
}