using System;

using MvbaCore;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Suit;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class HoldSearchSortBy : NamedConstant<HoldSearchSortBy>
    {
        [DefaultKey]
        public static readonly HoldSearchSortBy AccountNumber = new HoldSearchSortBy("accountnumber",
            "Account Number",
            1,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    var orderByDescending = query.OrderByDescending(x => x.AccountNumber);
                    return orderByDescending;
                }

                return query.OrderBy(x => x.AccountNumber);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.AccountNumber);
                }

                return query.ThenBy(x => x.AccountNumber);
            });

        public static readonly HoldSearchSortBy Hold = new HoldSearchSortBy("hold",
            "Hold",
            2,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    var orderByDescending = query.OrderByDescending(x => x.HoldKey);
                    return orderByDescending;
                }

                return query.OrderBy(x => x.HoldKey);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.HoldKey);
                }

                return query.ThenBy(x => x.HoldKey);
            });

        public static readonly HoldSearchSortBy User = new HoldSearchSortBy("user",
            "User",
            3,
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    var orderByDescending = query.OrderByDescending(x => x.HoldUser);
                    return orderByDescending;
                }

                return query.OrderBy(x => x.HoldUser);
            },
            (searchModel, query, index) =>
            {
                if (searchModel.OrderBy == OrderDirection.Descending.Key)
                {
                    return query.ThenByDescending(x => x.HoldUser);
                }

                return query.ThenBy(x => x.HoldUser);
            });

        private HoldSearchSortBy(string key,
            string description,
            int displayOrderNumber,
            Func<AccountsWithHoldsQueryModel, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>, int, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>> orderBy,
            Func<AccountsWithHoldsQueryModel, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>, int, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>> thenBy)
        {
            Description = description;
            DisplayOrderNumber = displayOrderNumber;
            OrderBy = orderBy;
            ThenBy = thenBy;
            Add(key, this);
        }

        public string Description { get; }
        public int DisplayOrderNumber { get; }
        public Func<AccountsWithHoldsQueryModel, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>, int, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>> OrderBy { get; }
        public Func<AccountsWithHoldsQueryModel, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>, int, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>> ThenBy { get; }
    }
}