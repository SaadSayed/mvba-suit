using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Suits.Answer
{
	public class ServiceContact : IServiceContact
	{
		public IAddress Address { get; set; }
		public string Email { get; set; }
		public string FirmID { get; set; }
		public string FirmName { get; set; }
		public string FirstName { get; set; }
		public bool IsPublic { get; set; }
		public string LastName { get; set; }
		public string MiddleName { get; set; }
		public string PhoneNumber { get; set; }
		public string ServiceContactID { get; set; }
	}
}