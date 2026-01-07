using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTaxMasterTemplateData : RequestHandler<ConvertToTaxMasterTemplateData.Request, TaxMasterTemplateData>
	{
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TaxMasterTemplateData>
		{
			public TemplateData.TemplateData TemplateData { get; }
			public Case Case { get; }

			public Request([NotNull] TemplateData.TemplateData templateData, [NotNull] Case @case)
			{
				TemplateData = templateData;
				Case = @case;
			}
		}

		private static TaxMasterTemplateData Convert(TemplateData.TemplateData templateData, Case @case)
		{
			var taxMasterTemplateData = new TaxMasterTemplateData
				                            {
					                            SignDate = ThreePartDateFormats.GetDate(templateData.SignDay, templateData.SignMonth, templateData.SignYear),
					                            TaxMasterName = @case.FilingCounty?.TaxMasterName,
					                            TaxMasterTitle = @case.FilingCounty?.TaxMasterTitle
				                            };
			return taxMasterTemplateData;
		}

		protected override TaxMasterTemplateData Handle(Request request)
		{
			return Convert(request.TemplateData, request.Case);
		}
	}
}