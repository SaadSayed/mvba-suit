using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using Rhino.Mocks;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class CertifiedMailAttorneyConverterTests
	{
		[TestFixture]
		public class When_asked_to_get_a_list_of_attorneys_for_certified_mail
		{
			private Address _address;
			private IMediator _mediator;
			private CaseAttorney _caseAttorney;
			private List<CaseAttorney> _caseAttorneys;
			private ConvertAttorneysToCertifiedMailModelForTemplatesList _certifiedMailAttorneyConverter;
			private ContactDetails _contactDetails;
			private CertifiedMailModelForTemplates _expectedResult;
			private CertifiedMailModelForTemplates _result;
			private List<CertifiedMailModelForTemplates> _results;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<ConvertAttorneysToCertifiedMailModelForTemplatesList>();
				_mediator = mocker.Get<IMediator>();
				_certifiedMailAttorneyConverter = mocker.ClassUnderTest;

				_address = new Address();
				_contactDetails = new ContactDetails
					{
						Street = "Some Street"
					};
			}

			[TearDown]
			public void AfterEachTest()
			{
				_mediator.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_a_list_of_attorneys()
			{
				Test.Given(_certifiedMailAttorneyConverter)
					.When(Asked_to_get_a_list_of_attorneys_for_certified_mail)
					.With(A_list_of_case_attorneys)
					.Expect(Convert_address_to_contact_details)
					.Should(Return_a_list_of_attorneys_grouped_by_case_for_certified_mail_with_page_break_after_each_case)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_attorney()
			{
				Test.Given(_certifiedMailAttorneyConverter)
					.When(Asked_to_convert_to_certified_mail_attorney)
					.With(Valid_case_attorney)
					.Expect(Convert_address_to_contact_details)
					.Should(Map_the_values)
					.Verify();
			}

			private void A_list_of_case_attorneys()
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
				_caseAttorneys = new List<CaseAttorney>
					{
						new CaseAttorney
							{
								Attorney = new NonMvbaAttorney
									{
										Name = "Name1"
									},
								Case = case1
							},
						new CaseAttorney
							{
								Attorney = new NonMvbaAttorney
									{
										Name = "Name2"
									},
								Case = case1
							},
						new CaseAttorney
							{
								Attorney = new NonMvbaAttorney
									{
										Name = "Name3"
									},
								Case = case2
							},
						new CaseAttorney
							{
								Attorney = new NonMvbaAttorney
									{
										Name = "Name4"
									},
								Case = case2
							},
						new CaseAttorney
							{
								Attorney = new NonMvbaAttorney
									{
										Name = "Name5"
									},
								Case = case3
							}
						,
						new CaseAttorney
							{
								Attorney = new NonMvbaAttorney
									{
										Name = "Name6"
									},
								Case = case3
							}
					};
			}

			private void Asked_to_convert_to_certified_mail_attorney()
			{
				_result = _certifiedMailAttorneyConverter.Convert(_caseAttorney.Attorney, _caseAttorney.Case);
			}

			private void Asked_to_get_a_list_of_attorneys_for_certified_mail()
			{
				_results = _certifiedMailAttorneyConverter.Convert(_caseAttorneys).ToList();
			}

			private void Convert_address_to_contact_details()
			{
				_mediator.Expect(x => x.Send(new ConvertAddressToContactDetails.Request(_address))).IgnoreArguments().Return(Task.FromResult(_contactDetails));
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<CertifiedMailModelForTemplates>();
				var mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void Return_a_list_of_attorneys_grouped_by_case_for_certified_mail_with_page_break_after_each_case()
			{
				_results.Count.ShouldBeEqualTo(6);
				_results[0].AddPageBreakForDefendantsGroupedByCase.ShouldBeFalse();
				_results[1].AddPageBreakForDefendantsGroupedByCase.ShouldBeTrue();
				_results[2].AddPageBreakForDefendantsGroupedByCase.ShouldBeFalse();
				_results[3].AddPageBreakForDefendantsGroupedByCase.ShouldBeTrue();
				_results[4].AddPageBreakForDefendantsGroupedByCase.ShouldBeFalse();
				_results[5].AddPageBreakForDefendantsGroupedByCase.ShouldBeTrue();
			}

			private void Valid_case_attorney()
			{
				_caseAttorney = new CaseAttorney
					{
						Attorney = new NonMvbaAttorney
							{
								Name = "Name1"
							},
						Case = new Case
							{
								CauseNumber = "C1234",
								PlaintiffStyling = "Plaintiff Styling",
								DefendantStyling = "Defendant Styling"
							}
					};

				_expectedResult = new CertifiedMailModelForTemplates
					{
						Name = $"{_caseAttorney.Attorney.Name}, Attorney at Law",
						CauseNumber = _caseAttorney.Case.CauseNumber,
						DefendantStyling = _caseAttorney.Case.DefendantStyling,
						PlaintiffStyling = _caseAttorney.Case.PlaintiffStyling,
						Address = _contactDetails
					};
			}
		}
	}
}