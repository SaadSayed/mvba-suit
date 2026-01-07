using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadByKeyAngular : RequestHandler<GetDataloadByKeyAngular.Request, DataloadVerifyModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetDataloadByKeyAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        private static DataloadVerifyModel Convert(Core.Service.EnterpriseData.Dataload dataload)
        {
            var verifyModel = new DataloadVerifyModel
            {
                Log = dataload.VerifyLog?.ToList(),
                Status = dataload.Status
            };
            return verifyModel;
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

            var dataload = _mediator.Send(new GetDataloadByKey.Request(request.DataloadEventKey)).Result;
            if (dataload is null)
            {
                return new DataloadVerifyModel
                {
                    Alert = Alert.Failure("'" + request.DataloadEventKey + "' is not a valid dataload key")
                };
            }

            return Convert(dataload);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadVerifyModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string DataloadEventKey { get; set; } = "";
        }
    }
}