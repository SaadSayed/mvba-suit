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
    public sealed class SaveStateCourtEFilingFilingCodeConfiguration : RequestHandler<SaveStateCourtEFilingFilingCodeConfiguration.Request, Notification>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStateCourtEFilingFilingCodeConfiguration(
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
                var courtCode = otherStateCourt.EFileTexasCourt(county)?.Code;
                var filingCodeConfiguration = _mediator.Send(new GetEFileTexasFilingCodeConfiguration.Request(source.FilingType, source.FilingCodeConfiguration, courtCode, eFileTexasConfigurationType)).Result;
                if (filingCodeConfiguration is null)
                {
                    continue;
                }

                if (!(configuration is null))
                {
                    configuration.Code = filingCodeConfiguration.Code;
                    configuration.Name = filingCodeConfiguration.Name;
                    configuration.EFileTexasDocumentTypeCode = filingCodeConfiguration.EFileTexasDocumentTypeCode;
                    configuration.EFileTexasDocumentTypeName = filingCodeConfiguration.EFileTexasDocumentTypeName;
                    foreach (var componentConfiguration in configuration.EFileTexasFilingComponents)
                    {
                        _saveService.Delete<EFileTexasFilingComponentConfiguration>(componentConfiguration.Id);
                    }

                    configuration.EFileTexasFilingComponents.Clear();
                    var newComponentConfigurations = filingCodeConfiguration.EFileTexasFilingComponents.Select(x =>
                    {
                        x.EFileTexasFilingCodeConfiguration = configuration;
                        return x;
                    });
                    configuration.EFileTexasFilingComponents.AddRange(newComponentConfigurations);
                }
                else
                {
                    filingCodeConfiguration.County = county;
                    otherStateCourt.EFileTexasFilingCodeConfigurations.Add(filingCodeConfiguration);
                }

                var result = _mediator.SaveToSqlServer(otherStateCourt);
                if (!result.IsSuccess())
                {
                    notification.Add(result.ToNotification());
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
            public Request(int countyId, int? stateCourtId, string eFileTexasConfigurationType, string filingType, List<int> stateCourtIds, CodeWithTypeModel filingCodeConfiguration)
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
            public string EFileTexasConfigurationType { get; }
            public string FilingType { get; }
            public List<int> StateCourtIds { get; }
            public CodeWithTypeModel FilingCodeConfiguration { get; }
        }
    }
}