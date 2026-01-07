using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.YearTotalsReport;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateYearTotalsReportAngular : RequestHandler<GenerateYearTotalsReportAngular.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateYearTotalsReportAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateYearTotalsReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Jurisdiction jurisdiction, Request request)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            var isSubjurisdictionReportType = request.SelectedReportType == StatisticReportGranularityType.SubjurisdictionStatistics.Key;
            var yearTotalsReportRequest = new YearTotalsReportRequest
            {
                Jurisdiction = jurisdiction,
                DataloadKey = request.Dataload?.Key,
                SelectedSubjurisdictions = isSubjurisdictionReportType
                    ? GetSelectedSubjurisdictions(request, subjurisdictionCache)
                    : jurisdiction.ActiveSubjurisdictions
                        .Where(x => x.IsClient)
                        .ToArray(),
                InsolvencyFilterType = IncludeExcludeOnly.GetFor(request.Insolvent).OrDefault().EnumValue,
                OutputSubjurisdictions = isSubjurisdictionReportType,
                SelectedPropertyAccountTypes = request.PropertyAccountTypes.Where(x => x.Selected).Select(x => PropertyAccountType.GetFor(x.Key)).ToList()
            };
            var tempFilePath = _mediator.Send(new GenerateYearTotalsReport.Request(yearTotalsReportRequest)).Result;

            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, ReportOutputType.Docx.MimeType, Path.GetFileName(tempFilePath));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Year Totals Report")).Result;
        }

        private static Subjurisdiction[] GetSelectedSubjurisdictions(Request request, SubjurisdictionCache subjurisdictionCache)
        {
            if (request.SelectedSubjurisdictions is null)
            {
                return new Subjurisdiction[] { };
            }
            return request.SelectedSubjurisdictions
                .Select(x => subjurisdictionCache.Get(x.Id))
                .ToArray();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var jurisdiction = _mediator.GetJurisdiction(request.Jurisdiction.Id); // checked

            return Generate(jurisdiction, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public SelectedValueWithId Jurisdiction { get; set; } = new SelectedValueWithId();
            [TsNull, CanBeNull, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeId)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithId> SelectedSubjurisdictions { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(IncludeExcludeOnly))]
            public string Insolvent { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(PropertyAccountType))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithKeyAndSelected> PropertyAccountTypes { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNotNull, NotNull, ValidationType(typeof(StatisticReportGranularityType))]
            public string SelectedReportType { get; set; } = "";
            [TsNull, CanBeNull]
            public SelectedValueWithKey Dataload { get; set; } = new SelectedValueWithKey();
        }
    }
}