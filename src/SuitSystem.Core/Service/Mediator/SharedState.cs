using System;
using System.Collections.Generic;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Service.Mediator
{
	public class SharedState
	{
		public int EnvelopeNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int PreviousId { get; set; }
		public string PreviousOwnerKey { get; set; }
		public DateTime CurrentDueDate { get; set; }
		public DateTime NextDueDate { get; set; }
		public DateTime ThirdDueDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public Jurisdiction Jurisdiction { get; set; }
		public RavenWorkOrder WorkOrder { get; set; }
		public IDictionary<string, MassMailLetterSummary> SubjurisdictionIdToLetterDetails { get; set; }
		public Dictionary<string, OwnerTotal> OwnerTotals { get; set; }
		public Dictionary<Tuple<string, string>, CalculatedAmounts> TotalDuesByAccountEnterpriseId { get; set; }
		public SubjurisdictionCache SubjurisdictionCache { get; set; }
		public Dictionary<string, List<SubjurisdictionTotal>> AccountSubjurisdictionTotalDues { get; set; }
		public bool IncludeTargetYearInAccountsFile { get; set; }
		public string TargetYear { get; set; }
		public IMediator Mediator { get; set; }
		public IDictionary<string, string> LetterNameByEnterprisePropertyAccountId { get; set; }
	}
}