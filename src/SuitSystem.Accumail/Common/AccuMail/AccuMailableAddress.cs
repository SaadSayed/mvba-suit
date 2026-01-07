namespace SuitSystem.Accumail.Common.AccuMail
{
	public interface IAccuMailableAddress
	{
		string City { get; }
		string Company { get; }
		string Name { get; }
		string State { get; }
		string Street { get; }
		string ZipCode { get; }
		string ZipPlus { get; }
	}

	public class AccuMailableAddress : IAccuMailableAddress
	{
		public string City { get; set; }
		public string Company { get; set; }
		public string Name { get; set; }
		public string State { get; set; }
		public string Street { get; set; }
		public string ZipCode { get; set; }
		public string ZipPlus { get; set; }
	}
}