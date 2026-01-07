using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCountyEFilingFilingCodeConfiguration : RequestHandler<SaveCountyEFilingFilingCodeConfiguration.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCountyEFilingFilingCodeConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(Request source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            var eFileTexasConfigurationType = EFileTexasConfigurationType.GetFor(source.EFileTexasConfigurationType);
            var efileTexasFilingCodeConfiguration = county.EFileTexasFilingCodeConfigurations.FirstOrDefault(x => x.StateCourt is null && x.CaseType == eFileTexasConfigurationType && x.LegalDocument.Id == source.FilingCodeConfiguration.LegalDocumentId);
            if (!(efileTexasFilingCodeConfiguration is null))
            {
                county.EFileTexasFilingCodeConfigurations.Remove(efileTexasFilingCodeConfiguration);
            }

            efileTexasFilingCodeConfiguration = _mediator.Send(new GetEFileTexasFilingCodeConfiguration.Request(source.FilingType, source.FilingCodeConfiguration, county.EFileTexasCourt.Code, eFileTexasConfigurationType)).Result;
            if (!(efileTexasFilingCodeConfiguration is null))
            {
                county.EFileTexasFilingCodeConfigurations.Add(efileTexasFilingCodeConfiguration);
            }

            var alert = _mediator.SaveToSqlServer(county);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(int countyId, string eFileTexasConfigurationType, CodeWithTypeModel filingCodeConfiguration, string filingType)
            {
                CountyId = countyId;
                EFileTexasConfigurationType = eFileTexasConfigurationType;
                FilingCodeConfiguration = filingCodeConfiguration;
                FilingType = filingType;
            }

            public int CountyId { get; }
            public string EFileTexasConfigurationType { get; }
            public CodeWithTypeModel FilingCodeConfiguration { get; }
            public string FilingType { get; }

        }
    }
}