using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    public interface IFogbugzNotifier
    {
        void Notify(string subject, string data);
    }

    [UsedImplicitly]
    public class FogbugzNotifier : IFogbugzNotifier
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public FogbugzNotifier(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public void Notify(string subject, string data)
        {
            if (!EnvironmentExtensions.IsProductionServer())
            {
                return;
            }

            "error-reported".TryGetBoolFromSessionStorage(true);

            var settings = _mediator.Send(new LoadEmailSettings.Request()).Result;
            if (!settings.Item2.IsValid)
            {
                return;
            }

            _mediator.Send(new SendEmail.Request(new[] { settings.Item1[0].to }, subject, _mediator.Send(new GetMachineNameLineForLog.Request()).Result + data, NotificationSeverity.Error, string.Empty)).Wait();
        }
    }
}