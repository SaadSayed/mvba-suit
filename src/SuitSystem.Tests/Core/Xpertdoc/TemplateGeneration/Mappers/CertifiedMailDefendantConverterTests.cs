using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

using System.Linq;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class CertifiedMailDefendantConverterTests
	{
		[TestFixture]
		public class When_asked_to_get_a_list_of_defendants_for_certified_mail : IntegrationTestBase
		{
			private const bool UseMailingAddress = true;
			private ConvertDefendantsToCertifiedMailModelForTemplatesList _certifiedMailDefendantConverter;
			private ContactDetails _contactDetails;
			private Defendant _defendant;
			private List<Defendant> _defendants;
			private CertifiedMailModelForTemplates _expectedResult;
			private CertifiedMailModelForTemplates _result;
			private List<CertifiedMailModelForTemplates> _results;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_certifiedMailDefendantConverter = IoCUtility.GetInstance<ConvertDefendantsToCertifiedMailModelForTemplatesList>();

				_contactDetails = new ContactDetails
					{
						Street = "Some Street",
						CountryName = Country.UnitedStates.Description,
						City = "Round Rock"
					};
			}


			[Test][Retry(2)]
			public void Given_a_defendant_and_useMailingAddress_set_to_true()
			{
				Test.Given(_certifiedMailDefendantConverter)
					.When(Asked_to_convert_to_certified_mail_defendant_with_useMailingAddress_set_to_true)
					.With(Valid_defendant_and_useMailingAddress_set_to_true)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_and_useMailingAddress_set_to_false()
			{
				Test.Given(_certifiedMailDefendantConverter)
					.When(Asked_to_convert_to_certified_mail_defendant_with_useMailingAddress_set_to_false)
					.With(Valid_defendant_and_useMailingAddress_set_to_false)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_of_defendants()
			{
				Test.Given(_certifiedMailDefendantConverter)
					.When(Asked_to_get_a_list_of_defendants_for_certified_mail)
					.With(A_list_of_defendants)
					.Should(Return_a_list_of_defendants_grouped_by_case_for_certified_mail_with_page_break_after_each_case)
					.Verify();
			}

			private void A_list_of_defendants()
			{
				var case1 = new Case
					{
						Id = 1
					};
				var case2 = new Case
					{
						Id = 2
					};
				var case3 = new Case
					{
						Id = 3
					};
				_defendants = new List<Defendant>
					{
						new Defendant
							{
								Id = 1,
								Name = "Name1",
								Case = case1
							},
						new Defendant
							{
								Id = 2,
								Name = "Name2",
								Case = case1
							},
						new Defendant
							{
								Id = 3,
								Name = "Name3",
								Case = case2
							},
						new Defendant
							{
								Id = 4,
								Name = "Name4",
								Case = case2
							},
						new Defendant
							{
								Id = 5,
								Name = "Name5",
								Case = case3
							},
						new Defendant
							{
								Id = 6,
								Name = "Name6",
								Case = case3
							}
					};
			}

			private void Asked_to_convert_to_certified_mail_defendant_with_useMailingAddress_set_to_true()
			{
				_result = _certifiedMailDefendantConverter.Convert(_defendant, true, true);
			}

			private void Asked_to_convert_to_certified_mail_defendant_with_useMailingAddress_set_to_false()
			{
				_result = _certifiedMailDefendantConverter.Convert(_defendant, false, true);
			}

			private void Asked_to_get_a_list_of_defendants_for_certified_mail()
			{
				_results = _certifiedMailDefendantConverter.Convert(_defendants, UseMailingAddress, true).ToList();
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<CertifiedMailModelForTemplates>();
				var mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void Return_a_list_of_defendants_grouped_by_case_for_certified_mail_with_page_break_after_each_case()
			{
				_results.Count.ShouldBeEqualTo(6);
				_results[0].AddPageBreakForDefendantsGroupedByCase.ShouldBeFalse();
				_results[1].AddPageBreakForDefendantsGroupedByCase.ShouldBeTrue();
				_results[2].AddPageBreakForDefendantsGroupedByCase.ShouldBeFalse();
				_results[3].AddPageBreakForDefendantsGroupedByCase.ShouldBeTrue();
				_results[4].AddPageBreakForDefendantsGroupedByCase.ShouldBeFalse();
				_results[5].AddPageBreakForDefendantsGroupedByCase.ShouldBeTrue();
			}

			private void Valid_defendant_and_useMailingAddress_set_to_true()
			{
				_defendant = new Defendant
					{
						Name = "Name1",
						Case = new Case
							{
								CauseNumber = "C1234",
								PlaintiffStyling = "Plaintiff Styling",
								DefendantStyling = "Defendant Styling"
							},
						MailingAddress = _contactDetails.MapTo<AddressWithCountry>()
					};
				// ReSharper disable once PossibleNullReferenceException
				_defendant.MailingAddress.CountryType = Country.UnitedStates;

				_expectedResult = new CertifiedMailModelForTemplates
					{
						Name = _defendant.Name,
						HasServiceParty = false,
						ServicePartyDescription = "",
						CauseNumber = _defendant.Case.CauseNumber,
						DefendantStyling = _defendant.Case.DefendantStyling,
						PlaintiffStyling = _defendant.Case.PlaintiffStyling,
						Address = _contactDetails
					};
			}

			private void Valid_defendant_and_useMailingAddress_set_to_false()
			{
				_defendant = new Defendant
					{
						Name = "Name1",
						ServiceType = ServiceType.PersonalService,
						ServiceParty = "CT Corporation",
						ServicePartyType = ServicePartyType.RegisteredAgent,
						Case = new Case
							{
								CauseNumber = "C1234",
								PlaintiffStyling = "Plaintiff Styling",
								DefendantStyling = "Defendant Styling"
							},
						ServiceAddress = _contactDetails.MapTo<AddressWithCountryAndCounty>(),
                        DefendantType = SuitDefendantType.Individual
                };

				_expectedResult = new CertifiedMailModelForTemplates
					{
						Name = _defendant.GetDescription().ToString(),
						HasServiceParty = true,
						ServicePartyDescription = "CT Corporation, Registered Agent",
						CauseNumber = _defendant.Case.CauseNumber,
						DefendantStyling = _defendant.Case.DefendantStyling,
						PlaintiffStyling = _defendant.Case.PlaintiffStyling,
						Address = _contactDetails
					};
			}
		}
	}
}