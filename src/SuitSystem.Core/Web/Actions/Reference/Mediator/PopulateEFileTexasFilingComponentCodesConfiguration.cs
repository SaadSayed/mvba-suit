using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateEFileTexasFilingComponentCodesConfiguration : RequestHandler<PopulateEFileTexasFilingComponentCodesConfiguration.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateEFileTexasFilingComponentCodesConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Populate(string courtCode, EFileTexasFilingCodeConfiguration eFileTexasFilingCodeConfiguration)
        {
            var componentCodes = _mediator.Send(new GetEFileTexasFilingComponentCodes.Request(courtCode, eFileTexasFilingCodeConfiguration.Code)).Result;
            if (!componentCodes.Item2.IsValid)
            {
                return;
            }

            foreach (var componentCode in componentCodes.Item1)
            {
                eFileTexasFilingCodeConfiguration.EFileTexasFilingComponents.Add(new EFileTexasFilingComponentConfiguration
                {
                    Code = componentCode.Code,
                    Name = componentCode.Name
                });
            }
        }

        protected override void Handle(Request request)
        {
            Populate(request.CourtCode, request.EFileTexasFilingCodeConfiguration);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(string courtCode, EFileTexasFilingCodeConfiguration eFileTexasFilingCodeConfiguration)
            {
                CourtCode = courtCode;
                EFileTexasFilingCodeConfiguration = eFileTexasFilingCodeConfiguration;
            }

            public string CourtCode { get; }
            public EFileTexasFilingCodeConfiguration EFileTexasFilingCodeConfiguration { get; }
        }
    }
}