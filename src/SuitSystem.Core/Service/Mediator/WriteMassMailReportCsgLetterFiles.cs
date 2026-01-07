using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class WriteMassMailReportCsgLetterFiles : RequestHandler<WriteMassMailReportCsgLetterFiles.Request, Notification>
	{
		private const int AccountsPerLetterFile = 5000;
		private readonly IDocumentGenerationMessageHandler _documentGenerationMessageHandler;

		[System.Diagnostics.DebuggerStepThrough]
		public WriteMassMailReportCsgLetterFiles(
			IDocumentGenerationMessageHandler documentGenerationMessageHandler)
		{
			_documentGenerationMessageHandler = documentGenerationMessageHandler;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public Request(DateTime firstMonthCalculationDate, Jurisdiction jurisdiction, string directory, RavenWorkOrder workOrder, List<EnterprisePropertyAccount> accounts, DateTime fileNameDateTime, Dictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails)
			{
				FirstMonthCalculationDate = firstMonthCalculationDate;
				Jurisdiction = jurisdiction;
				Directory = directory;
				WorkOrder = workOrder;
				Accounts = accounts;
				FileNameDateTime = fileNameDateTime;
				SubjurisdictionKeyToLetterDetails = subjurisdictionKeyToLetterDetails;
			}

			public string Directory { get; }
			public RavenWorkOrder WorkOrder { get; }
			public List<EnterprisePropertyAccount> Accounts { get; }
			public DateTime FileNameDateTime { get; }
			public Dictionary<string, MassMailLetterSummary> SubjurisdictionKeyToLetterDetails { get; }
			public Jurisdiction Jurisdiction { get; }
			public DateTime FirstMonthCalculationDate { get; }
		}

		protected override Notification Handle(Request request)
		{
			try
			{
				var currentDueDate = request.FirstMonthCalculationDate;
				var nextDueDate = currentDueDate.AddMonths(1);
				var thirdDueDate = nextDueDate.AddMonths(1);

				var fileNameFormatString = "MassMail_" + request.Jurisdiction.JurisdictionCode + "_" + request.FileNameDateTime.DisplayAs_19760923_UNDERSCORE_211532() + "__Letters_{0}_to_{1}.CSG.docx";
				var groupNumber = 0;
				var usedAccountIds = request.SubjurisdictionKeyToLetterDetails.Values.SelectMany(x => x.EnterprisePropertyAccountIds).ToHashSet();
				var usedAccounts = request.Accounts.Where(x=>usedAccountIds.Contains(x.EnterprisePropertyAccountId)).ToList();
				var lastGroup = usedAccounts.Count / AccountsPerLetterFile;

				foreach (var group in usedAccounts.OrderBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).InSetsOf(AccountsPerLetterFile))
				{
					var filePath = Path.Combine(request.Directory, string.Format(fileNameFormatString, GetStartRange(groupNumber).ToString("000000"), GetEndRange(usedAccounts, groupNumber, lastGroup).ToString("000000")));
					var templateData = new MassMailLetterReportTemplateData
					{
						OutputPath = filePath,
						TemplateClassName = "MassMailLetterReport",
						TemplateDllPath = "MassMailLetterReport.dll",
						Client = request.Jurisdiction.ContractLongName,
						LetterDate = request.WorkOrder.LetterDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString(),
						HaveLetterDate = request.WorkOrder.LetterDate.HasValue,
						CutoffDate = request.WorkOrder.CutOffDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString(),
						HaveCutoffDate = request.WorkOrder.CutOffDate.HasValue,
						CalcMonthYear1 = currentDueDate.ToString("MM/yyyy"),
						CalcMonthYear2 = nextDueDate.ToString("MM/yyyy"),
						CalcMonthYear3 = thirdDueDate.ToString("MM/yyyy"),
						NumberOfMonths = request.WorkOrder.NumberOfMonths,
						Accounts = group.Select(ConvertToLetterDetails).ToList()
					};

					groupNumber += 1;
					_documentGenerationMessageHandler.GenerateDocument(templateData);
				}
			}
			catch (Exception exception)
			{
				return Notification.ErrorFor("Error generating letter files - " + exception.Message);
			}
			return Notification.Empty;
		}

		private static MassMailLetterReportAccountDetails ConvertToLetterDetails(EnterprisePropertyAccount row)
		{
			return new MassMailLetterReportAccountDetails
			{
				Name = row.OwnerName,
				Address = row.OwnerAddress?.FormatUsingSeparator(Environment.NewLine),
				AccountNumber = row.AccountNumber,
				YearsDue = row.YearsDue.GroupNumbersAsText(),
				TotalDue1 = row.CurrentTotalDue,
				TotalDue2 = row.NextTotalDue,
				TotalDue3 = row.ThirdTotalDue,
				PropertyDescription = row.LegalDescription
			};
		}

		private static int GetEndRange(IReadOnlyCollection<EnterprisePropertyAccount> accounts, int groupNumber, int lastGroup)
		{
			return groupNumber == lastGroup ? accounts.Count : (1 + groupNumber) * AccountsPerLetterFile;
		}

		private static int GetStartRange(int groupNumber)
		{
			return 1 + groupNumber * AccountsPerLetterFile;
		}
	}
}