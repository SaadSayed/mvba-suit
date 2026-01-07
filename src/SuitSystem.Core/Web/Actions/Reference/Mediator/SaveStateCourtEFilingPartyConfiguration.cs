using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveStateCourtEFilingPartyConfiguration : RequestHandler<SaveStateCourtEFilingPartyConfiguration.Request, Notification>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStateCourtEFilingPartyConfiguration(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private Notification Save(SelectedEFilingCodes source)
        {
            var notification = Notification.Empty;
            var county = _mediator.GetCounty(source.CountyId);
            StateCourt stateCourt = null;
            if (source.StateCourtId.HasValue)
            {
                stateCourt = _mediator.GetStateCourt(source.StateCourtId.Value);
            }

            var eFileTexasConfigurationType = EFileTexasConfigurationType.GetFor(source.EFileTexasConfigurationType);
            var filingType = EFileTexasFilingType.GetFor(source.FilingType);
            foreach (var otherStateCourtId in source.StateCourtIds)
            {
                var otherStateCourt = _mediator.GetStateCourt(otherStateCourtId);

                if (!(stateCourt is null) && otherStateCourt.EFileTexasCaseCategory(county)?.Name == stateCourt.EFileTexasCaseCategory(county)?.Name)
                {
                    var configuration = otherStateCourt.EFileTexasPartyTypeConfigurations.FirstOrDefault(x => x.County == county && x.FilingType == filingType && x.CaseType == eFileTexasConfigurationType && x.PartyType.Key == source.PartyConfiguration.Type);
                    var partyTypeConfiguration = _mediator.Send(new GetEFileTexasPartyTypeConfiguration.Request(source, eFileTexasConfigurationType)).Result;
                    if (!(configuration is null))
                    {
                        if (partyTypeConfiguration is null)
                        {
                            county.EFileTexasPartyTypeConfigurations.Remove(configuration);
                            otherStateCourt.EFileTexasPartyTypeConfigurations.Remove(configuration);
                            _repository.Delete(configuration);
                        }
                        else
                        {
                            configuration.Code = partyTypeConfiguration.Code;
                            configuration.Name = partyTypeConfiguration.Name;
                        }
                    }
                    else
                    {
                        if (!(partyTypeConfiguration is null))
                        {
                            partyTypeConfiguration.County = county;
                            otherStateCourt.EFileTexasPartyTypeConfigurations.Add(partyTypeConfiguration);
                        }
                    }

                    var result = _mediator.SaveToSqlServer(otherStateCourt);
                    if (!result.IsSuccess())
                    {
                        notification.Add(result.ToNotification());
                    }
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
            public Request([NotNull] SelectedEFilingCodes source)
            {
                Source = source;
            }

            [NotNull]
            public SelectedEFilingCodes Source { get; }
        }
    }
}