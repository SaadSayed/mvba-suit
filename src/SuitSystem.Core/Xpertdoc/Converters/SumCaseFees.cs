using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class SumCaseFees : RequestHandler<SumCaseFees.Request, decimal>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<decimal>
		{
			public IEnumerable<CaseFee> CaseFees { get; }
			public SuitCaseFeeType CaseFeeType { get; }

			public Request(IEnumerable<CaseFee> caseFees, SuitCaseFeeType caseFeeType)
			{
				CaseFees = caseFees;
				CaseFeeType = caseFeeType;
			}
		}

		private static decimal Sum(IEnumerable<CaseFee> caseFees, SuitCaseFeeType caseFeeType)
		{
			var sum = caseFees
				.Where(x => x.Type == caseFeeType)
				.Where(x => !x.Paid)
				.Select(x => x.Amount)
				.Sum()
				.RoundUpToNearestPenny();
			return sum;
		}

		protected override decimal Handle(Request request)
		{
			return Sum(request.CaseFees, request.CaseFeeType);
		}
	}
}