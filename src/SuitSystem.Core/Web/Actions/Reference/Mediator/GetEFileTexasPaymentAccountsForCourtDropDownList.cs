using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasPaymentAccountsForCourtDropDownList : RequestHandler<GetEFileTexasPaymentAccountsForCourtDropDownList.Request, SemanticDropDownListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasPaymentAccountsForCourtDropDownList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once UnusedParameter.Local
        private SemanticDropDownListModel Get(string courtCode)
        {
            var paymentAccounts = _mediator.Send(new GetEFileTexasPaymentAccounts.Request()).Result;
            if (!paymentAccounts.Item2.IsValid)
            {
                paymentAccounts = new Tuple<IList<PaymentAccount>, Notification>(Array.Empty<PaymentAccount>(), paymentAccounts.Item2);
            }

            var ddl = new SemanticDropDownListModel
            {
                Values = paymentAccounts.Item1
                    .Where(x => x.IsAvailableAtAllLocations || (null != x.CourtIdentifier && null != courtCode && x.CourtIdentifier.Contains(courtCode)))
                    .Select(GetItem)
                    .OrderBy(x => x.Value)
                    .ToList()
            };

            var paymentAccountForThisCourt = courtCode is null ? null : _mediator.TryGetPaymentAccountForCourt(courtCode);
            if (!(paymentAccountForThisCourt is null))
            {
                var match = paymentAccounts.Item1.FirstOrDefault(x => x.Guid == paymentAccountForThisCourt.Guid);
                if (!(match is null))
                {
                    ddl.SelectedValue = GetItem(match);
                }
                else // we have a code configured but it doesn't appear to be valid anymore b/c it isn't in their list
                {
                    var invalidItem = new DropDownListItemModel(paymentAccountForThisCourt.Guid, "** invalid payment account **");
                    ddl.Values.Add(invalidItem);
                    ddl.SelectedValue = invalidItem;
                }
            }

            return ddl;
        }

        private static DropDownListItemModel GetItem(PaymentAccount x)
        {
            return new DropDownListItemModel(x.Guid, x.AccountName);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            return Get(request.CourtCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(string courtCode)
            {
                CourtCode = courtCode;
            }

            public string CourtCode { get; }
        }
    }
}