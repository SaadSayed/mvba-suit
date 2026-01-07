using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSalesOfficer : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapSalesOfficer(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveSalesOfficer t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var salesOfficer = !(selectedData.Sale is null) ? selectedData.Sale.SaleOfficer : templateData.SaleOfficer;
			if (salesOfficer is null)
			{
				t.SalesOfficer = "SALES OFFICER NOT SPECIFIED";
				t.SalesOfficerName = "SALES OFFICER NOT SPECIFIED";
				t.SalesOfficerAddress = new ContactDetails();
			}
			else
			{
				t.SalesOfficer = salesOfficer.LawOfficerType.Description;
				t.SalesOfficerName = salesOfficer.Name;
				t.SalesOfficerAddress = _mediator.Send(new ConvertToContactDetails.Request(salesOfficer.Address, salesOfficer.Phone, salesOfficer.Fax)).Result;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSalesOfficer;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData, notification.SelectedData);
		}
	}
}