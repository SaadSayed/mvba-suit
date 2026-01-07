using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TexasCourtFiling.Domain.eFileTexas;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEFileTexasSettingsReact : RequestHandler<GetEFileTexasSettingsReact.Request, ReactResponseModel<EFileTexasSettingsReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasSettingsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasSettingsReactModel Get()
        {
            var settings = _mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();

            var paymentAccounts = _mediator.Send(new GetEFileTexasPaymentAccounts.Request()).Result;
            if (!paymentAccounts.Item2.IsValid)
            {
                paymentAccounts = new Tuple<IList<PaymentAccount>, Notification>(Array.Empty<PaymentAccount>(), paymentAccounts.Item2);
            }

            var paymentAccount = paymentAccounts.Item1.FirstOrDefault(x => x.Guid == settings.PaymentAccountGuid);
            var eFileTexasSettingsModel = new EFileTexasSettingsReactModel
            {
                Id = settings.Id.ToString(),
                PaymentAccountInfo = new KeyAndDescriptionReactModel(paymentAccount),
                EFilingApi = new KeyAndDescriptionReactModel(settings.EFilingApi.OrDefault())
            };

            return eFileTexasSettingsModel;
        }

        protected override ReactResponseModel<EFileTexasSettingsReactModel> Handle(Request request)
        {
            return new ReactResponseModel<EFileTexasSettingsReactModel>(Get(), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<EFileTexasSettingsReactModel>>
        {
        }
    }
}