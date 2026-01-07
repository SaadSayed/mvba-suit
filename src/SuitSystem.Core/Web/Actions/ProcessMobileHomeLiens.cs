using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ProcessMobileHomeLiens : RequestHandler<ProcessMobileHomeLiens.Request, ProcessMobileHomeLiensModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ProcessMobileHomeLiens(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ProcessMobileHomeLiensModel Process()
        {
            var mobileHomeLienDataDir = _mediator.Send(new GetMobileHomeLienDataDirectory.Request()).Result;
            var files = _mediator.Send(new GetFileList.Request(mobileHomeLienDataDir, "*.csv")).Result.Where(x => !x.Contains("Response")).ToList();
            var result = new ProcessMobileHomeLiensModel
            {
                Alert = Alert.Success("Done.")
            };
            if (!files.Any())
            {
                result.Alert = Alert.Failure("There are no CSV files in " + mobileHomeLienDataDir);
                return result;
            }

            foreach (var file in files)
            {
                _mediator.Send(new ProcessTdhcaMobileHomeLiens.Request(file)).Wait();
            }

            return result;
        }

        protected override ProcessMobileHomeLiensModel Handle(Request request)
        {
            return Process();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ProcessMobileHomeLiensModel>
        {
        }
    }
}