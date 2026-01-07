using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public class BankruptcyCaseSearchIndex : AbstractIndexCreationTask<RavenBankruptcyCase, BankruptcyCaseSearchIndex.BankruptcyCaseSearchFields>
    {
        public BankruptcyCaseSearchIndex()
        {
            Map = bankruptcyCases =>
                from bankruptcyCase in bankruptcyCases
                select new BankruptcyCaseSearchFields
                {
                    Id = bankruptcyCase.Id,
                    BankruptcyCaseId = bankruptcyCase.BankruptcyCaseId,
                    CaseNumber = bankruptcyCase.CaseNumber,
                    CourtId = bankruptcyCase.CourtId,
                    Claimants = bankruptcyCase.Claimants,
                    ChapterType = bankruptcyCase.ChapterType,
                    Status = bankruptcyCase.Status,
                    DateFiled = bankruptcyCase.DateFiled,
                    StatusDate = bankruptcyCase.StatusDate,
                    CreateDate = bankruptcyCase.CreateDate,
                    DebtorNamesAndAliases = bankruptcyCase.DebtorNamesAndAliases,
                    NonTrusteeParticipantNames = bankruptcyCase.NonTrusteeParticipantNames,
                    ClaimantKeys = bankruptcyCase.ClaimantKeys,
                    PotentialClaimantKeys = bankruptcyCase.PotentialClaimantKeys,
                    HasPropertyAccounts = bankruptcyCase.HasPropertyAccounts,
                    AssetType = bankruptcyCase.AssetType,
                    ClaimsAndObjections = bankruptcyCase.ClaimsAndObjections,
                    CaseAlert = bankruptcyCase.CaseAlert,
                    Hash = bankruptcyCase.Hash,
                    LastModified = MetadataFor(bankruptcyCase).Value<DateTime>("Last-Modified")
                };
            Analyzers = new Dictionary<Expression<Func<BankruptcyCaseSearchFields, object>>, string>
                        {
				            // see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
				            { x => x.DebtorNamesAndAliases, "Lucene.Net.Analysis.Standard.StandardAnalyzer" }, // needs to capture numbers 
				            { x => x.NonTrusteeParticipantNames, "Lucene.Net.Analysis.Standard.StandardAnalyzer" }, // needs to capture numbers 
			            };
            Index(x => x.LastModified, FieldIndexing.Search);
            Index(x => x.Status, FieldIndexing.Exact);
            Index(x => x.CaseNumber, FieldIndexing.Exact);
            Index(x => x.CourtId, FieldIndexing.Search);
            Index(x => x.Claimants, FieldIndexing.No); // not searched
            Store(x => x.Claimants, FieldStorage.Yes); // is mapped to an object
            Index(x => x.ClaimsAndObjections, FieldIndexing.Search);
            Index(x => x.ClaimantKeys, FieldIndexing.Search); // is searched
            Store(x => x.ClaimantKeys, FieldStorage.Yes); // is mapped to an object
            Index(x => x.PotentialClaimantKeys, FieldIndexing.Search); // is searched
            Store(x => x.PotentialClaimantKeys, FieldStorage.Yes); // is mapped to an object
            Index(x => x.ChapterType, FieldIndexing.Search);
            Index(x => x.HasPropertyAccounts, FieldIndexing.Search);
            Index(x => x.AssetType, FieldIndexing.Search);
        }

        public class BankruptcyCaseSearchFields : BankruptcyCaseIndexObjectPrimaryKey, IHaveLastModified
        {
            private DateTime? _dateFiled;
            private DateTime? _statusDate;
            private DateTime? _createDate;
            private DateTime _lastModified;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string DebtorNamesAndAliases { get; set; } = null;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string CaseNumber { get; set; } = null;
            [NotNull]
            public RavenBankruptcyClaimant[] Claimants { get; set; } = { };
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string ChapterType { get; set; } = null;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Status { get; set; } = null;
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? DateFiled
            {
                get => _dateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _dateFiled = value;
            }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? StatusDate
            {
                get => _statusDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _statusDate = value;
            }
            public DateTime? CreateDate
            {
                get => _createDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _createDate = value;
            }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            public string[] ClaimantKeys { get; set; } = { };
            [NotNull]
            public string[] PotentialClaimantKeys { get; set; } = { };
            public bool HasPropertyAccounts { get; set; }
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string AssetType { get; set; } = null;
            [NotNull]
            public List<string> ClaimsAndObjections { get; set; } = new List<string>();
            public int CourtId { get; set; }
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Id { get; set; } = null;
            public DateTime LastModified
            {
                get => _lastModified.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _lastModified = value;
            }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [CanBeNull]
            public string CaseAlert { get; set; }
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string NonTrusteeParticipantNames { get; set; } = null;
            public int Hash { get; set; }
        }


        public class BankruptcyHashIndexRow
        {
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Id { get; set; } = null;
            public int BankruptcyCaseId { get; set; }
            public int Hash { get; set; }
        }
    }
}