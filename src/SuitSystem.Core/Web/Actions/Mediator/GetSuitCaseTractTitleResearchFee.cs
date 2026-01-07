using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitCaseTractTitleResearchFee : RequestHandler<GetSuitCaseTractTitleResearchFee.Request, CaseFee>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CaseFee>
		{
			public Request(IEnumerable<Tract> tracts)
			{
				Tracts = tracts;
			}

			public IEnumerable<Tract> Tracts { get; }
		}

		protected override CaseFee Handle(Request request)
		{
			return Exec(
				request.Tracts);
		}

		public static CaseFee Exec(IEnumerable<Tract> tracts)
		{
			var caseFeeType = SuitCaseFeeType.TitleResearchFee;
			var titleResearchFee = tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
				.Select(x => x.Jurisdiction)
				.Max(x => x.TitleResearchFee);

			var caseFee = new CaseFee
			{
				Type = caseFeeType,
				Description = caseFeeType.DefaultDescription,
				Payee = caseFeeType.Payee,
				Amount = titleResearchFee ?? 0
			};
			return caseFee;
		}

	}
}