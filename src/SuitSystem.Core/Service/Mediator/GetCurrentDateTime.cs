using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{

    [UsedImplicitly]
    public sealed class GetCurrentDateTime : RequestHandler<GetCurrentDateTime.Request, DateTime>
    {
	    [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<DateTime>
	    {
	    }

        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCurrentDateTime(
	        ISystemService systemService)
        {
            _systemService = systemService;
        }

	    protected override DateTime Handle(Request request)
        {
            return _systemService
				.CurrentDateTime;
        }
    }
    [UsedImplicitly]
    public sealed class GetCurrentDate : RequestHandler<GetCurrentDate.Request, DateTime>
    {
	    [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<DateTime>
	    {
	    }

        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCurrentDate(
	        ISystemService systemService)
        {
            _systemService = systemService;
        }

	    protected override DateTime Handle(Request request)
        {
            return nameof(GetCurrentDate)
	            .TryGetDateTimeFromSessionStorage(() => _systemService.CurrentDateTime);
        }
    }
}