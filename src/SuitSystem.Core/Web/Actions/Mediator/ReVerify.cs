using System.Diagnostics;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ReVerify : RequestHandler<ReVerify.Request, DataloadPreVerifyModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ReVerify(IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadPreVerifyModel Verify(string fileName)
        {
            var result = _mediator.Send(new VerifyDataload.Request(fileName, ignoreCache:true)).Result;
            var jurisdiction = _mediator.GetJurisdiction(result.JurisdictionId);
            result.Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(jurisdiction)).Result;
            result.PrimaryOrSecondary = _mediator.Send(new GetOrderTypesDropDownList.Request(OrderType.Primary)).Result;
            return result;
        }

        protected override DataloadPreVerifyModel Handle(Request request)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadPreVerifyModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }

            return Verify(request.FileName);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPreVerifyModel>
        {
            public Request(string fileName)
            {
                FileName = fileName;
            }

            public string FileName { get; }
        }
    }
}