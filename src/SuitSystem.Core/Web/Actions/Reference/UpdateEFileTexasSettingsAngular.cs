using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateEFileTexasSettingsAngular : RequestHandler<UpdateEFileTexasSettingsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEFileTexasSettingsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(EFilingApi efilingApi, string guid)
        {
            var settings = _mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();
            settings.EFilingApi = efilingApi;
            settings.PaymentAccountGuid = guid;
            var notification = _mediator.SaveToSqlServer(settings);
            var alert = notification.BuildAlert<EFileTexasSettings>(Operation.Save);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var efilingApi = EFilingApi.GetFor(request.EFilingApi.SelectedValue?.Key);
            if (efilingApi is null)
            {
                return Alert.Failure("Please select an EFiling API.");
            }
            var guid = request.PaymentAccountInfo.SelectedValue?.Key;
            if (guid is null)
            {
                return Alert.Failure("Please select a payment account.");
            }
            return Update(efilingApi, guid);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PaymentAccountInfo { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull, NotNull, ValidationType(typeof(EFilingApi))]
            public DropDownListRequestModelHavingSelectedValueWithKey EFilingApi { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
        }
    }
}