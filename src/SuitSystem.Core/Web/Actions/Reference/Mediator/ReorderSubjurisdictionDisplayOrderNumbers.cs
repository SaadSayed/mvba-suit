using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ReorderSubjurisdictionDisplayOrderNumbers : RequestHandler<ReorderSubjurisdictionDisplayOrderNumbers.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReorderSubjurisdictionDisplayOrderNumbers(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reorder(string jurisdictionKey)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);

            var index = 1;
            foreach (var subj in jurisdiction.Subjurisdictions.Where(x => x.Active).OrderBy(x => x.DisplayOrderNumber))
            {
                subj.DisplayOrderNumber = index++;
                _mediator.SaveToSqlServer(subj);
            }

            foreach (var subj in jurisdiction.Subjurisdictions.Where(x => !x.Active).OrderBy(x => x.SubjurisdictionCode))
            {
                subj.DisplayOrderNumber = index++;
                _mediator.SaveToSqlServer(subj);
            }

            return Alert.Success("Re-ordered subjurisdiction display order numbers");
        }

        protected override Alert Handle(Request request)
        {
            return Reorder(request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            public string JurisdictionKey { get; }
        }
    }
}