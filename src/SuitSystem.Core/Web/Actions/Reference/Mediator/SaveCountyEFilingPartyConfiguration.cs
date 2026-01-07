using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCountyEFilingPartyConfiguration : RequestHandler<SaveCountyEFilingPartyConfiguration.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCountyEFilingPartyConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(SelectedEFilingCodes source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            var eFileTexasConfigurationType = EFileTexasConfigurationType.GetFor(source.EFileTexasConfigurationType);
            var eFileTexasPartyTypeConfiguration = county.EFileTexasPartyTypeConfigurations.FirstOrDefault(x => x.StateCourt is null && x.CaseType == eFileTexasConfigurationType && x.PartyType.Key == source.PartyConfiguration.Type);
            if (!(eFileTexasPartyTypeConfiguration is null))
            {
                county.EFileTexasPartyTypeConfigurations.Remove(eFileTexasPartyTypeConfiguration);
            }

            eFileTexasPartyTypeConfiguration = _mediator.Send(new GetEFileTexasPartyTypeConfiguration.Request(source, eFileTexasConfigurationType)).Result;
            if (eFileTexasPartyTypeConfiguration is null)
            {
                return Alert.Failure($"Could not find matching PartyType for type '{source.PartyConfiguration.Type}' with code '{source.PartyConfiguration.Code?.Key}'");
            }

            county.EFileTexasPartyTypeConfigurations.Add(eFileTexasPartyTypeConfiguration);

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
            public Request([NotNull] SelectedEFilingCodes source)
            {
                Source = source;
            }

            [NotNull]
            public SelectedEFilingCodes Source { get; }
        }
    }
}