using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class ProcessAccountsFromFileAsync : RequestHandler<ProcessAccountsFromFileAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;
		private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

		[System.Diagnostics.DebuggerStepThrough]
		public ProcessAccountsFromFileAsync(
			IMediator mediator, 
			IRavenDbRepository ravenDbRepository)
		{
			_mediator = mediator;
			_ravenDbRepository = ravenDbRepository;
		}

		protected override Notification<ResultType> Handle(Request request)
		{
			return Process(request.Model, request.File);
		}

		static string TrimAccountNumber(string accountNumber)
		{
			return accountNumber.TrimStart('0');
		}

		private Notification<ResultType> Process(ProcessImportAccountsModel model, string file)
		{
			try
			{
				var inputs = _mediator.Send(new ReadImportAccountsFile.Request(file)).Result.ToList();

				var trimmedRequestedAccountNumberToOrderLookup = inputs.Select(x => x.AccountNumber)
					.Select((x, i) => new
					{
						Index = i,
						AccountNumber = TrimAccountNumber(x)
					})
					.GroupBy(x => x.AccountNumber)
					.ToDictionary(x => x.Key, x => x.First().Index);

				var holdCache = _mediator.GetHoldCache();

				var matchingAccounts = new Dictionary<string, ImportAccountFileResponseRecord>();
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<PropertyAccountRow, PropertyAccountIndex>()
						.Where(x => x.JurisdictionKey == model.JurisdictionKey);

					var batch = _mediator.Send(new TryGetBatchByKey.Request(model.BatchId)).Result;

					var displayOrderNumber = 1;

					if (!(batch is null))
					{
						if (!batch.IsDefault)
						{
							batch.IsDefault = true;
						}
						displayOrderNumber = batch.PropertyAccounts.Any() ? batch.PropertyAccounts.Max(x => x.DisplayOrderNumber) + 1 : 1;
					}

					foreach (var account in session.GetAllFrom(query.OfType<EnterprisePropertyAccount>(), uint.MaxValue))
					{
						if (trimmedRequestedAccountNumberToOrderLookup.ContainsKey(TrimAccountNumber(account.AccountNumber)))
						{

							var match = new ImportAccountFileResponseRecord
							{
								ImpactAccountNumber = account.AccountNumber,
								ImpactGeoNumber = account.GeoNumber,
								ImpactName1 = account.OwnerName,
								ImpactName2 = account.OwnerAddress?.CareOf,
								ImpactReturn = !account.ReturnDate.HasValue ? null : "Y",
								ImpactFullAddress = account.OwnerAddress is null ? "" : account.OwnerAddress.FormatUsingSeparator(", ", true),
								ImpactCauseNumber = account.GetSuitCauseNumber(),
								ImpactDateFiled = account.DateFiled?.DisplayAs_9_23_1976(),
								ImpactJudgmentDate = account.GetJudgmentDate()?.DisplayAs_9_23_1976(),
								ImpactBankruptcyNum = account.GetBankruptcyCaseNumber(),
								ImpactBaseTax = account.BaseTax.FormatAsTwoDigitDecimalValue(),
								ImpactYearsDue = account.YearsDue.GroupNumbersAsText(),
								ImpactOldestYearDue = account.TaxRecords.Any() ? account.TaxRecords.Select(y => y.TaxYear).Min().ToString() : "",
								ImpactNewestYearDue = account.TaxRecords.Any() ? account.TaxRecords.Select(y => y.TaxYear).Max().ToString() : "",
								ImpactComments = account.Comments,
								ImpactHoldInd = account.Holds is null ? "" 
                                    : string.Join(",",
									    account.Holds
                                        .Select(y => y.HoldKey)
										.Concat(account.TaxRecords.Any(y => y.IsQuarterPay()) ? new[] { "QuarterPayment" } : Array.Empty<string>())
										.Concat(account.TaxRecords.Any(y => y.IsHalfPay()) ? new[] { "HalfPayment" } : Array.Empty<string>())
										.OrderByDescending(y => holdCache.Get(y).Priority)
										.Select(y => holdCache.Get(y).Name)),

								Address1 = account.OwnerAddress?.Street,
								Address2 = "",
								City = account.OwnerAddress?.City,
								State = account.OwnerAddress?.State,
								ZipCode = account.OwnerAddress?.ZipCode,
								ZipPlus = account.OwnerAddress?.ZipPlus,
								SitusFullAddress = account.GetSitusAddress()?.Street,
								LegalDescription = account.LegalDescription,
								TypeTax = PropertyAccountType.GetFor(account.PropertyType).OrDefault().Key,
								CurrentTotalDue = account.CurrentTotalDue.FormatAsTwoDigitDecimalValue(),
								NextTotalDue = account.NextTotalDue.FormatAsTwoDigitDecimalValue()
							};
							matchingAccounts.Add(TrimAccountNumber(account.AccountNumber), match);
							
							if (!(batch is null))
							{
								var batchPropertyAccount = new RavenBatchPropertyAccount
								{
									EnterprisePropertyAccountId = account.EnterprisePropertyAccountId,
									DisplayOrderNumber = displayOrderNumber++
								};
								batch.PropertyAccounts.Add(batchPropertyAccount);
							}
						}
					}
					if (!(batch is null))
					{
						_mediator.Send(new SaveBatchInRavenDb.Request(batch)).Wait();
					}
				}

				var matchedResponse = new List<ImportAccountFileResponseRecord>();
				var unmatchedResponse = new List<ImportAccountFileResponseRecord>();

				foreach (var input in inputs)
				{
					if (matchingAccounts.TryGetValue(input.AccountNumber, out var match))
					{
                        matchedResponse.Add(Map(match, input));
					}
					else
					{
						unmatchedResponse.Add(Map(new ImportAccountFileResponseRecord(), input));
					}
				}

				if (matchedResponse.Any())
				{
					var resultFilePath = file.Replace(".csv", " Response.csv");
					_mediator.Send(new WriteImportAccountsResponseFile.Request(resultFilePath, matchedResponse)).Wait();
				}

				if (unmatchedResponse.Any())
				{
					var resultFilePath = file.Replace(".csv", " Bad Response.csv");
					_mediator.Send(new WriteImportAccountsResponseFile.Request(resultFilePath, unmatchedResponse)).Wait();
				}
			}
			catch (Exception exception)
			{
				var message = "Caught exception when importing accounts for " + model.JurisdictionName + " using file " + model.FileName + " - " + exception.Message;
				efileErrorsLogger.Error(message);
				return new Notification<ResultType>(Notification.WarningFor(message)) { Item = ResultType.Error };
			}
			return new Notification<ResultType> { Item = ResultType.Processed };
		}

		private static ImportAccountFileResponseRecord Map(ImportAccountFileResponseRecord destination, ImportAccountFileRecord source)
		{
			destination.AccountNumber = source.AccountNumber;
			destination.GeoNumber = source.GeoNumber;
			destination.Name1 = source.Name1;
			destination.Name2 = source.Name2;
			destination.Return = source.Return;
			destination.FullAddress = source.FullAddress;
			destination.CauseNumber = source.CauseNumber;
			destination.DateFiled = source.DateFiled;
			destination.JudgmentDate = source.JudgmentDate;
			destination.BankruptcyNum = source.BankruptcyNum;
			destination.HoldInd = source.HoldInd;
			destination.BaseTax = source.BaseTax;
			destination.YearsDue = source.YearsDue;
			destination.OldestYearDue = source.OldestYearDue;
			destination.NewestYearDue = source.NewestYearDue;
			destination.Comments = source.Comments;
			destination.OtherData = source.OtherData;
			return destination;
		}


		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.ProcessAccountsFromFileAsync;
            public Request(ProcessImportAccountsModel model, string file)
			{
				Model = model;
				File = file;
			}

			public ProcessImportAccountsModel Model { get; }
			public string File { get; }
		}
	}

	[Serializable]
	public class ProcessImportAccountsModel : IHaveAlert
	{
		public string JurisdictionKey { get; set; }
		public string JurisdictionName { get; set; }
		public Alert Alert { get; set; } = Alert.Success("");
        public string BatchName { get; set; }
		public string BatchId { get; set; }
		public string FileName { get; set; }
	}
}