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
    public sealed class UpdateEFileTexasSettingsReact : RequestHandler<UpdateEFileTexasSettingsReact.Request, ReactResponseModel<EFileTexasSettingsReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEFileTexasSettingsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<EFileTexasSettingsReactModel> Update(EFilingApi efilingApi, string guid)
        {
            var settings = _mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();
            settings.EFilingApi = efilingApi;
            settings.PaymentAccountGuid = guid;
            var notification = _mediator.SaveToSqlServer(settings);
            var alert = notification.BuildAlert<EFileTexasSettings>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<EFileTexasSettingsReactModel>(null, alert);
            }
            return _mediator.Send(new GetEFileTexasSettingsReact.Request()).Result;
        }

        protected override ReactResponseModel<EFileTexasSettingsReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<EFileTexasSettingsReactModel>(null, alert);
            }
            var efilingApi = EFilingApi.GetFor(request.EFilingApiKey);
            if (efilingApi is null)
            {
                return new ReactResponseModel<EFileTexasSettingsReactModel>(null, Alert.Failure("Please select an EFiling API."));
            }
            var guid = request.PaymentAccountInfoKey;
            return Update(efilingApi, guid);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<EFileTexasSettingsReactModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string PaymentAccountInfoKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(EFilingApi))]
            public string EFilingApiKey { get; set; } = "";
        }
    }
}