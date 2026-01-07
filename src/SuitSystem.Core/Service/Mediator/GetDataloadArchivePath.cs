using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetDataloadArchivePath : RequestHandler<GetDataloadArchivePath.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadArchivePath(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get()
        {
            var dataloadDirectory = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.Dataload.SuitSystemClientDataloadArchivePath);

            _mediator.Send(new CreateDirectory.Request(dataloadDirectory)).Wait();
            return dataloadDirectory;
        }

        protected override string Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
        }
    }
}