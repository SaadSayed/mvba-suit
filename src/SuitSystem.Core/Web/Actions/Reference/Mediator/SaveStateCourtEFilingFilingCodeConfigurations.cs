using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveStateCourtEFilingFilingCodeConfigurations : RequestHandler<SaveStateCourtEFilingFilingCodeConfigurations.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStateCourtEFilingFilingCodeConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Save(EFilingConfigurationModel source)
        {
            var notification = Notification.Empty;
            var county = _mediator.GetCounty(source.CountyId);
            foreach (var stateCourtId in source.StateCourtIds)
            {
                var stateCourt = _mediator.GetStateCourt(stateCourtId);
                _mediator.Send(new ClearStateCourtFilingCodeConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, stateCourt, county)).Wait();
                _mediator.Send(new ClearStateCourtFilingCodeConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, stateCourt, county)).Wait();
                if (!string.IsNullOrEmpty(stateCourt.EFileTexasSuitCaseType(county)?.Code))
                {
                    var eFileTexasSuitFilingCodeConfigurations = _mediator.Send(new GetEFileTexasSuitFilingCodeConfigurations.Request(source)).Result;
                    if (eFileTexasSuitFilingCodeConfigurations.Any())
                    {
                        eFileTexasSuitFilingCodeConfigurations.ForEach(x => x.County = county);
                        stateCourt.EFileTexasFilingCodeConfigurations.AddRange(eFileTexasSuitFilingCodeConfigurations);
                    }
                }

                if (!string.IsNullOrEmpty(stateCourt.EFileTexasTaxWarrantCaseType(county)?.Code))
                {
                    var eFileTexasTaxWarrantFilingCodeConfigurations = _mediator.Send(new GetEFileTexasTaxWarrantFilingCodeConfigurations.Request(source)).Result;
                    if (eFileTexasTaxWarrantFilingCodeConfigurations.Any())
                    {
                        eFileTexasTaxWarrantFilingCodeConfigurations.ForEach(x => x.County = county);
                        stateCourt.EFileTexasFilingCodeConfigurations.AddRange(eFileTexasTaxWarrantFilingCodeConfigurations);
                    }
                }

                var result = _mediator.SaveToSqlServer(stateCourt);
                if (!result.IsSuccess())
                {
                    notification.Add(result.ToNotification());
                }
            }

            return notification;
        }

        protected override Notification Handle(Request request)
        {
            return Save(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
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