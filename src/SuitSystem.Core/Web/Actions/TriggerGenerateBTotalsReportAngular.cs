using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class TriggerGenerateBTotalsReportAngular : RequestHandler<TriggerGenerateBTotalsReportAngular.Request, Alert>
    {
        public const string SessionKey = nameof(TriggerGenerateBTotalsReportAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TriggerGenerateBTotalsReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Jurisdiction jurisdiction,
            StatisticReportGranularityType selectedReportType,
            IList<SelectedValueWithKey> requestSelectedSubjurisdictions,
            ReportOutputType reportOutputType,
            IReadOnlyList<PropertyAccountType> propertyAccountTypes,
            string dataloadKey)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            var isSubjurisdictionReportType = selectedReportType == StatisticReportGranularityType.SubjurisdictionStatistics;
            var selectedSubjurisdictions = isSubjurisdictionReportType
                ? requestSelectedSubjurisdictions
                    .Select(x => subjurisdictionCache.TryGet(x.Key))
                    .Where(x => !(x is null))
                    .Where(x => x.IsClient)
                    .ToArray()
                : jurisdiction.ActiveSubjurisdictions
                    .Where(x => x.IsClient)
                    .ToArray();
            var bTotalsBucketsByPriority = jurisdiction.BTotalPriorities
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => x.BTotalsBucketType)
                .ToArray();
            var bTotalsReportRequest = new Core.Service.BTotalsReport.GenerateBTotalsReport.Request(
                bTotalsBucketsByPriority,
                jurisdiction,
                isSubjurisdictionReportType,
                selectedSubjurisdictions,
                reportOutputType,
                propertyAccountTypes,
                dataloadKey: dataloadKey
            );
            var tempFilePath = _mediator.Send(bTotalsReportRequest).Result;
            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, reportOutputType.MimeType, Path.GetFileName(tempFilePath));

            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "BTotals Report")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var jurisdiction = _mediator.GetJurisdiction(request.Jurisdiction.Id); // checked

            var selectedReportType = StatisticReportGranularityType.GetFor(request.SelectedReportType);
            var reportDownloadType = request.ReportDownloadType is null ? ReportOutputType.GetDefault() : ReportOutputType.GetFor(request.ReportDownloadType);
            var propertyAccountTypes = request.PropertyAccountTypes
                .Where(x => x.Selected)
                .Select(x => PropertyAccountType.GetFor(x.Key))
                .ToList();
            var dataloadKey = request.Dataload?.Key;
            return Generate(jurisdiction, selectedReportType, request.SelectedSubjurisdictions, reportDownloadType, propertyAccountTypes, dataloadKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public SelectedValueWithId Jurisdiction { get; set; } = new SelectedValueWithId();
            [TsNotNull, NotNull, ValidationType(typeof(StatisticReportGranularityType))]
            public string SelectedReportType { get; set; } = "";
            public IList<SelectedValueWithKey> SelectedSubjurisdictions { get; set; } = new List<SelectedValueWithKey>();
            [TsNull, CanBeNull, ValidationType(typeof(ReportOutputType))]
            public string ReportDownloadType { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(PropertyAccountType))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithKeyAndSelected> PropertyAccountTypes { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNull, CanBeNull]
            public SelectedValueWithKey Dataload { get; set; }
        }
    }
}