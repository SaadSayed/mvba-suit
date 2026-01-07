using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateSummaryReportAngular : RequestHandler<GenerateSummaryReportAngular.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateSummaryReportAngular);
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSummaryReportAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Generate(Request request)
        {
            var jurisdictionKeys = request.Jurisdiction.SelectedValues.Select(x => x.Key).ToList();
            IReadOnlyList<Jurisdiction> jurisdictions = new List<Jurisdiction>();
            if (jurisdictionKeys.Any())
            {
                jurisdictions = _repository.GetAll(new GetMultipleDomainEntitiesByKey<Jurisdiction>(jurisdictionKeys)); // close the data reader as soon as possible
            }

            DateTime? eventDateFrom = null;
            if (!string.IsNullOrEmpty(request.EventDateFrom))
            {
                var (date, _) = request.EventDateFrom.TryGetDateOrAlert("Event Date From"); // checked
                eventDateFrom = date;
            }

            DateTime? eventDateTo = null;
            if (!string.IsNullOrEmpty(request.EventDateTo))
            {
                var (date, _) = request.EventDateTo.TryGetDateOrAlert("Event Date To"); // checked
                eventDateTo = date;

                if (eventDateFrom > eventDateTo)
                {
                    return Alert.Failure("Event Date From cannot be after Event Date To");
                }
            }
            var tempFilePath = _mediator.Send(new EnqueueGenerateSummaryReportRequestAndWait.Request(eventDateFrom, eventDateTo, jurisdictions.Select(x => x.Id).ToList())).Result;

            var downloadFileName = GetDownloadFileName(jurisdictions);
            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, ReportOutputType.Docx.MimeType, downloadFileName);
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Summary Report")).Result;
        }

        private string GetDownloadFileName(IReadOnlyCollection<Jurisdiction> jurisdictions)
        {
            var downloadNamePrefix = jurisdictions.Count == 1
                ? jurisdictions.First().ContractSortName
                : "Multiple Jurisdiction";
            var downloadName = _mediator.Send(new GetValidFileName.Request(downloadNamePrefix + " Summary Report ", "docx")).Result;

            return downloadName;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string EventDateFrom { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string EventDateTo { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public MultiSelectRequestModelHavingSelectedValuesWithKey Jurisdiction { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        }
    }
}