using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class FilterAccountsByTaxRecords : RequestHandler<FilterAccountsByTaxRecords.Request, IEnumerable<IHaveTaxRecords>>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public FilterAccountsByTaxRecords(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IEnumerable<IHaveTaxRecords>>
		{
			public Request(IEnumerable<IHaveTaxRecords> propertyAccounts, SubstantialListQueryModel queryModel)
			{
				PropertyAccounts = propertyAccounts;
				QueryModel = queryModel;
			}

			public IEnumerable<IHaveTaxRecords> PropertyAccounts { get; }
			public SubstantialListQueryModel QueryModel { get; }
		}

		protected override IEnumerable<IHaveTaxRecords> Handle(Request request)
		{
			var queryModel = request.QueryModel;
			var propertyAccountRows = request.PropertyAccounts;
			foreach (var propertyAccount in propertyAccountRows)
			{
				if (propertyAccount.TaxRecords?.Any() == true)
				{
					propertyAccount.TaxRecords = _mediator.Send(new FilterTaxRecords.Request(propertyAccount.TaxRecords, queryModel)).Result;
					if (!propertyAccount.TaxRecords.Any())
					{
						propertyAccount.EliminatedBy("No tax records after filtering Paid, Canceled, Insolvent, HalfPay, and QuarterPay");
						continue;
					}
				}
				else // no tax records
				{
					// if any query items are "Required", eliminate it
					if (queryModel.InsolventTaxRecords == Option_IncludeExcludeOnly.Only)
					{
						propertyAccount.EliminatedBy("No tax records and Insolvent is required");
						continue;
					}

					if (queryModel.HalfPays == Option_IncludeExcludeOnly.Only)
					{
						propertyAccount.EliminatedBy("No tax records and HalfPay is required");
						continue;
					}

					if (queryModel.QuarterPays == Option_IncludeExcludeOnly.Only)
					{
						propertyAccount.EliminatedBy("No tax records and QuarterPay is required");
						continue;
					}
                }
				yield return propertyAccount;
			}
		}
	}
}