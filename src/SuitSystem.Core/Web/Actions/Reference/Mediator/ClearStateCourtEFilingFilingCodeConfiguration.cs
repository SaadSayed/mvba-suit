using System.Collections.Generic;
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
    public sealed class ClearStateCourtEFilingFilingCodeConfiguration : RequestHandler<ClearStateCourtEFilingFilingCodeConfiguration.Request, Notification>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ClearStateCourtEFilingFilingCodeConfiguration(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Notification Save(Request source)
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
                if (stateCourt is null || otherStateCourt.EFileTexasCaseCategory(county)?.Name != stateCourt.EFileTexasCaseCategory(county)?.Name)
                {
                    continue;
                }

                var configuration = otherStateCourt.EFileTexasFilingCodeConfigurations.FirstOrDefault(x => x.County == county && x.FilingType == filingType && x.CaseType == eFileTexasConfigurationType && x.LegalDocument.Id == source.FilingCodeConfiguration.LegalDocumentId);
                if (!(configuration is null) && configuration.Id == source.FilingCodeConfiguration.CodeId)
                {
                    otherStateCourt.EFileTexasFilingCodeConfigurations.Remove(configuration);
                    var result = _saveService.Delete<EFileTexasFilingCodeConfiguration>(configuration.Id);
                    if (result.IsSuccess())
                    {
                        var result2 = _mediator.SaveToSqlServer(otherStateCourt);
                        if (!result2.IsSuccess())
                        {
                            notification.Add(result2.ToNotification());
                        }
                    }
                }
            }

            return notification;
        }

        protected override Notification Handle(Request request)
        {
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(int countyId, int? stateCourtId, [NotNull]string eFileTexasConfigurationType, [CanBeNull]string filingType, [NotNull]IList<int> stateCourtIds, [NotNull]CodeWithTypeModel filingCodeConfiguration)
            {
                CountyId = countyId;
                StateCourtId = stateCourtId;
                EFileTexasConfigurationType = eFileTexasConfigurationType;
                FilingType = filingType;
                StateCourtIds = stateCourtIds;
                FilingCodeConfiguration = filingCodeConfiguration;
            }

            public int CountyId { get; }
            public int? StateCourtId { get; }
            [NotNull]
            public string EFileTexasConfigurationType { get; }
            [CanBeNull]
            public string FilingType { get; }
            [NotNull]
            public IList<int> StateCourtIds { get; }
            [NotNull]
            public CodeWithTypeModel FilingCodeConfiguration { get; }
        }
    }
}