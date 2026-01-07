using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using SaleTract = SuitSystem.Core.Domain.SaleTract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToSoldPropertyAccountModelForTemplatesList : RequestHandler<ConvertToSoldPropertyAccountModelForTemplatesList.Request, IList<SoldPropertyAccountModelForTemplates>>
	{
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<SoldPropertyAccountModelForTemplates>>
		{
			public SaleTract SaleTract { get; }

			public Request([NotNull] SaleTract saleTract)
			{
				SaleTract = saleTract;
			}
		}

		public static IList<SoldPropertyAccountModelForTemplates> Convert(SaleTract saleTract)
		{
			var soldPropertyAccounts = TractPropertyAccountFilter.Active.GetFrom( saleTract.Tract)
                .Select(x => new SoldPropertyAccountModelForTemplates
			    {
				    AccountNumber = x.AccountNumber,
				    Jurisdiction = x.Jurisdiction.ContractSortName
			    })
                .ToList();
			soldPropertyAccounts.AddRange(saleTract.Tract.TractCoPlaintiffs
                .Select(x => new SoldPropertyAccountModelForTemplates
			    {
				    AccountNumber = x.AccountNumber,
				    Jurisdiction = x.CommonCoPlaintiff.Name,
				    IsCoPlaintiff = true
			    }));
			return soldPropertyAccounts;
		}

		protected override IList<SoldPropertyAccountModelForTemplates> Handle(Request request)
		{
			return Convert(request.SaleTract);
		}
	}
}