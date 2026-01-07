using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDataloadAmountsAndYearsDueForEnterprisePropertyAccount : RequestHandler<GetDataloadAmountsAndYearsDueForEnterprisePropertyAccount.Request, DataloadAmountsAndYearsDue>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadAmountsAndYearsDueForEnterprisePropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadAmountsAndYearsDue Get(string requestEnterprisePropertyAccountId)
        {
            var result = new DataloadAmountsAndYearsDue();
            var ravenAccount = _mediator.TryGetEnterprisePropertyAccount(requestEnterprisePropertyAccountId);
            if (ravenAccount is null)
            {
                return result;
            }

            var taxRecords = ravenAccount.TaxRecords;
            result.BaseTax = taxRecords.Sum(x => x.BaseTax);
            result.TotalDue = taxRecords.Sum(x => x.CurrentTotalDue);
            result.YearsDue = taxRecords.Select(x => x.TaxYear).ToList();
            return result;
        }

        protected override DataloadAmountsAndYearsDue Handle(Request request)
        {
            return Get(request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadAmountsAndYearsDue>
        {
            public Request(string enterprisePropertyAccountId)
            {
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
            }

            public string EnterprisePropertyAccountId { get; }
        }
    }

    public class DataloadAmountsAndYearsDue
    {
        public decimal BaseTax { get; set; }
        public string BaseTaxStr => BaseTax.FormatAsDollarValue();
        public decimal TotalDue { get; set; }
        public string TotalDueStr => TotalDue.FormatAsDollarValue();
        public IList<int> YearsDue { get; set; } = new List<int>();
        public string YearsDueStr => YearsDue.GroupNumbersAsText();
    }
}