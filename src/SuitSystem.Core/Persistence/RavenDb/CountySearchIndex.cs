using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public class CountySearchIndex : AbstractIndexCreationTask<RavenCounty, CountySearchIndex.CountySearchFields>
    {
        public CountySearchIndex()
        {
            Map = counties =>
                from county in counties
                select new CountySearchFields
                {
                    Id = county.Id,
                    Name = county.Name,
                    Key = county.Key,
                    CountyId = county.CountyId
                };
            Analyzers = new Dictionary<Expression<Func<CountySearchFields, object>>, string>
            {
                // see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
                { x => x.Name, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
                { x => x.Key, "Lucene.Net.Analysis.Standard.StandardAnalyzer" }
            };
            Index(x=>x.Name, FieldIndexing.Default);
        }

        public class CountySearchFields
        {
            public string Name { get; set; }
            public string Key { get; set; }
            public int CountyId { get; set; }
            public string Id { get; set; }
        }
    }
}