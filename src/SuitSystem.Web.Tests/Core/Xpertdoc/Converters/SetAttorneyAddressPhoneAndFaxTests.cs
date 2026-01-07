using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public class SetAttorneyAddressPhoneAndFaxTests
	{
		[TestFixture]
		public class When_asked_to_set_attorney_address_info : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_the_Attorney_Jurisdiction_does_not_have_a_Branch_but_the_Attorney_has_an_Office__should_use_the_Office_info()
			{
				var jurisdiction = new Jurisdiction
				{
					BranchOffice = null
				};
				var source = new Attorney
				{
					Office = new Office
					{
						MailingAddress = new Address
						{
							Street = "P.O. Box 1269",
							City = "Round Rock",
							State = State.Texas,
							ZipCode = "78680",
							ZipPlus = "1269"
						},
						PhoneNumber = new Phone{Number = "(940) 387-7475"},
						FaxPhoneNumber = new Phone{Number = "(940) 380-1311"}
					},
					Phone = new Phone { Number = "(512) 323-3200" }
				};
				var attorney = new AttorneyModelForTemplates();
				var mediator = IoCUtility.GetInstance<IMediator>();
				mediator.Send(new SetAttorneyAddressPhoneAndFax.Request(jurisdiction, attorney, source)).Wait();
				attorney.Address.Street.ShouldBeEqualTo(source.Office.MailingAddress.Street);

				// sets Phone & Fax on attorney's Address from the ** Office ** info
				attorney.Address.PhoneNumber.ShouldBeEqualTo(source.Office.PhoneNumber.ToString());
				attorney.Address.FaxNumber.ShouldBeEqualTo(source.Office.FaxPhoneNumber.ToString());

				// but sets Phone & Fax on Attorney from the Attorney info
				attorney.PhoneNumber.ShouldBeEqualTo(source.Phone.ToString());
				attorney.FaxNumber.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_the_Attorney_Jurisdiction_has_a_Branch_AND_the_Attorney_has_an_Office__should_use_the_Branch_info()
			{
				var jurisdiction = new Jurisdiction
				{
					BranchOffice = new Office
					{
						MailingAddress = new Address
						{
							Street = "P.O. Box 1277",
							City = "Denton",
							State = State.Texas,
							ZipCode = "76202",
							ZipPlus = "1277"
						},
						PhoneNumber = new Phone{Number = "(940) 387-7475"},
						FaxPhoneNumber = new Phone{Number = "(940) 380-1311"}
					}
				};
				var source = new Attorney
				{
					Office = new Office
					{
						MailingAddress = new Address
						{
							Street = "P.O. Box 1269",
							City = "Round Rock",
							State = State.Texas,
							ZipCode = "78680",
							ZipPlus = "1269"
						}
						// note: no Office phone to detect null references
					},
					Phone = new Phone { Number = "(512) 323-3200" }
				};
				var attorney = new AttorneyModelForTemplates();
				var mediator = IoCUtility.GetInstance<IMediator>();
				mediator.Send(new SetAttorneyAddressPhoneAndFax.Request(jurisdiction, attorney, source)).Wait();
				attorney.Address.Street.ShouldBeEqualTo(jurisdiction.BranchOffice.MailingAddress.Street);

				// sets Phone & Fax on attorney's Address from the ** Branch ** info
				attorney.Address.PhoneNumber.ShouldBeEqualTo(jurisdiction.BranchOffice.PhoneNumber.ToString());
				attorney.Address.FaxNumber.ShouldBeEqualTo(jurisdiction.BranchOffice.FaxPhoneNumber.ToString());

				// but sets Phone & Fax on Attorney from the Attorney info
				attorney.PhoneNumber.ShouldBeEqualTo(source.Phone.ToString());
				attorney.FaxNumber.ShouldBeEqualTo("");
			}
		}
	}
}
