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
    public sealed class SaveStateCourtEFilingPartyConfigurations : RequestHandler<SaveStateCourtEFilingPartyConfigurations.Request, Notification>
    {
        public const string PastePartyConfigurationsMessage = "Successfully updated EFiling Party configurations for the Courts.";
        public const string SaveStateCourtsMessage = "Successfully updated EFiling configurations for the Courts";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStateCourtEFilingPartyConfigurations(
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
                _mediator.Send(new ClearStateCourtPartyConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, stateCourt, county)).Wait();
                _mediator.Send(new ClearStateCourtPartyConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, stateCourt, county)).Wait();
                if (!string.IsNullOrEmpty(stateCourt.EFileTexasSuitCaseType(county)?.Code))
                {
                    var eFileTexasSuitPartyTypeConfigurations = _mediator.Send(new GetEFileTexasSuitPartyTypeConfigurations.Request(source)).Result;
                    if (eFileTexasSuitPartyTypeConfigurations.Any())
                    {
                        eFileTexasSuitPartyTypeConfigurations.ForEach(x => x.County = county);
                        stateCourt.EFileTexasPartyTypeConfigurations.AddRange(eFileTexasSuitPartyTypeConfigurations);
                    }
                }

                if (!string.IsNullOrEmpty(stateCourt.EFileTexasTaxWarrantCaseType(county)?.Code))
                {
                    var eFileTexasTaxWarrantPartyTypeConfigurations = _mediator.Send(new GetEFileTexasTaxWarrantPartyTypeConfigurations.Request(source)).Result;
                    if (eFileTexasTaxWarrantPartyTypeConfigurations.Any())
                    {
                        eFileTexasTaxWarrantPartyTypeConfigurations.ForEach(x => x.County = county);
                        stateCourt.EFileTexasPartyTypeConfigurations.AddRange(eFileTexasTaxWarrantPartyTypeConfigurations);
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