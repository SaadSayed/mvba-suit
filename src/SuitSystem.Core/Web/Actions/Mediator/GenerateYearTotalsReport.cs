using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.YearTotalsReport;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{

    [UsedImplicitly]
    public sealed class GenerateYearTotalsReport : RequestHandler<GenerateYearTotalsReport.Request, string>
    {

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateYearTotalsReport(
            IMediator mediator)
        {
            _mediator = mediator;
        }
        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
        {
	        public Request(YearTotalsReportRequest yearTotalsReportRequest)
	        {
		        YearTotalsReportRequest = yearTotalsReportRequest;
	        }

	        public YearTotalsReportRequest YearTotalsReportRequest { get; }
        }

	    protected override string Handle(Request request)
        {
            var yearTotalsReportRequest = request.YearTotalsReportRequest;

            var yearTotalClients = _mediator.GetYearTotalsReportData(yearTotalsReportRequest);
            var yearTotalsFormData = Convert(yearTotalsReportRequest);
            var yearTotalsTemplateData = ConvertToYearTotalsTemplateData(yearTotalClients, yearTotalsFormData);

            return GenerateTemplate(yearTotalsTemplateData, yearTotalsFormData, _mediator.CurrentUser());
        }

        private YearTotalsFormData Convert(YearTotalsReportRequest yearTotalsReportRequest)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var dataload = yearTotalsReportRequest.DataloadKey is null 
	            ? null 
	            : _mediator.TryGetDataload(yearTotalsReportRequest.DataloadKey);
            var dataloadFileDate = dataload?.FileDate ?? yearTotalsReportRequest.Jurisdiction.DataLoadFileDate;
            return new YearTotalsFormData
            {
                CreateDate = currentDateTime,
                CalculationMonth = currentDateTime,
                ClientName = yearTotalsReportRequest.Jurisdiction.JurisdictionCode + ": " + yearTotalsReportRequest.Jurisdiction.GetContractSortNameWithOfflineStatus(),
                CreatedBy = _mediator.CurrentUser(),
                SelectedSubjurisdictions = yearTotalsReportRequest.Jurisdiction.ActiveSubjurisdictions
                    .Where(x => yearTotalsReportRequest.SelectedSubjurisdictions.Contains(x))
                    .Where(x => x.IsClient)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x => x.SubjurisdictionCode + ": " + x.ContractSortName)
                    .ToList(),
                InsolventType = IncludeExcludeOnly.GetFor(yearTotalsReportRequest.InsolvencyFilterType).Description,
                DataLoadFileDate = dataloadFileDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC(),
				SelectedPropertyAccountTypes = yearTotalsReportRequest.SelectedPropertyAccountTypes.Select(x=>x.Description).ToArray().CombineAsEnglishSentence()
            };
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private string GenerateTemplate(YearTotalsTemplateData yearTotalsTemplateData, YearTotalsFormData yearTotalsFormData, User user)
        {
            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, yearTotalsFormData.ClientName.Replace(": ", ".") + "." + yearTotalsFormData.CreateDate.ToString("yyyyMMdd.HHmmss") + ".Year Totals.docx");

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(yearTotalsTemplateData, ReportType.YearTotals.TemplateClassName, "Year Totals", outputFileName, user, true)).Result;
            if (!notification.IsValid)
            {
                throw new Exception(notification.ToString());
            }

            return outputFileName;
        }

        private YearTotalsTemplateData ConvertToYearTotalsTemplateData(IEnumerable<YearTotalClient> source, YearTotalsFormData formData)
        {
	        var templateData = new YearTotalsTemplateData
	        {
		        ClientName = formData.ClientName,
		        CompanyName = SystemDefaults.CompanyName,
		        CurrentDate = _mediator.CurrentDateTime(),
		        CalculationMonth = formData.CalculationMonth.ToString("MM/yyyy"),
		        PageData = _mediator.Send(new ConvertToYearTotalsPageDataList.Request(source)).Result,
		        SelectedSubjurisdictions = formData.SelectedSubjurisdictions,
		        InsolventType = formData.InsolventType,
		        DataLoadFileDate = formData.DataLoadFileDate?.ToString("d") ?? "Unknown",
		        SelectedPropertyAccountTypes = formData.SelectedPropertyAccountTypes
	        };
	        return templateData;
        }
	}
}