using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class PurgeDataloadAngular : RequestHandler<PurgeDataloadAngular.Request, DataloadVerifyModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public PurgeDataloadAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadVerifyModel Purge(string dataloadEventKey)
        {
            var notification = _mediator.Send(new PurgeDataload.Request(dataloadEventKey)).Result;
            return new DataloadVerifyModel
            {
                Alert = notification.Item2.IsValid ? Alert.Success(notification.Item2.Infos) : notification.Item2.ToAlert()
            };
        }

        protected override DataloadVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadVerifyModel
                {
                    Alert = alert
                };
            }
            var dataload = _mediator.TryGetDataload(request.DataloadEventKey);
            if (dataload is null)
            {
                return new DataloadVerifyModel
                {
                    Alert = Alert.Failure("'" + request.DataloadEventKey + "' is not a valid Dataload key.")
                };
            }

            return Purge(request.DataloadEventKey);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadVerifyModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]

            public string DataloadEventKey { get; set; } = "";
        }
    }
}