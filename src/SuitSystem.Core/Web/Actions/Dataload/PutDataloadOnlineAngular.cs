using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class PutDataloadOnlineAngular : RequestHandler<PutDataloadOnlineAngular.Request, DataloadVerifyModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public PutDataloadOnlineAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadVerifyModel Get(string dataloadEventKey)
        {
            var result = _mediator.Send(new PutDataloadOnline.Request(dataloadEventKey)).Result;
            return new DataloadVerifyModel
            {
                Alert = result.Item2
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
            return Get(request.DataloadEventKey);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadVerifyModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]

            public string DataloadEventKey { get; set; } = "";
        }
    }
}