using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ClientNoticeStatusType : NamedConstant<ClientNoticeStatusType>
	{
		public static readonly ClientNoticeStatusType NoTaxes = new ClientNoticeStatusType("notaxes", "No Taxes", 3);
		public static readonly ClientNoticeStatusType TaxesReceived = new ClientNoticeStatusType("taxesowed", "Taxes Owed", 2);
		[DefaultKey]
		public static readonly ClientNoticeStatusType Unknown = new ClientNoticeStatusType("unknown", "Unknown", 1);

		private ClientNoticeStatusType(string key, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }
	}
}