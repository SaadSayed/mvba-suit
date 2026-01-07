using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class LoadAccountsFromRavenDbFilterOutside : RequestHandler<LoadAccountsFromRavenDbFilterOutside.Request, Tuple<List<EnterprisePropertyAccount>, Notification>>
	{

		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public LoadAccountsFromRavenDbFilterOutside(
			IRavenDbRepository ravenDbRepository, 
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

        public static IEnumerable<T> ExcludeNonDelinquentTaxRecords<T>(SubstantialListQueryModel queryModel, IEnumerable<T> propertyAccounts, DateTime delinquencyDate)
			where T : IHaveTaxRecords
		{
			if (queryModel.NonDelinquent == Option_IncludeExclude.Exclude)
			{
				var result = propertyAccounts.Select(x => ExcludeNonDelinquentTaxRecords(x, delinquencyDate));
				propertyAccounts = result;
			}
			return propertyAccounts;
		}

		public static T ExcludeNonDelinquentTaxRecords<T>(T enterprisePropertyAccount, DateTime delinquencyDate)
			where T : IHaveTaxRecords
		{
			enterprisePropertyAccount.TaxRecords = enterprisePropertyAccount.TaxRecords.Where(x => x.DelinquencyDate <= delinquencyDate).ToList();
			return enterprisePropertyAccount;
		}

		public static DateTime GetDelinquencyDate(DateTime? letterDate, DateTime firstMonthCalculationDate)
		{
			return letterDate ?? new DateTime(firstMonthCalculationDate.Year, firstMonthCalculationDate.Month, 1).AddMonths(1).AddDays(-1);
		}

		public static T IncludeSelectedNonClientSubjurisdictions<T>(T enterprisePropertyAccount, ICollection<string> workOrderSelectedSubjurisdictionCodes)
			where T : IHaveTaxRecordsAndNonClientTaxRecords
		{
			if (enterprisePropertyAccount.NonClientTaxRecords?.Any() == true && workOrderSelectedSubjurisdictionCodes.Any())
			{
				var toAdd = enterprisePropertyAccount.NonClientTaxRecords.Where(x => workOrderSelectedSubjurisdictionCodes.Contains(x.SubjurisdictionKey)).ToList();
				if (toAdd.Any())
				{
					enterprisePropertyAccount.TaxRecords = enterprisePropertyAccount.TaxRecords.Concat(toAdd).ToList();
				}
			}
			return enterprisePropertyAccount;
		}

		private IEnumerable<EnterprisePropertyAccount> FilterPropertyAccounts(SubstantialListQueryModel queryModel, IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts)
        {
            enterprisePropertyAccounts = _mediator.Send(new FilterIEnumerableOfEnterprisePropertyAccounts.Request(queryModel, enterprisePropertyAccounts)).Result;
			var wantedSubjurisdictionKeys = queryModel.SubjurisdictionKeys.ToHashSet();
			enterprisePropertyAccounts = _mediator.Send(new PopulateTotalDuesForFiltering.Request(enterprisePropertyAccounts, queryModel, queryModel.NonDelinquent == Option_IncludeExclude.Exclude, queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude, wantedSubjurisdictionKeys)).Result.Cast<EnterprisePropertyAccount>();
            enterprisePropertyAccounts = FilterIEnumerableOfEnterprisePropertyAccounts.FilterByAmountRange(enterprisePropertyAccounts, queryModel, wantedSubjurisdictionKeys);
            enterprisePropertyAccounts = enterprisePropertyAccounts
				.OrderBy(x => x.OwnerAddress?.ZipCode) // based on mm_sort_letters in oracle
				.ThenBy(x => x.OwnerAddress?.ZipPlus)
				.ThenBy(x => x.OwnerKey)
				.ThenBy(x => x.EnterprisePropertyAccountId);

			foreach (var enterprisePropertyAccount in enterprisePropertyAccounts)
			{
				enterprisePropertyAccount.TaxRecords = enterprisePropertyAccount.TaxRecords
					.Where(x => !queryModel.SelectSubjurisdictions || queryModel.SubjurisdictionKeys.Contains(x.SubjurisdictionKey))
					.Where(x => queryModel.TaxRecordFilterType.IsInFilteredDateRange(x, queryModel.CurrentYear, queryModel.YearRangeFrom, queryModel.YearRangeTo))
					.ToList();
				if (enterprisePropertyAccount.TaxRecords.Any())
				{
					yield return enterprisePropertyAccount;
				}
				else
				{
					enterprisePropertyAccount.EliminatedBy("No tax records in a requested subjurisdiction(s) in requested year range");
				}
			}
        }

		private IEnumerable<EnterprisePropertyAccount> GetOneOffPropertyAccounts(SubstantialListQueryModel queryModel, DateTime firstMonthCalculationDate, DateTime? letterDate, IList<RavenBatchPropertyAccount> batchPropertyAccounts, StringBuilder messageLog)
		{
			List<OneOffEnterprisePropertyAccount> accounts;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<OneOffEnterprisePropertyAccount, OneOffPropertyAccountIndex>()
					.Where(x => x.JurisdictionKey == queryModel.Jurisdiction.JurisdictionCode);
				accounts = session.GetAllFrom(query).ToList();
			}

            messageLog?.AppendLine("-- RavenDb returned " + accounts.Count + " accounts");
            if (batchPropertyAccounts.Any())
            {
                var batchAccountKeys = batchPropertyAccounts.Select(x => x.EnterprisePropertyAccountId).ToHashSet();
                accounts = accounts.Where(x => batchAccountKeys.Contains(x.EnterprisePropertyAccountId)).ToList();
                messageLog?.AppendLine("-- after dropping accounts that are not in the batch, " + accounts.Count + " "+accounts.ChooseSingularOrPlural("account remains", "accounts remain"));
            }

            var keysForActiveSubjurisdictions = queryModel.Jurisdiction.Subjurisdictions.Where(x => x.Active).Select(x => x.Key).ToHashSet();
			var keysForSubjurisdictionsSelectedInWorkOrder = queryModel.SubjurisdictionKeys.Where(x=>keysForActiveSubjurisdictions.Contains(x)).ToHashSet();
			var propertyAccounts = accounts.Select(x => IncludeSelectedNonClientSubjurisdictions(x, keysForSubjurisdictionsSelectedInWorkOrder));
			propertyAccounts = ExcludeNonDelinquentTaxRecords(queryModel, propertyAccounts, GetDelinquencyDate(letterDate, firstMonthCalculationDate));

			var enterprisePropertyAccounts = propertyAccounts.Select(x => x.MapTo<EnterprisePropertyAccount>()); // don't change the original's calculations BUGZ 44663

			return FilterPropertyAccounts(queryModel, enterprisePropertyAccounts);
		}

		private IEnumerable<EnterprisePropertyAccount> GetPropertyAccounts(SubstantialListQueryModel queryModel, DateTime firstMonthCalculationDate, DateTime? letterDate, IList<RavenBatchPropertyAccount> batchPropertyAccounts, StringBuilder messageLog)
		{
			List<EnterprisePropertyAccount> accounts;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
					.Where(x => x.JurisdictionKey == queryModel.Jurisdiction.JurisdictionCode);
				accounts = session.GetAllFrom(query).ToList();
			}

            messageLog?.AppendLine("-- RavenDb returned " + accounts.Count + " accounts");

            if (batchPropertyAccounts.Any())
            {
                var batchAccountKeys = batchPropertyAccounts.Select(x => x.EnterprisePropertyAccountId).ToHashSet();
                accounts = accounts.Where(x => batchAccountKeys.Contains(x.EnterprisePropertyAccountId)).ToList();
                messageLog?.AppendLine("-- after dropping accounts that are not in the batch, " + accounts.Count + " " + accounts.ChooseSingularOrPlural("account remains", "accounts remain"));
            }

            if (!(messageLog is null))
            {
                foreach (var account in accounts)
				{
					account.Log = messageLog;
				}
			}

			var keysForActiveSubjurisdictions = queryModel.Jurisdiction.Subjurisdictions.Where(x => x.Active).Select(x => x.Key).ToHashSet();
			var keysForSubjurisdictionsSelectedInWorkOrder = queryModel.SubjurisdictionKeys.Where(x=>keysForActiveSubjurisdictions.Contains(x)).ToHashSet();
			var enterprisePropertyAccounts = accounts.Select(x => IncludeSelectedNonClientSubjurisdictions(x, keysForSubjurisdictionsSelectedInWorkOrder));
			enterprisePropertyAccounts = ExcludeNonDelinquentTaxRecords(queryModel, enterprisePropertyAccounts, GetDelinquencyDate(letterDate, firstMonthCalculationDate));

			return FilterPropertyAccounts(queryModel, enterprisePropertyAccounts);
        }

        protected override Tuple<List<EnterprisePropertyAccount>, Notification> Handle(Request request)
        {
            List<EnterprisePropertyAccount> accounts;
            if (!(request.Jurisdiction.OneOffDataLoadFileName is null) && request.Jurisdiction.OneOffDataloadName == request.DataLoadEvent.DisplayName)
            {
                accounts = GetOneOffPropertyAccounts(request.QueryModel, request.FirstMonthCalculationDate, request.LetterDate, request.BatchPropertyAccounts, request.Log).ToList();
            }
            else if (!(request.Jurisdiction.DataLoadFileName is null) && request.Jurisdiction.DataloadName == request.DataLoadEvent.DisplayName)
            {
                accounts = GetPropertyAccounts(request.QueryModel, request.FirstMonthCalculationDate, request.LetterDate, request.BatchPropertyAccounts, request.Log).ToList();
            }
            else
            {
                return new Tuple<List<EnterprisePropertyAccount>, Notification>(null, Notification.ErrorFor("Jurisdiction " + request.Jurisdiction.Key + " does not have dataload: " + request.DataLoadEvent.DisplayName));
            }
            return new Tuple<List<EnterprisePropertyAccount>, Notification>(accounts, Notification.Empty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<List<EnterprisePropertyAccount>, Notification>>
        {

            public StringBuilder Log { get; }

            public DataLoadEvent DataLoadEvent { get; }
            public Jurisdiction Jurisdiction { get; }
            public SubstantialListQueryModel QueryModel { get; }
            public DateTime FirstMonthCalculationDate { get; }
            public DateTime? LetterDate { get; }
            public IList<RavenBatchPropertyAccount> BatchPropertyAccounts { get; }

            public Request(Jurisdiction jurisdiction, DataLoadEvent dataLoadEvent, DateTime firstMonthCalculationDate, SubstantialListQueryModel queryModel, DateTime? letterDate, IList<RavenBatchPropertyAccount> batchPropertyAccounts, StringBuilder log)
            {
                DataLoadEvent = dataLoadEvent;
                Jurisdiction = jurisdiction;
                QueryModel = queryModel;
                FirstMonthCalculationDate = firstMonthCalculationDate;
                LetterDate = letterDate;
                BatchPropertyAccounts = batchPropertyAccounts;
                Log = log;
            }
        }
    }
}