using System;

using MvbaCore;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Suit;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class SuitCaseSearchSortBy : NamedConstant<SuitCaseSearchSortBy>
    {
        [DefaultKey]
        public static readonly SuitCaseSearchSortBy CauseNumber = new SuitCaseSearchSortBy("causenumber",
            "Cause Number",
            true,
            true,
            1,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    var orderByDescending = query.OrderByDescending(x => x.CauseNumberWithFallBackControlNumber);
                    return orderByDescending;
                }

                return query.OrderBy(x => x.CauseNumberWithFallBackControlNumber);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.CauseNumberWithFallBackControlNumber);
                }

                return query.ThenBy(x => x.CauseNumberWithFallBackControlNumber);
            });
        public static readonly SuitCaseSearchSortBy ControlNumber = new SuitCaseSearchSortBy("controlnumber",
            "Control Number",
            true,
            true,
            2,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.OrderByDescending(x => x.ControlNumber);
                }

                return query.OrderBy(x => x.ControlNumber);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.ControlNumber);
                }

                return query.ThenBy(x => x.ControlNumber);
            });
        public static readonly SuitCaseSearchSortBy FileDate = new SuitCaseSearchSortBy("filedate",
            "File Date",
            true,
            true,
            3,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.OrderByDescending(x => x.DateFiledWithFallBackDateCreated_DateOnly);
                }

                return query.OrderBy(x => x.DateFiledWithFallBackDateCreated_DateOnly);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.DateFiledWithFallBackDateCreated_DateOnly);
                }

                return query.ThenBy(x => x.DateFiledWithFallBackDateCreated_DateOnly);
            });
        public static readonly SuitCaseSearchSortBy CreateDate = new SuitCaseSearchSortBy("createdate",
            "Create Date",
            true,
            false,
            4,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.OrderByDescending(x => x.CreateDate_DateOnly);
                }

                return query.OrderBy(x => x.CreateDate_DateOnly);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.CreateDate_DateOnly);
                }

                return query.ThenBy(x => x.CreateDate_DateOnly);
            });
        public static readonly SuitCaseSearchSortBy JudgmentDate = new SuitCaseSearchSortBy("judgmentdate",
            "Judgment Date",
            true,
            false,
            5,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.OrderByDescending(x => x.JudgmentDate);
                }

                return query.OrderBy(x => x.JudgmentDate);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.JudgmentDate);
                }

                return query.ThenBy(x => x.JudgmentDate);
            });
        public static readonly SuitCaseSearchSortBy CitationDate = new SuitCaseSearchSortBy("citationdate",
            "Citation Date",
            false,
            true,
            4,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.OrderByDescending(x => x.MinCitationDate);
                }

                return query.OrderBy(x => x.MinCitationDate);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.MinCitationDate);
                }

                return query.ThenBy(x => x.MinCitationDate);
            });

        private SuitCaseSearchSortBy(string key,
            string description,
            bool isCaseSearch,
            bool isCitationSearch,
            int displayOrderNumber,
            Func<AdvancedSuitCaseSearchQueryModel, IRavenQueryable<RavenSuitCase>, int, IRavenQueryable<RavenSuitCase>> orderBy,
            Func<AdvancedSuitCaseSearchQueryModel, IRavenQueryable<RavenSuitCase>, int, IRavenQueryable<RavenSuitCase>> thenBy)
        {
            Description = description;
            IsCaseSearch = isCaseSearch;
            IsCitationSearch = isCitationSearch;
            DisplayOrderNumber = displayOrderNumber;
            OrderBy = orderBy;
            ThenBy = thenBy;
            Add(key, this);
        }

        public string Description { get; }
        public bool IsCaseSearch { get; }
        public bool IsCitationSearch { get; }
        public int DisplayOrderNumber { get; }
        public Func<AdvancedSuitCaseSearchQueryModel, IRavenQueryable<RavenSuitCase>, int, IRavenQueryable<RavenSuitCase>> OrderBy { get; }
        public Func<AdvancedSuitCaseSearchQueryModel, IRavenQueryable<RavenSuitCase>, int, IRavenQueryable<RavenSuitCase>> ThenBy { get; }
    }
}