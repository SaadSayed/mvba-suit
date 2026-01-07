using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCountyEFilingPartyConfigurations : RequestHandler<SaveCountyEFilingPartyConfigurations.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCountyEFilingPartyConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(EFilingConfigurationModel source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            _mediator.Send(new ClearCountyFilingCodeConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, county)).Wait();
            _mediator.Send(new ClearCountyFilingCodeConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, county)).Wait();

            if (!string.IsNullOrEmpty(county.EFileTexasSuitCaseType.Code))
            {
                var newEFileTexasPartyTypeConfigurations = _mediator.Send(new GetEFileTexasSuitPartyTypeConfigurations.Request(source)).Result;
                if (newEFileTexasPartyTypeConfigurations.Any())
                {
                    county.EFileTexasPartyTypeConfigurations.AddRange(newEFileTexasPartyTypeConfigurations);
                }
            }

            if (!string.IsNullOrEmpty(county.EFileTexasTaxWarrantCaseType.Code))
            {
                var newEFileTexasPartyTypeConfigurations = _mediator.Send(new GetEFileTexasTaxWarrantPartyTypeConfigurations.Request(source)).Result;
                if (newEFileTexasPartyTypeConfigurations.Any())
                {
                    county.EFileTexasPartyTypeConfigurations.AddRange(newEFileTexasPartyTypeConfigurations);
                }
            }

            var alert = _mediator.SaveToSqlServer(county);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] EFilingConfigurationModel source)
            {
                Source = source;
            }

            [NotNull]
            public EFilingConfigurationModel Source { get; }
        }
    }
}