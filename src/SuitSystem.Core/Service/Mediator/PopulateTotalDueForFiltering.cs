using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class PopulateTotalDuesForFiltering : RequestHandler<PopulateTotalDuesForFiltering.Request, IEnumerable<ICalculationsUpdatable>>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public PopulateTotalDuesForFiltering(IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<ICalculationsUpdatable>>
		{
			public IEnumerable<ICalculationsUpdatable> Rows { get; }
			public SubstantialListQueryModel QueryModel { get; }
			public bool OnlyDelinquent { get; }
			public bool ExcludeAccountsWithNoAttorneyFees { get; }
			public ICollection<string> SubjurisdictionKeyLookup { get; }

			public Request(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, 
				SubstantialListQueryModel queryModel, 
				bool onlyDelinquent, 
				bool excludeAccountsWithNoAttorneyFees, 
				ICollection<string> subjurisdictionKeyLookup)
			{
				QueryModel = queryModel;
				OnlyDelinquent = onlyDelinquent;
				ExcludeAccountsWithNoAttorneyFees = excludeAccountsWithNoAttorneyFees;
				SubjurisdictionKeyLookup = subjurisdictionKeyLookup;
				Rows = enterprisePropertyAccounts;
			}
		}

		private IEnumerable<ICalculationsUpdatable> PopulateTotalDues(IEnumerable<ICalculationsUpdatable> rows, SubstantialListQueryModel queryModel, bool onlyDelinquent, bool excludeAccountsWithNoAttorneyFees, [CanBeNull] ICollection<string> subjurisdictionKeyLookup)
		{
			var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
			foreach (var row in rows)
			{
				yield return _mediator.Send(new PopulateTotalDueForFiltering.Request(row, queryModel, onlyDelinquent, excludeAccountsWithNoAttorneyFees, subjurisdictionKeyLookup, subjurisdictionCache)).Result;
			}
		}

		protected override IEnumerable<ICalculationsUpdatable> Handle(Request request)
		{
			return PopulateTotalDues(request.Rows, request.QueryModel, request.OnlyDelinquent, request.ExcludeAccountsWithNoAttorneyFees, request.SubjurisdictionKeyLookup);
		}
	}


	[UsedImplicitly]
	public sealed class PopulateTotalDueForFiltering : RequestHandler<PopulateTotalDueForFiltering.Request, ICalculationsUpdatable>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public PopulateTotalDueForFiltering(IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<ICalculationsUpdatable>
		{
			public ICalculationsUpdatable Row { get; }
			public SubstantialListQueryModel QueryModel { get; }
			public bool OnlyDelinquent { get; }
			public bool ExcludeAccountsWithNoAttorneyFees { get; }
			public ICollection<string> WantedSubjurisdictions { get; }
			public SubjurisdictionCache SubJurisdictionCache { get; }

			public Request(
				[NotNull] ICalculationsUpdatable row, 
				[NotNull] SubstantialListQueryModel queryModel, 
				bool onlyDelinquent, 
				bool excludeAccountsWithNoAttorneyFees, 
				[CanBeNull] ICollection<string> wantedSubjurisdictions,
				SubjurisdictionCache subJurisdictionCache)
			{
				Row = row;
				QueryModel = queryModel;
				OnlyDelinquent = onlyDelinquent;
				ExcludeAccountsWithNoAttorneyFees = excludeAccountsWithNoAttorneyFees;
				WantedSubjurisdictions = wantedSubjurisdictions;
				SubJurisdictionCache = subJurisdictionCache;
			}
		}

		public ICalculationsUpdatable PopulateTotalDue(ICalculationsUpdatable row, SubstantialListQueryModel queryModel, bool onlyDelinquent, bool excludeAccountsWithNoAttorneyFees, [CanBeNull] ICollection<string> wantedSubjurisdictions, SubjurisdictionCache subjurisdictionCache)
		{
			var taxRecords = row.TaxRecords;
			if (queryModel.FilterByTaxYear())
			{
				taxRecords = row.TaxRecords.Where(x => wantedSubjurisdictions?.Contains(x.SubjurisdictionKey) != false).ToList();
			}
			if (!taxRecords.Any())
			{
				row.TotalDue = 0;
				return row;
			}

			var calculationDateRequested = _mediator.Send(new GetTaxCalculationDate.Request(queryModel)).Result;
			var currentDueCalculationDate = _mediator.Send(new GetTaxCalculationDate.Request(taxRecords.First().CurrentDueDate)).Result;
			var nextDueCalculationDate = _mediator.Send(new GetTaxCalculationDate.Request(taxRecords.First().NextDueDate)).Result;
			if (!currentDueCalculationDate.Equals(calculationDateRequested) && !nextDueCalculationDate.Equals(calculationDateRequested))
			{
				_mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(row, calculationDateRequested, subjurisdictionCache)).Wait();
				_mediator.Send(new UpdateTaxRecordNextTotalDues.Request(row, calculationDateRequested.NextMonth, subjurisdictionCache)).Wait();
				currentDueCalculationDate = _mediator.Send(new GetTaxCalculationDate.Request(taxRecords.First().CurrentDueDate)).Result;
				nextDueCalculationDate = _mediator.Send(new GetTaxCalculationDate.Request(taxRecords.First().NextDueDate)).Result;
			}
			if (currentDueCalculationDate.Equals(calculationDateRequested))
			{
				if (excludeAccountsWithNoAttorneyFees)
				{
					row.TotalDue = onlyDelinquent
						? taxRecords.Where(y => y.IsCurrentDelinquent && y.CurrentFeeDue > 0M).Sum(y => y.CurrentTotalDue)
						: taxRecords.Where(y => y.CurrentFeeDue > 0M).Sum(y => y.CurrentTotalDue);
				}
				else
				{
					row.TotalDue = onlyDelinquent
						? taxRecords.Where(y => y.IsCurrentDelinquent).Sum(y => y.CurrentTotalDue)
						: taxRecords.Sum(x => x.CurrentTotalDue);
				}
			}
			else if (nextDueCalculationDate.Equals(calculationDateRequested))
			{
				if (excludeAccountsWithNoAttorneyFees)
				{
					row.TotalDue = onlyDelinquent
						? taxRecords.Where(y => y.IsNextDelinquent && y.NextFeeDue > 0M).Sum(y => y.NextTotalDue)
						: taxRecords.Where(y => y.NextFeeDue > 0M).Sum(y => y.NextTotalDue);
				}
				else
				{
					row.TotalDue = onlyDelinquent
						? taxRecords.Where(y => y.IsNextDelinquent).Sum(y => y.NextTotalDue)
						: taxRecords.Sum(x => x.NextTotalDue);
				}
			}

			return row;
		}

		protected override ICalculationsUpdatable Handle(Request request)
		{
			return PopulateTotalDue(request.Row, request.QueryModel, request.OnlyDelinquent, request.ExcludeAccountsWithNoAttorneyFees, request.WantedSubjurisdictions, request.SubJurisdictionCache);
		}
	}
}