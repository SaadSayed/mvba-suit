using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSettingAngular : RequestHandler<GetSettingAngular.Request, SettingModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSettingAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SettingModel Get(Setting setting)
        {
            return _mediator.Send(new ConvertToSettingModel.Request(setting)).Result;
        }

        protected override SettingModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SettingModel
                {
                    Alert = alert
                };
            }

            var setting = _mediator.GetSetting(request.SettingId); // checked

            return Get(setting);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingModel>
        {
            public Request([NotNull] string settingId)
            {
                SettingId = settingId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string SettingId { get; }
        }
    }
}