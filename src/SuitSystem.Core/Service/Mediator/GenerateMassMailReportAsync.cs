using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
	public sealed class GenerateMassMailReportAsync : RequestHandler<GenerateMassMailReportAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;
		private readonly IRavenDbSaveService _ravenDbSaveService;
		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GenerateMassMailReportAsync(
			IMediator mediator,
			IRavenDbSaveService ravenDbSaveService,
			ICachingRepository cachingRepository)
		{
			_mediator = mediator;
			_ravenDbSaveService = ravenDbSaveService;
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.GenerateMassMailReportAsync;
            public Request(DateTime currentDateTime, string workOrderNumber, MassMailReportOptions options, bool debug=false)
			{
				CurrentDateTime = currentDateTime;
				WorkOrderNumber = workOrderNumber;
				Options = options;
				Debug = debug;
			}

			public DateTime CurrentDateTime { get; }
			public string WorkOrderNumber { get; }
			public MassMailReportOptions Options { get; }
			public bool Debug {get; }
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			var state = new MassMailReportProcessState
			{
				Request = request,
				FileNameDateTime = _mediator.CurrentDateTime(),
				Log = request.Debug || request.Options.RunType == MassMailRunType.Test.Key ? new StringBuilder() : null
			};
			var notification = new Process<MassMailReportProcessState>(
				LoadJurisdiction(),
				LoadRavenWorkOrder(),
				LoadBatch(),
				BuildQueryModel(),
				GetAccountsFromRavenDb(),
				CreateWorkOrderMassMailEvent(),
                WriteMassMailReportCsgAccountsFile(),
                WriteMassMailReportRenkimAccountsFile(),
                WriteMassMailReportRenkimIncludeSpanishAccountsFile(),
				AddTotalsToWorkOrderEvent(),
				WriteMassMailReportOptionsFile(),
				WriteMassMailReportCsgJurisdictionFile(),
				WriteMassMailReportCsgLetterFiles(),
				CreateZipFilesCsg(),
                CreateZipFilesRenkim(),
                CreateZipFilesRenkimIncludeSpanish(),
                WriteLogFile()
			).Execute(state);
			
			SetWorkOrderEventStatus(state.WorkOrder, state.WorkOrderEvent, notification);

			var result = new Notification<ResultType> { Item = ResultType.Processed };
			_cachingRepository.EvictAll();
			return result;
		}

		// ReSharper disable once SuggestBaseTypeForParameter
		public void SetWorkOrderEventStatus([CanBeNull] RavenWorkOrder workOrder, [CanBeNull] WorkOrderEvent workOrderEvent, [NotNull] Notification notification)
		{
			if (workOrder is null || workOrderEvent is null)
			{
				return;
			}
            if (notification.IsValid)
			{
				workOrderEvent.Status = WorkOrderStatus.Processed.Key;
				_ravenDbSaveService.Save(workOrder);
			}
			else
			{
				workOrderEvent.Status = WorkOrderStatus.Failed.Key;
				workOrderEvent.ErrorMessage = notification.ToString();
				_ravenDbSaveService.Save(workOrder);
			}
		}

		[UsedImplicitly]
		private static ProcessStep<MassMailReportProcessState> AddTotalsToWorkOrderEvent()
		{
			return new ProcessStep<MassMailReportProcessState>("Add Totals to Work Order Event",
				AddTotalsToWorkOrderEvent,
				state => !(state.SubjurisdictionKeyToLetterDetails is null),
				state => !(state.WorkOrderEvent is null),
				state => !(state.AccountsFilePath is null)
			);
		}

		private static Notification AddTotalsToWorkOrderEvent(MassMailReportProcessState state)
		{
			var workOrderEvent = state.WorkOrderEvent;
			var subjurisdictionKeyToLetterDetails = state.SubjurisdictionKeyToLetterDetails;
			workOrderEvent.AccountsFilePath = state.AccountsFilePath;
			workOrderEvent.TotalBaseTax = subjurisdictionKeyToLetterDetails.Select(x => x.Value).Sum(x => x.TotalBaseTax);
			workOrderEvent.TotalCalculatedTax = subjurisdictionKeyToLetterDetails.Select(x => x.Value).Sum(x => x.TotalTaxPenaltyAndInterest);
			workOrderEvent.EnvelopeCount = subjurisdictionKeyToLetterDetails.SelectMany(x => x.Value.EnvelopeNumbers).Distinct().Count();
			workOrderEvent.LetterCount = subjurisdictionKeyToLetterDetails.SelectMany(x => x.Value.LetterNumbers).Distinct().Count();
			workOrderEvent.PropertyCount = subjurisdictionKeyToLetterDetails.SelectMany(x => x.Value.EnterprisePropertyAccountIds).Distinct().Count();

			var propertyAccountIds = subjurisdictionKeyToLetterDetails.SelectMany(y => y.Value.EnterprisePropertyAccountIds).Distinct().ToList();

			workOrderEvent.EventTotals = subjurisdictionKeyToLetterDetails.Values
				.Select(x => GetWorkOrderEventTotal(x, propertyAccountIds))
				.ToList();
			return Notification.Empty;
		}

        private static WorkOrderEventTotal GetWorkOrderEventTotal(MassMailLetterSummary x, List<string> propertyAccountIds)
        {
            return new WorkOrderEventTotal
            {
                TotalBaseTax = x.TotalBaseTax,
                TotalCalculatedTax = x.TotalBaseTax + x.TotalTaxPenaltyAndInterest,
                EnvelopeCount = x.EnvelopeNumbers.Count,
                LetterCount = x.LetterNumbers.Count,
                PropertyCount = x.EnterprisePropertyAccountIds.Count,
                SubjurisdictionCode = x.Subjurisdiction.SubjurisdictionCode,
                EnterprisePropertyAccountIds = propertyAccountIds
            };
        }

        [UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> BuildQueryModel()
		{
			return new ProcessStep<MassMailReportProcessState>("Build Query Model",
				BuildQueryModel,
				state => !(state.Options is null));
		}

		private Notification BuildQueryModel(MassMailReportProcessState state)
		{
			var holds = _mediator.GetAllHolds();
			state.QueryModel = _mediator.Send(new ConvertToSubstantialListQueryModel.Request(state.Options, state.Jurisdiction, holds)).Result;
			return Notification.Empty;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> CreateWorkOrderMassMailEvent()
		{
			return new ProcessStep<MassMailReportProcessState>("Create Work Order Mass Mail Event",
				CreateWorkOrderMassMailEvent,
				state => !(state.Request is null),
				state => !(state.Options is null),
				state => !(state.WorkOrder is null),
				state => !(state.Accounts is null));
		}

		private Notification CreateWorkOrderMassMailEvent(MassMailReportProcessState state)
		{
			var notification = _mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				state.FileNameDateTime,
				state.Request.CurrentDateTime,
				state.Options,
				state.WorkOrder,
				state.Batch,
				state.Accounts)).Result;
			state.WorkOrderEvent = notification.Item1;
			return notification.Item2.ToNotification();
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> CreateZipFilesCsg()
		{
			return new ProcessStep<MassMailReportProcessState>("Create Zip Files CSG",
				CreateZipFilesCsg,
				state => state.JurisdictionFileWritten,
				state => state.AccountsFileWritten,
				state => state.OptionsFileWritten,
				state => !(state.WorkOrder is null),
				state => state.WorkOrder.LetterDate.HasValue,
				state => !(state.WorkOrder.LetterTemplate is null),
				state => !(state.Jurisdiction is null),
				state => !(state.Jurisdiction.JurisdictionCode is null),
				state => !(state.OutputDirectory is null),
                state => state.Options.FileFormat is null || state.Options.FileFormat == MassMailFileFormat.Csg.Key
            );
		}

		private Notification CreateZipFilesCsg(MassMailReportProcessState state)
		{
            var notification = _mediator.Send(new ZipMassMailFilesForCsg.Request(
				state.FileNameDateTime,
				// ReSharper disable once PossibleInvalidOperationException
				state.WorkOrder.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().Value,
				state.WorkOrder.LetterTemplate,
				state.Jurisdiction.JurisdictionCode,
				state.OutputDirectory)).Result;

            state.ZipFilesProcessed = true;
			return notification;
		}


        [UsedImplicitly]
        private ProcessStep<MassMailReportProcessState> CreateZipFilesRenkim()
        {
            return new ProcessStep<MassMailReportProcessState>("Create Zip Files Renkim",
                CreateZipFilesRenkim,
                state => state.AccountsFileWritten,
                state => state.OptionsFileWritten,
                state => !(state.WorkOrder is null),
                state => state.WorkOrder.LetterDate.HasValue,
                state => !(state.WorkOrder.LetterTemplate is null),
                state => !(state.Jurisdiction is null),
                state => !(state.Jurisdiction.JurisdictionCode is null),
                state => !(state.OutputDirectory is null),
                state => state.Options.FileFormat == MassMailFileFormat.Renkim.Key
            );
        }

        private Notification CreateZipFilesRenkim(MassMailReportProcessState state)
        {
            var notification = _mediator.Send(new ZipMassMailFilesForRenkim.Request(
                state.FileNameDateTime,
                // ReSharper disable once PossibleInvalidOperationException
                state.WorkOrder.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().Value,
                state.WorkOrder.LetterTemplate,
                state.Jurisdiction.JurisdictionCode,
                state.OutputDirectory)).Result;

            state.ZipFilesProcessed = true;
            return notification;
        }


        [UsedImplicitly]
        private ProcessStep<MassMailReportProcessState> CreateZipFilesRenkimIncludeSpanish()
        {
            return new ProcessStep<MassMailReportProcessState>("Create Zip Files Renkim include Spanish",
                CreateZipFilesRenkimIncludeSpanish,
                state => state.AccountsFileWritten,
                state => state.OptionsFileWritten,
                state => !(state.WorkOrder is null),
                state => state.WorkOrder.LetterDate.HasValue,
                state => !(state.WorkOrder.LetterTemplate is null),
                state => !(state.Jurisdiction is null),
                state => !(state.Jurisdiction.JurisdictionCode is null),
                state => !(state.OutputDirectory is null),
                state => state.Options.FileFormat == MassMailFileFormat.RenkimIncludeSpanish.Key
            );
        }

        private Notification CreateZipFilesRenkimIncludeSpanish(MassMailReportProcessState state)
        {
            var notification = _mediator.Send(new ZipMassMailFilesForRenkim.Request(
                state.FileNameDateTime,
                // ReSharper disable once PossibleInvalidOperationException
                state.WorkOrder.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().Value,
                state.WorkOrder.LetterTemplate,
                state.Jurisdiction.JurisdictionCode,
                state.OutputDirectory)).Result;

            state.ZipFilesProcessed = true;
            return notification;
        }


        [UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> GetAccountsFromRavenDb()
		{
			return new ProcessStep<MassMailReportProcessState>("Get Accounts From Raven Db",
				GetAccountsFromRavenDb,
				state => !(state.Jurisdiction is null),
				state => !(state.Options is null),
				state => state.FirstMonthCalculationDate.HasValue,
				state => !(state.QueryModel is null),
				state => !(state.WorkOrder is null),
				state => state.BatchLoaded
			);
		}

		private Notification GetAccountsFromRavenDb(MassMailReportProcessState state)
		{
			var queryModelCopy = state.QueryModel;
			if (state.Options.AggregateTaxDueByOwner)
			{
				queryModelCopy = state.QueryModel.MapTo<SubstantialListQueryModel>(x=>x.AmountDueRangeFrom, x=>x.AmountDueRangeTo);
			}

			var request = new LoadAccountsFromRavenDbFilterOutside.Request(
				state.Jurisdiction,
				state.Options.DataLoadEvent,
				// ReSharper disable once PossibleInvalidOperationException
				state.FirstMonthCalculationDate.Value,
				queryModelCopy,
				state.WorkOrder.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC(),
                state.Batch?.PropertyAccounts??new List<RavenBatchPropertyAccount>(),
				state.Log);
			var notification = _mediator.Send(request).Result;

			state.Accounts = notification.Item1;

			return notification.Item2;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> LoadBatch()
		{
			return new ProcessStep<MassMailReportProcessState>("Load Batch",
				LoadBatch,
				state => !(state.Options is null),
				state => !state.BatchLoaded);
		}

		private Notification LoadBatch(MassMailReportProcessState state)
		{
			state.BatchLoaded = true;
			if (!(state.Options.BatchKey is null))
			{
				var batch = _mediator.TryGetBatch(state.Options.BatchKey);
				state.Batch = batch;
			}
			return Notification.Empty;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> LoadJurisdiction()
		{
			return new ProcessStep<MassMailReportProcessState>("Load Jurisdiction",
				LoadJurisdiction,
				state => !(state.Options is null),
				state => !state.Options.JurisdictionKey.IsNullOrEmpty(true));
		}

		private Notification LoadJurisdiction(MassMailReportProcessState state)
		{
			state.Jurisdiction = _mediator.GetJurisdiction(state.Options.JurisdictionKey);
			return Notification.Empty;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> LoadRavenWorkOrder()
		{
			return new ProcessStep<MassMailReportProcessState>("Load Raven Work Order",
				LoadRavenWorkOrder,
				state => !(state.Request is null),
				state => !state.Request.WorkOrderNumber.IsNullOrEmpty(true));
		}

		private Notification LoadRavenWorkOrder(MassMailReportProcessState state)
		{
			state.WorkOrder = _mediator.GetWorkOrderByWorkOrderNumber(state.Request.WorkOrderNumber);
			return Notification.Empty;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> WriteLogFile()
		{
			return new ProcessStep<MassMailReportProcessState>("Write Log File",
				WriteLogFile,
				state => !(state.Log is null),
				state => !(state.Jurisdiction is null),
				state => !(state.OutputDirectory is null),
				state => !(state.Accounts is null)
			);
		}

		private Notification WriteLogFile(MassMailReportProcessState state)
		{
			try
			{
				var usedAccountIds = state.SubjurisdictionKeyToLetterDetails.Values.SelectMany(x => x.EnterprisePropertyAccountIds).ToHashSet();
				var usedAccounts = state.Accounts.Where(x=>usedAccountIds.Contains(x.EnterprisePropertyAccountId)).ToList();
				state.Log.AppendLine("-- final: " + usedAccounts.Count + " accounts in the mailing");
				var fileNameFormatString = "MassMail_" + state.Jurisdiction.JurisdictionCode + "_" + state.FileNameDateTime.DisplayAs_19760923_UNDERSCORE_211532() + "__log.txt";
				var filePath = Path.Combine(state.OutputDirectory, fileNameFormatString);
				_mediator.WriteFile(filePath, state.Log.ToString());
			}
			catch
			{
			}
			return Notification.Empty;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> WriteMassMailReportCsgLetterFiles()
		{
			return new ProcessStep<MassMailReportProcessState>("Write Mass Mail Letter Files",
				WriteMassMailReportCsgLetterFiles,
				state => state.FirstMonthCalculationDate.HasValue,
				state => !(state.Jurisdiction is null),
				state => !(state.OutputDirectory is null),
				state => !(state.WorkOrder is null),
				state => !(state.Accounts is null),
				state => !(state.SubjurisdictionKeyToLetterDetails is null),
                state => state.Options.FileFormat is null || state.Options.FileFormat == MassMailFileFormat.Csg.Key
            );
		}

		private Notification WriteMassMailReportCsgLetterFiles(MassMailReportProcessState state)
		{
			return _mediator.Send(new WriteMassMailReportCsgLetterFiles.Request(
				// ReSharper disable once PossibleInvalidOperationException
				state.FirstMonthCalculationDate.Value,
				state.Jurisdiction,
				state.OutputDirectory,
				state.WorkOrder,
				state.Accounts,
				state.FileNameDateTime,
				state.SubjurisdictionKeyToLetterDetails)).Result;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> WriteMassMailReportCsgAccountsFile()
		{
			return new ProcessStep<MassMailReportProcessState>("Write Mass Mail Report CSG Accounts File",
				WriteMassMailReportCsgAccountsFile,
				state => !(state.Options is null),
				state => !(state.WorkOrderEvent is null),
				state => !(state.Jurisdiction is null),
				state => !(state.OutputDirectory is null),
				state => state.FirstMonthCalculationDate.HasValue,
				state => !(state.QueryModel is null),
				state => !(state.WorkOrder is null),
				state => !(state.Accounts is null),
                state => state.Options.FileFormat is null || state.Options.FileFormat == MassMailFileFormat.Csg.Key
            );
		}

		private Notification WriteMassMailReportCsgAccountsFile(MassMailReportProcessState state)
		{
			var subjurisdictionKeyToLetterDetails = new Dictionary<string, MassMailLetterSummary>();
			var includeTargetYearInAccountsFile = state.QueryModel.TaxRecordFilterType == TaxYearFilterType.ForCurrentYear || state.QueryModel.MustOweIn == state.QueryModel.CurrentYear && state.QueryModel.CannotOweAnyTaxesBefore == state.QueryModel.CurrentYear;
			var notificationWithItem = _mediator.Send(new WriteMassMailReportCsgAccountsFile.Request(
				// ReSharper disable once PossibleInvalidOperationException
				state.FirstMonthCalculationDate.Value,
				state.Jurisdiction,
				state.OutputDirectory,
				state.WorkOrder,
				state.Accounts,
				subjurisdictionKeyToLetterDetails, // updated in the call
				state.WorkOrder.CurrentYear,
				state.QueryModel.AmountDueRangeFrom,
				state.QueryModel.AmountDueRangeTo,
				state.Options.AggregateTaxDueByOwner,
				state.FileNameDateTime,
				includeTargetYearInAccountsFile)).Result;
			if (!notificationWithItem.Item2.IsValid)
			{
				return notificationWithItem.Item2;
			}
			state.SubjurisdictionKeyToLetterDetails = subjurisdictionKeyToLetterDetails;
			state.AccountsFilePath = notificationWithItem.Item1;

            return Notification.Empty;
		}


		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> WriteMassMailReportRenkimAccountsFile()
		{
			return new ProcessStep<MassMailReportProcessState>("Write Mass Mail Report Renkim Accounts File",
                WriteMassMailReportRenkimAccountsFile,
				state => !(state.Options is null),
				state => !(state.WorkOrderEvent is null),
				state => !(state.Jurisdiction is null),
				state => !(state.OutputDirectory is null),
				state => state.FirstMonthCalculationDate.HasValue,
				state => !(state.QueryModel is null),
				state => !(state.WorkOrder is null),
				state => !(state.Accounts is null),
                state => state.Options.FileFormat == MassMailFileFormat.Renkim.Key
			);
		}

		private Notification WriteMassMailReportRenkimAccountsFile(MassMailReportProcessState state)
		{
            var subjurisdictionKeyToLetterDetails = new Dictionary<string, MassMailLetterSummary>();
            var includeTargetYearInAccountsFile = state.QueryModel.TaxRecordFilterType == TaxYearFilterType.ForCurrentYear || state.QueryModel.MustOweIn == state.QueryModel.CurrentYear && state.QueryModel.CannotOweAnyTaxesBefore == state.QueryModel.CurrentYear;
            var notificationWithItem = _mediator.Send(new WriteMassMailReportRenkimAccountsFile.Request(
                // ReSharper disable once PossibleInvalidOperationException
                state.FirstMonthCalculationDate.Value,
                state.Jurisdiction,
                state.OutputDirectory,
                state.WorkOrder,
                state.Accounts,
                subjurisdictionKeyToLetterDetails, // updated in the call
                state.WorkOrder.CurrentYear,
                state.QueryModel.AmountDueRangeFrom,
                state.QueryModel.AmountDueRangeTo,
                state.Options.AggregateTaxDueByOwner,
                state.FileNameDateTime,
                includeTargetYearInAccountsFile,
null)).Result;
            if (!notificationWithItem.Item2.IsValid)
            {
                return notificationWithItem.Item2;
            }
            state.SubjurisdictionKeyToLetterDetails = subjurisdictionKeyToLetterDetails;
            state.AccountsFilePath = notificationWithItem.Item1;

            return Notification.Empty;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> WriteMassMailReportRenkimIncludeSpanishAccountsFile()
		{
			return new ProcessStep<MassMailReportProcessState>("Write Mass Mail Report Renkim include Spanish Accounts File",
                WriteMassMailReportRenkimIncludeSpanishAccountsFile,
				state => !(state.Options is null),
				state => !(state.WorkOrderEvent is null),
				state => !(state.Jurisdiction is null),
				state => !(state.OutputDirectory is null),
				state => state.FirstMonthCalculationDate.HasValue,
				state => !(state.QueryModel is null),
				state => !(state.WorkOrder is null),
				state => !(state.Accounts is null),
                state => state.Options.FileFormat == MassMailFileFormat.RenkimIncludeSpanish.Key
			);
		}

		private Notification WriteMassMailReportRenkimIncludeSpanishAccountsFile(MassMailReportProcessState state)
		{
            var subjurisdictionKeyToLetterDetails = new Dictionary<string, MassMailLetterSummary>();
            var includeTargetYearInAccountsFile = state.QueryModel.TaxRecordFilterType == TaxYearFilterType.ForCurrentYear || state.QueryModel.MustOweIn == state.QueryModel.CurrentYear && state.QueryModel.CannotOweAnyTaxesBefore == state.QueryModel.CurrentYear;
            var notificationWithItem = _mediator.Send(new WriteMassMailReportRenkimIncludeSpanishAccountsFile.Request(
                // ReSharper disable once PossibleInvalidOperationException
                state.FirstMonthCalculationDate.Value,
                state.Jurisdiction,
                state.OutputDirectory,
                state.WorkOrder,
                state.Accounts,
                subjurisdictionKeyToLetterDetails, // updated in the call
                state.WorkOrder.CurrentYear,
                state.QueryModel.AmountDueRangeFrom,
                state.QueryModel.AmountDueRangeTo,
                state.Options.AggregateTaxDueByOwner,
                state.FileNameDateTime,
                includeTargetYearInAccountsFile,
null)).Result;
            if (!notificationWithItem.Item2.IsValid)
            {
                return notificationWithItem.Item2;
            }
            state.SubjurisdictionKeyToLetterDetails = subjurisdictionKeyToLetterDetails;
            state.AccountsFilePath = notificationWithItem.Item1;

            return Notification.Empty;
		}


		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> WriteMassMailReportCsgJurisdictionFile()
		{
			return new ProcessStep<MassMailReportProcessState>("Write Mass Mail Report Jurisdiction File",
				WriteMassMailReportCsgJurisdictionFile,
				state => !(state.Jurisdiction is null),
				state => !(state.OutputDirectory is null),
				state => !(state.WorkOrder is null),
				state => state.AccountsFileWritten,
                state => state.Options.FileFormat is null || state.Options.FileFormat == MassMailFileFormat.Csg.Key
			);
		}

		private Notification WriteMassMailReportCsgJurisdictionFile(MassMailReportProcessState state)
		{
			var notification = _mediator.Send(new WriteMassMailReportCsgJurisdictionFile.Request(
				state.FileNameDateTime,
				state.Jurisdiction,
				state.OutputDirectory,
				state.WorkOrder)).Result;
			state.JurisdictionFileWritten = true;
			return notification.Item2;
		}

		[UsedImplicitly]
		private ProcessStep<MassMailReportProcessState> WriteMassMailReportOptionsFile()
		{
			return new ProcessStep<MassMailReportProcessState>("Write Mass Mail Report Options File",
				WriteMassMailReportOptionsFile,
				state => !(state.QueryModel is null),
				state => !(state.Jurisdiction is null),
				state => !(state.OutputDirectory is null),
				state => !(state.WorkOrder is null),
				state => !(state.SubjurisdictionKeyToLetterDetails is null),
				state => !(state.Options is null),
				state => !(state.WorkOrderEvent is null),
				state => !(state.Accounts is null),
				state => state.BatchLoaded,
				state => state.AccountsFileWritten
			);
		}

		private Notification WriteMassMailReportOptionsFile(MassMailReportProcessState state)
		{
			var notificationWithItem = _mediator.Send(new WriteMassMailReportOptionsFile.Request(
				state.QueryModel,
				state.FileNameDateTime,
				state.Jurisdiction,
				state.OutputDirectory,
				state.WorkOrder,
				state.SubjurisdictionKeyToLetterDetails,
				state.Options.ReportComments,
				state.Options.RunType,
				state.Options.AggregateTaxDueByOwner,
				AccountsOrTaxRecords.GetFor(state.Options.HalfPayType),
				AccountsOrTaxRecords.GetFor(state.Options.QuarterPayType),
				state.Batch?.Name,
				state.Options.AlteringUserLoginName,
				state.Options.DataLoadEvent)).Result;
			if (notificationWithItem.Item2.IsValid)
			{
				state.WorkOrderEvent.OutputFilePath = notificationWithItem.Item1;
			}
			return notificationWithItem.Item2;
		}
	}
}