namespace SuitSystem.Accumail.Common.AccuMail
{
	public class AccuMailedAddressWithDeliveryPointAndCheckDigit
	{
		public const int ErrorCode = -1;

		public int AccuMailReturnCode { get; set; }
		public string City { get; set; }
		public string Company { get; set; }
		public string CountyName { get; set; }
		public string DeliveryPoint { get; set; }
		public string CheckDigit { get; set; }

		public bool IsValid => AccuMailReturnCode == 0;

		public string Name { get; set; }
		public string State { get; set; }
		public string Street { get; set; }
		public string ZipCode { get; set; }
		public string ZipPlus { get; set; }
	}
}