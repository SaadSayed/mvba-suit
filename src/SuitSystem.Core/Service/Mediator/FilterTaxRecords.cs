using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class FilterTaxRecords : RequestHandler<FilterTaxRecords.Request, List<TaxRecord>>
	{
        private static List<TaxRecord> Filter(List<TaxRecord> taxRecords, SubstantialListQueryModel queryModel)
        {
            var originalTaxRecords = taxRecords.ToList();
			switch (queryModel.InsolventTaxRecords)
			{
				case Option_IncludeExcludeOnly.Exclude:
					taxRecords = taxRecords.Where(x => !x.IsInsolvent()).ToList();
					break;
				case Option_IncludeExcludeOnly.Only:
					taxRecords = taxRecords.Where(x => x.IsInsolvent()).ToList();
					break;
			}
			switch (queryModel.CanceledTaxRecords)
			{
				case Option_IncludeExclude.Exclude:
					taxRecords = taxRecords.Where(x => !x.IsCanceled()).ToList();
					break;
			}
			switch (queryModel.PaidTaxRecords)
			{
				case Option_IncludeExclude.Exclude:
					taxRecords = taxRecords.Where(x => !x.IsPaid()).ToList();
					break;
			}

            if (queryModel.HalfPayType == AccountsOrTaxRecords.TaxRecords)
            {
                switch (queryModel.HalfPays)
                {
                    case Option_IncludeExcludeOnly.Exclude:
                        // only the half pay records should be excluded and any other records that meet mailout criteria should be included.
                        taxRecords = taxRecords.Where(x => !x.IsHalfPay()).ToList();
                        break;
                    case Option_IncludeExcludeOnly.Only:
                        taxRecords = taxRecords.Where(x => x.IsHalfPay()).ToList();
                        break;
                }
            }
            else
            {
                var anyHalfPays = originalTaxRecords.Any(x => x.IsHalfPay());
                switch (queryModel.HalfPays)
                {
                    case Option_IncludeExcludeOnly.Exclude:
                        if (anyHalfPays)
                        {
                            taxRecords = new List<TaxRecord>(); // account is excluded if there is any record with that payment indicator.
                        }

                        break;
                    case Option_IncludeExcludeOnly.Only:
                        if (!anyHalfPays)
                        {
                            taxRecords = new List<TaxRecord>();// account is only included if there is any record with that payment indicator.
                        }
                        break;
                }
            }

            if (queryModel.QuarterPayType == AccountsOrTaxRecords.TaxRecords)
            {
                switch (queryModel.QuarterPays)
                {
                    case Option_IncludeExcludeOnly.Exclude:
                        // only the quarter pay records should be excluded and any other records that meet mailout criteria should be included.
                        taxRecords = taxRecords.Where(x => !x.IsQuarterPay()).ToList();
                        break;
                    case Option_IncludeExcludeOnly.Only:
                        taxRecords = taxRecords.Where(x => x.IsQuarterPay()).ToList();
                        break;
                }
            }
            else
            {
                var anyQuarterPays = originalTaxRecords.Any(x => x.IsQuarterPay());
                switch (queryModel.QuarterPays)
                {
                    case Option_IncludeExcludeOnly.Exclude:
                        if (anyQuarterPays)
                        {
                            taxRecords = new List<TaxRecord>(); // account is excluded if there is any record with that payment indicator.
                        }

                        break;
                    case Option_IncludeExcludeOnly.Only:
                        if (!anyQuarterPays)
                        {
                            taxRecords = new List<TaxRecord>(); // account is only included if there is any record with that payment indicator.
                        }
                        break;
                }
            }

            if (!(queryModel.TaxYearFrom is null) && !(queryModel.TaxYearTo is null))
			{
				taxRecords = taxRecords.Where(x => x.TaxYear >= queryModel.TaxYearFrom && x.TaxYear <= queryModel.TaxYearTo).ToList();
			}
			else if (!(queryModel.TaxYearFrom is null))
			{
				taxRecords = taxRecords.Where(x => x.TaxYear >= queryModel.TaxYearFrom).ToList();
			}
			else if (!(queryModel.TaxYearTo is null))
			{
				taxRecords = taxRecords.Where(x => x.TaxYear <= queryModel.TaxYearTo).ToList();
			}
			return taxRecords;
		}

		public static bool ShouldUseCustomPaging(SubstantialListQueryModel queryModel)
		{
			return queryModel.InsolventTaxRecords != Option_IncludeExcludeOnly.Include ||
			       queryModel.CanceledTaxRecords != Option_IncludeExclude.Include ||
			       queryModel.PaidTaxRecords != Option_IncludeExclude.Include ||
			       queryModel.FilterByTaxYear() ||
			       queryModel.HalfPays != Option_IncludeExcludeOnly.Include ||
                   queryModel.QuarterPays != Option_IncludeExcludeOnly.Include;
        }

        protected override List<TaxRecord> Handle(Request request)
        {
            return Filter(request.TaxRecords, request.QueryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<TaxRecord>>
        {
            public Request(List<TaxRecord> taxRecords, SubstantialListQueryModel queryModel)
            {
                TaxRecords = taxRecords;
                QueryModel = queryModel;
            }

            public List<TaxRecord> TaxRecords { get; }
            public SubstantialListQueryModel QueryModel { get; }
        }
    }
}