using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Converters
{

	[UsedImplicitly]
	public sealed class ConvertToTitleStylingTemplateData : RequestHandler<ConvertToTitleStylingTemplateData.Request, TitleStylingTemplateData>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TitleStylingTemplateData>
		{
			public Case Case { get; }

			public Request([NotNull] Case @case)
			{
				Case = @case;
			}
		}

		public static TitleStylingTemplateData Convert(Case @case)
		{
			var courtType = @case.FilingCourtType.OrDefault();

			var titleStyleTemplateData = new TitleStylingTemplateData
				                             {
					                             CauseNumber = @case.CauseNumber,
					                             CountyName = @case.FilingCounty?.Name ?? "_________",
					                             CourtNumber = @case.FilingCourt?.CourtNumber,
					                             IsInCountyCourtAtLaw = courtType == CourtType.CountyCourtAtLaw,
					                             IsInDistrictCourt = courtType == CourtType.District,
					                             IsTaxWarrant = @case.SuitType == SuitType.TaxWarrant,
					                             DefendantStyling = @case.DefendantStyling,
					                             PlaintiffStyling = @case.PlaintiffStyling,
					                             PlaintiffNames = @case.Plaintiffs.Select(x => x.Name).ToList()
				                             };
			return titleStyleTemplateData;
		}

		protected override TitleStylingTemplateData Handle(Request request)
		{
			return Convert(request.Case);
		}
	}
}