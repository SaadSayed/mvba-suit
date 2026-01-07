using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Extensions
{
    [UsedImplicitly]
    public sealed class GetMachineNameLineForLog : RequestHandler<GetMachineNameLineForLog.Request, string>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetMachineNameLineForLog(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override string Handle(Request request)
        {
            return "Machine: " + Environment.MachineName + " " + _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) + Environment.NewLine;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
        }
    }
}