using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAccountHoldInfo : RequestHandler<ConvertToAccountHoldInfo.Request, AccountHoldInfo>
    {
        public const string UnknownUserName = "unknown";
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ConvertToAccountHoldInfo(IMediator mediator)
        {
            _mediator = mediator;
        }

        private AccountHoldInfo Convert(HoldReportIndex.HoldReportSearchFields searchResult, UserCache userLookup)
        {
            User user = null;
            if (!(searchResult.HoldUser is null))
            {
                user = userLookup.TryGet(searchResult.HoldUser);
            }

            // ReSharper disable UseObjectOrCollectionInitializer
            var info = new AccountHoldInfo();
            info.EnterprisePropertyAccountId = searchResult.EnterprisePropertyAccountId;
            info.AccountNumber = searchResult.AccountNumber;
            info.BaseTax = searchResult.BaseTax;
            info.YearsDue = searchResult.YearsDue.ToArray().GroupNumbersAsText();
            info.JurisdictionKey = searchResult.JurisdictionKey;
            info.HoldUser = user is null ? UnknownUserName : (user.FirstName + " " + user.LastName).Trim();
            info.HoldDateStr = searchResult.HoldDate.DisplayAs_09_23_1976();
            info.HoldDescription = _mediator.TryGetHold(searchResult.HoldKey)?.Name;
            info.HoldKey = searchResult.HoldKey;
            // ReSharper restore UseObjectOrCollectionInitializer
            return info;
        }

        protected override AccountHoldInfo Handle(Request request)
        {
            return Convert(request.SearchResult, request.UserCache);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<AccountHoldInfo>
        {
            public Request(HoldReportIndex.HoldReportSearchFields searchResult, UserCache userCache)
            {
                SearchResult = searchResult;
                UserCache = userCache;
            }

            public HoldReportIndex.HoldReportSearchFields SearchResult { get; }
            public UserCache UserCache { get; }
        }
    }
}