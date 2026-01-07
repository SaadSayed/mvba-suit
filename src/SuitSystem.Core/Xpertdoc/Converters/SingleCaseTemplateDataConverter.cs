using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	public interface ISingleCaseTemplateDataConverter
	{
		[NotNull]
		T Convert<T>([NotNull] TemplateData.TemplateData templateData, [NotNull] SelectedData selectedData) where T : new();
	}

	[UsedImplicitly]
	public class SingleCaseTemplateDataConverter : ISingleCaseTemplateDataConverter
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SingleCaseTemplateDataConverter(
			IRepository repository, 
			ISaveService saveService,
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public T Convert<T>(TemplateData.TemplateData templateData, SelectedData selectedData) where T : new()
		{
			selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(_mediator);
			if (!(selectedData.Case is null))
			{
				selectedData.CaseAttorneyLookup.Populate(templateData.SigningAttorney, templateData.SecondaryAttorney, templateData.IncludeSignature, templateData.DefendantAttorneys, templateData.DocumentSelectionType, selectedData.Case, selectedData.DocumentType);
			}

			var xpertdocTemplateData = new T();
			_mediator.Publish(new MapTemplateDataRequest(xpertdocTemplateData, templateData, selectedData)).Wait();
			return xpertdocTemplateData;
		}
	}
}