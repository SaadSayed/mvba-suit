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
    public sealed class SaveCountyEFilingFilingCodeConfigurations : RequestHandler<SaveCountyEFilingFilingCodeConfigurations.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCountyEFilingFilingCodeConfigurations(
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
                var eFileTexasSuitFilingCodeConfigurations = _mediator.Send(new GetEFileTexasSuitFilingCodeConfigurations.Request(source)).Result;
                if (eFileTexasSuitFilingCodeConfigurations.Any())
                {
                    county.EFileTexasFilingCodeConfigurations.AddRange(eFileTexasSuitFilingCodeConfigurations);
                }
            }

            if (!string.IsNullOrEmpty(county.EFileTexasTaxWarrantCaseType.Code))
            {
                var newEFileTexasFilingCodeConfigurations = _mediator.Send(new GetEFileTexasTaxWarrantFilingCodeConfigurations.Request(source)).Result;
                if (newEFileTexasFilingCodeConfigurations.Any())
                {
                    county.EFileTexasFilingCodeConfigurations.AddRange(newEFileTexasFilingCodeConfigurations);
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