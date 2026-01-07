using System;
using System.Collections.Generic;
using System.Text;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Service.Mediator
{
	public class MassMailReportProcessState
	{
		public Jurisdiction Jurisdiction { get; set; }
		/// <summary>
		/// implies !(Request is null)
		/// </summary>
		public string OutputDirectory => Options is null ? null : Request.Options.OutputDirectory;
		public RavenWorkOrder WorkOrder { get; set; }
		/// <summary>
		/// implies !(WorkOrder is null)
		/// </summary>
		public DateTime? FirstMonthCalculationDate => WorkOrder is null ? (DateTime?)null : new DateTime(WorkOrder.CalculationYear, WorkOrder.CalculationMonth, 1);
		public DateTime FileNameDateTime { get; set; }
		public GenerateMassMailReportAsync.Request Request { get; set; }
		/// <summary>
		/// implies !(Request is null)
		/// </summary>
		public MassMailReportOptions Options => Request?.Options;
		public WorkOrderEvent WorkOrderEvent { get; set; }
		public SubstantialListQueryModel QueryModel { get; set; }
		public List<EnterprisePropertyAccount> Accounts { get; set; }
		public RavenBatch Batch { get; set; }
		public Dictionary<string, MassMailLetterSummary> SubjurisdictionKeyToLetterDetails { get; set; }
		public string AccountsFilePath { get; set; }
		public bool AccountsFileWritten => !(AccountsFilePath is null);
		public bool BatchLoaded { get; set; }
		public bool JurisdictionFileWritten { get; set; }
		public bool OptionsFileWritten => WorkOrderEvent?.OutputFilePath.IsNullOrEmpty(true) == false;
		public bool ZipFilesProcessed { get; set; }
		public StringBuilder Log { get; set; }
	}
}