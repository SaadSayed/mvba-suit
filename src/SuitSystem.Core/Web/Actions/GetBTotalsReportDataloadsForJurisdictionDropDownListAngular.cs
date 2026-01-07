using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.BTotalsReport;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetBTotalsReportDataloadsForJurisdictionDropDownListAngular : RequestHandler<GetBTotalsReportDataloadsForJurisdictionDropDownListAngular.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravendbRepository;

        [DebuggerStepThrough]
        public GetBTotalsReportDataloadsForJurisdictionDropDownListAngular(
            IRavenDbRepository ravendbRepository,
            IMediator mediator)
        {
            _ravendbRepository = ravendbRepository;
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static KeyValue GetItem(DataloadSummary x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.DataloadKey, x.DataloadFileDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_09_23_1976());
        }

        private DropDownListModel Get(string jurisdictionKey)
        {
            IList<BTotalsReportSearchIndex.BTotalsReportRow> dataloadKeys;
            using (var session = _ravendbRepository.OpenSessionForQuery)
            {
                var query = session.Query<BTotalsReport, BTotalsReportSearchIndex>()
                    .Where(x => x.JurisdictionKey == jurisdictionKey)
                    .ProjectInto<BTotalsReportSearchIndex.BTotalsReportRow>();
                dataloadKeys = session.GetAllFrom(query).ToList();
            }

            var dataloads = dataloadKeys
                .Select(x => _ravendbRepository.Get<DataloadSummary>(x.DataloadKey.ToFullyQualifiedRavenDbId<DataloadSummary>()))
                .Where(x => null != x)
                .OrderByDescending(x => x.DataloadFileDate)
                .ToList();

            var dropDownListModel = new DropDownListModel
            {
                Values = dataloads.Select(GetItem).ToList(),
                UseId = false
            };
            return dropDownListModel;
        }

        protected override DropDownListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DropDownListModel
                {
                    Alert = alert
                };
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked

            return Get(jurisdiction.Key);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
        }
    }
}