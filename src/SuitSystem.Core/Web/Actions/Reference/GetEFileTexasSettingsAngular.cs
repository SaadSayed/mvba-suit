using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEFileTexasSettingsAngular : RequestHandler<GetEFileTexasSettingsAngular.Request, EFileTexasSettingsAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasSettingsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasSettingsAngularModel Edit()
        {
            var settings = _mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();

            var paymentAccounts = _mediator.Send(new GetEFileTexasPaymentAccounts.Request()).Result;
            if (!paymentAccounts.Item2.IsValid)
            {
                paymentAccounts = new Tuple<IList<PaymentAccount>, Notification>(Array.Empty<PaymentAccount>(), paymentAccounts.Item2);
            }

            var eFileTexasSettingsModel = new EFileTexasSettingsAngularModel
            {
                Id = settings.Id,
                PaymentAccountInfo = new DropDownListModel
                {
                    Values = paymentAccounts.Item1.Select(x => new KeyValue(x.Guid, x.AccountName)).OrderBy(x => x.Value).ToList()
                },
                EFilingApi = new DropDownListModel
                {
                    Values = EFilingApi.GetAll().Select(x=>new KeyValue(x.Key, x.Description)).ToList(),
                    SelectedValue = new KeyValue(settings.EFilingApi.OrDefault().Key, settings.EFilingApi.OrDefault().Description)
                }
            };
            eFileTexasSettingsModel.PaymentAccountInfo.SelectedValue = eFileTexasSettingsModel.PaymentAccountInfo.Values.FirstOrDefault(x => x.Key == settings.PaymentAccountGuid) ?? new KeyValue();

            return eFileTexasSettingsModel;
        }

        protected override EFileTexasSettingsAngularModel Handle(Request request)
        {
            return Edit();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasSettingsAngularModel>
        {
        }
    }
}