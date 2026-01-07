using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapTemplateDataRequest : INotification
	{
		public dynamic Target { get; }
		public TemplateData.TemplateData TemplateData { get; }
		public SelectedData SelectedData { get; }

		public MapTemplateDataRequest(dynamic target, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Target = target;
			TemplateData = templateData;
			SelectedData = selectedData;
		}
	}
}