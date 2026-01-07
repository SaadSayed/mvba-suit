using System.Threading.Tasks;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using Rhino.Mocks;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using CaseFee = SuitSystem.Core.Domain.CaseFee;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TitleResearchFeesSummaryConverterTests
	{
		[TestFixture]
		public class When_asked_to_sum_up_taxes_grouped_by_jurisdiction
		{
			private string _address;
			private IMediator _mediator;
			private Case _case;
			private CaseFee _caseFee;
			private ContactDetails _contactDetails;
			private ConvertToTitleResearchFeeSummaryModelForTemplates _converter;
			private string _jurisdictionName;
			private Address _mailingAddress;
			private string _name;
			private TitleResearchFeeSummaryModelForTemplates _result;
			private TractPropertyAccount _tractPropertyAccount1;
			private TractPropertyAccount _tractPropertyAccount2;

			[SetUp]
			public void BeforeEachTest()
			{
				var automocker = new RhinoAutoMocker<ConvertToTitleResearchFeeSummaryModelForTemplates>();
				_mediator = automocker.Get<IMediator>();
				_converter = automocker.ClassUnderTest;
			}

			[TearDown]
			public void AfterEachTest()
			{
				_mediator.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_at_least_one_jurisdiction_that_collects_title_research_fee()
			{
				Test.Given(_converter)
					.When(Asked_to_get_taxes_by_jurisdictions)
					.With(A_case_with_one_jurisdiction_that_collects_title_research_fee)
					.Expect(Call_to_convert_address_to_contact_details)
					.Should(Return_title_research_summary)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_no_jurisdiction_that_collects_title_research_fee()
			{
				Test.Given(_converter)
					.When(Asked_to_get_taxes_by_jurisdictions)
					.With(A_case_with_no_jurisdiction_that_collects_title_research_fee)
					.Should(Return_title_research_summary)
					.Verify();
			}

			private void A_case_with_no_jurisdiction_that_collects_title_research_fee()
			{
				_case = new Case();
				var tract = new Tract
					{
						Id = 1,
						AccountNumber = "A1"
					};

				_mailingAddress = new Address
					{
						Street = "700 Jeffrey Way"
					};
				_jurisdictionName = "J1";
				_tractPropertyAccount1 = new TractPropertyAccount
					{
						Id = 2,
						AccountNumber = "A2",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								CollectsTitleResearchFee = false
							}
					};
				tract.TractPropertyAccounts.Add(_tractPropertyAccount1);
				_tractPropertyAccount2 = new TractPropertyAccount
					{
						Id = 3,
						AccountNumber = "A3",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								CollectsTitleResearchFee = false
							}
					};
				tract.TractPropertyAccounts.Add(_tractPropertyAccount2);

				_case.Tracts.Add(tract);
				_caseFee = new CaseFee
					{
						Amount = 100.0m,
						Type = SuitCaseFeeType.TitleResearchFee,
						Paid = true
					};
				_case.CaseFees.Add(_caseFee);

				_name = SystemDefaults.CompanyName;
				_address = SystemDefaults.CompanyMailingAddress;
			}

			private void A_case_with_one_jurisdiction_that_collects_title_research_fee()
			{
				_case = new Case();
				var tract = new Tract
					{
						Id = 1,
						AccountNumber = "A1"
					};

				_mailingAddress = new Address
					{
						Street = "700 Jeffrey Way"
					};
				_jurisdictionName = "J1";
				_tractPropertyAccount1 = new TractPropertyAccount
					{
						Id = 2,
						AccountNumber = "A2",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								CollectsTitleResearchFee = true
							}
					};
				tract.TractPropertyAccounts.Add(_tractPropertyAccount1);
				_tractPropertyAccount2 = new TractPropertyAccount
					{
						Id = 3,
						AccountNumber = "A3",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								CollectsTitleResearchFee = true
							}
					};
				tract.TractPropertyAccounts.Add(_tractPropertyAccount2);

				_case.Tracts.Add(tract);

				_caseFee = new CaseFee
					{
						Amount = 100.0m,
						Type = SuitCaseFeeType.TitleResearchFee,
						Paid = true
					};
				_case.CaseFees.Add(_caseFee);

				_name = _jurisdictionName;
				_address = _mailingAddress.FormatUsingCommaSeparator();
			}

			private void Asked_to_get_taxes_by_jurisdictions()
			{
				_result = _converter.Convert(_case);
			}

			private void Call_to_convert_address_to_contact_details()
			{
				_contactDetails = new ContactDetails
					{
						Street = "700 Jeffrey Way"
					};

				_mediator.Expect(x => x.Send(new ConvertAddressToContactDetails.Request(_mailingAddress))).IgnoreArguments().Return(Task.FromResult(_contactDetails));
			}

			private void Return_title_research_summary()
			{
				_result.Name.ShouldBeEqualTo(_name);
				_result.MailingAddress.ShouldBeEqualTo(_address);
				_result.TotalAmountDue.ShouldBeEqualTo(_caseFee.Amount);
				_result.Paid.ShouldBeEqualTo(_caseFee.Paid);
				_result.HasValue.ShouldBeEqualTo(_caseFee.Amount > 0);
			}
		}
	}
}