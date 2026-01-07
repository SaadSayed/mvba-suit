using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TexasCourtFiling.Domain.eFileTexas;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetEFileTexasPaymentAccountsListModel : RequestHandler<GetEFileTexasPaymentAccountsListModel.Request, ReactResponseListModel<ListItem>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetEFileTexasPaymentAccountsListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<ListItem> Handle(Request request)
        {
            var paymentAccounts = _mediator.Send(new GetEFileTexasPaymentAccounts.Request()).Result;
            if (!paymentAccounts.Item2.IsValid)
            {
                paymentAccounts = new Tuple<IList<PaymentAccount>, Notification>(Array.Empty<PaymentAccount>(), paymentAccounts.Item2);
            }
            var listItems = paymentAccounts.Item1
                .Select(x => new ListItem(x.Guid, x.AccountName))
                .OrderBy(x => x.DisplayText)
                .ToList();
            return new ReactResponseListModel<ListItem>(listItems, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<ListItem>>
        {
        }
    }
}