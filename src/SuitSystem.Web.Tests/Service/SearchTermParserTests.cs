using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service
{
	[UsedImplicitly]
	public class SearchTermParserTests
	{
		[TestFixture]
		public class When_asked_to_parse_search_sale_and_setting_terms : SubcutaneousIntegrationTestBase
		{
			private SearchList _actualResult;
			private List<County> _counties;
			private List<string> _entries;
			private string _inputMonth;
			private Month _outputMonth;
			private int? _outputMonthNumber;
			private int? _outputYear;
			private ParseSaleOrSettingSearchTerms _parser;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_entries = new List<string>();
				_parser = IoCUtility.GetInstance<ParseSaleOrSettingSearchTerms>();
				_actualResult = new SearchList();

				_counties = new List<County>();
			}

			[Test][Retry(2)]
			public void Should_search_with_county_and_month()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_county_and_month)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_county_and_year()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_county_and_year)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_county_only()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_county_only)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_county_year_and_month()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_county_year_and_month)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_month_and_year()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_month_and_year)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_month_county_and_year()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_month_county_and_year)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_month_only()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_month_only)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_year_month_county()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_year_month_and_county)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_search_with_year_only()
			{
				Test.Given(_parser)
					.When(Asked_to_parse_setting_terms)
					.With(Search_with_year_only)
					.Should(Return_search_results)
					.Verify();
			}

			private void Asked_to_parse_setting_terms()
			{
				_actualResult = _parser.Parse(_entries);
			}

			private void Return_search_results()
			{
				_actualResult.County.ShouldBeEqualTo(_counties.FirstOrDefault());
				_actualResult.Year.ShouldBeEqualTo(_outputYear);
				_actualResult.Month.ShouldBeEqualTo(_outputMonthNumber);
			}

			private void Search_with_county_and_month()
			{
				_entries.Add("Anderson");
                var county = IoCUtility.GetInstance<IMediator>().TryGetCounty("Anderson") ?? new County
                {
                    Name = "Anderson"
                };
                _counties.Add(county);
				IoCUtility.GetInstance<IRepository>().Save(county);
				_inputMonth = "April";
				_entries.Add(_inputMonth);
				_outputMonth = new Month(4, "April");
				_outputMonthNumber = _outputMonth.MonthNumber;
				_outputYear = null;
			}

			private void Search_with_county_and_year()
			{
				_entries.Add("Anderson");
                var county = IoCUtility.GetInstance<IMediator>().TryGetCounty("Anderson") ?? new County
                {
                    Name = "Anderson"
                };
                _counties.Add(county);
                IoCUtility.GetInstance<IRepository>().Save(county);
                _outputYear = 2012;
				_entries.Add(_outputYear.ToString());
				_outputMonthNumber = null;
			}

			private void Search_with_county_only()
			{
				_inputMonth = null;
				_outputMonth = null;
				_outputMonthNumber = null;
				_outputYear = null;
				_entries.Add("Anderson");
                var county = IoCUtility.GetInstance<IMediator>().TryGetCounty("Anderson") ?? new County
                {
                    Name = "Anderson"
                };
                _counties.Add(county);
                IoCUtility.GetInstance<IRepository>().Save(county);

            }

			private void Search_with_county_year_and_month()
			{
				_entries.Add("Anderson");
                var county = IoCUtility.GetInstance<IMediator>().TryGetCounty("Anderson") ?? new County
                {
                    Name = "Anderson"
                };
                _counties.Add(county);
                IoCUtility.GetInstance<IRepository>().Save(county);
                _outputYear = 2012;
				_entries.Add(_outputYear.ToString());

				_inputMonth = "April";
				_entries.Add(_inputMonth);
				_outputMonth = new Month(4, "April");
				_outputMonthNumber = _outputMonth.MonthNumber;
			}

			private void Search_with_month_and_year()
			{
				_inputMonth = "April";
				_entries.Add(_inputMonth);
				_outputMonth = new Month(4, "April");
				_outputMonthNumber = _outputMonth.MonthNumber;

				_outputYear = 2012;
				_entries.Add(_outputYear.ToString());
			}

			private void Search_with_month_county_and_year()
			{
				_inputMonth = "April";
				_entries.Add(_inputMonth);
				_outputMonth = new Month(4, "April");
				_outputMonthNumber = _outputMonth.MonthNumber;

				_entries.Add("Anderson");
                var county = IoCUtility.GetInstance<IMediator>().TryGetCounty("Anderson") ?? new County
                {
                    Name = "Anderson"
                };
                _counties.Add(county);
                IoCUtility.GetInstance<IRepository>().Save(county);

                _outputYear = 2012;
				_entries.Add(_outputYear.ToString());
			}

			private void Search_with_month_only()
			{
				_outputYear = null;
				_inputMonth = "April";
				_outputMonth = new Month(4, "April");
				_outputMonthNumber = _outputMonth.MonthNumber;
				_entries.Add(_inputMonth);
			}

			private void Search_with_year_month_and_county()
			{
				_outputYear = 2012;
				_entries.Add(_outputYear.ToString());

				_inputMonth = "April";
				_entries.Add(_inputMonth);
				_outputMonth = new Month(4, "April");
				_outputMonthNumber = _outputMonth.MonthNumber;

				_entries.Add("Anderson");
                var county = IoCUtility.GetInstance<IMediator>().TryGetCounty("Anderson") ?? new County
                {
                    Name = "Anderson"
                };
                _counties.Add(county);
                IoCUtility.GetInstance<IRepository>().Save(county);
            }

			private void Search_with_year_only()
			{
				_outputYear = 2012;
				_outputMonthNumber = null;
				_entries.Add(_outputYear.ToString());
			}
		}

		[TestFixture]
		public class When_asked_to_parse_search_terms
		{
			private List<string[]> _actualResult;
			private string _entry;
			private List<IList<string>> _expectedResult;
			private ParseSearchTerms _parser;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<ParseSearchTerms>();
				_parser = mocker.ClassUnderTest;
				_actualResult = new List<string[]>();
				_expectedResult = new List<IList<string>>();
			}

			[Test][Retry(2)]
			public void Given__SERVICE_LIFE_AND_CASUALTY__should_remove__AND()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms)
					.With(Service_life_and_casualty)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given__3_DASH_d_Oil_AMPERSAND_Gas__should_NOT_remove_the_DASH()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms)
					.With(query_3_DASH_d_Oil_AMPERSAND_Gas)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given__SERVICE_LIFE_OR_CASUALTY__should_remove__OR()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms)
					.With(Service_life_or_casualty)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_ignoreLastCommaSeparatedTermIfNotAllDigits_is__False__Should_NOT_remove_punctuation_from_words_and_all_words_after_first_comma()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms__false)
					.With(Search_query_for_embedded_punctuation__False)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_ignoreLastCommaSeparatedTermIfNotAllDigits_is__True__Should_remove_punctuation_from_words_and_all_words_after_first_comma()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms__true)
					.With(Search_query_for_embedded_punctuation__True)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_handle_individual_search_terms_quoted()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms)
					.With(Search_query_with_individual_search_term_quoted)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_handle_individual_words()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms)
					.With(Search_query_for_individual_words)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_remove_parts_after_the_first_comma_if_they_contain_no_letters()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms)
					.With(Search_query_for_embedded_punctuation_no_letters)
					.Should(Return_search_results)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_strip_if_quotes_cross_new_line()
			{
				Test.Given(_parser)
					.When(Asked_to_split_search_terms)
					.With(Search_query_for_quotes_across_new_line)
					.Should(Return_search_results)
					.Verify();
			}

			private void Asked_to_split_search_terms()
			{
				_actualResult = ParseSearchTerms.Parse(_entry);
			}

			private void Asked_to_split_search_terms__false()
			{
// ReSharper disable once RedundantArgumentDefaultValue
				_actualResult = ParseSearchTerms.Parse(_entry, false);
			}

			private void Asked_to_split_search_terms__true()
			{
				_actualResult = ParseSearchTerms.Parse(_entry, true);
			}

			private void Return_search_results()
			{
				_actualResult.Count.ShouldBeEqualTo(_expectedResult.Count);
				for (var i = 0; i < _actualResult.Count; i++)
				{
					var actual = _actualResult[i];
					var expected = _expectedResult[i];
					actual.ShouldContainAll(expected);
					expected.ShouldContainAll(actual);
				}
			}

			private void Search_query_for_embedded_punctuation__True()
			{
				_entry = "John-Boy & Mary's Place #6, L.L.C.";
				_expectedResult.Add(new[] { "John-Boy", "Mary's", "Place", "6" });
			}

			private void Search_query_for_embedded_punctuation__False()
			{
				_entry = "John-Boy & Mary's Place #6, L.L.C.";
				_expectedResult.Add(new[] { "John-Boy", "Mary's", "Place", "6*", "L.L.C." });
			}

			private void Search_query_for_embedded_punctuation_no_letters()
			{
				_entry = "10,407";
				_expectedResult.Add(new[] { "10*407" });
			}

			private void Search_query_for_individual_words()
			{
				_entry = "John Doe \n James Doe";
				_expectedResult.Add(new[] { "John", "Doe" });
				_expectedResult.Add(new[] { "James", "Doe" });
			}

			private void Search_query_for_quotes_across_new_line()
			{
				_entry = "\"John Doe \n James Doe\"";
				_expectedResult.Add(new[] { "John", "Doe" });
				_expectedResult.Add(new[] { "James", "Doe" });
			}

			private void Search_query_with_individual_search_term_quoted()
			{
				_entry = "\"John Doe\"\n\"James Doe\"";
				_expectedResult.Add(new[] { "\"John Doe\"" });
				_expectedResult.Add(new[] { "\"James Doe\"" });
			}

			private void Service_life_and_casualty()
			{
				_entry = "SERVICE LIFE AND CASUALTY";
				_expectedResult.Add(new[] { "SERVICE", "LIFE", "CASUALTY" });
			}
			private void query_3_DASH_d_Oil_AMPERSAND_Gas()
			{
				_entry = "3-d Oil & Gas";
				_expectedResult.Add(new[] { "3-d", "Oil", "Gas" });
			}

			private void Service_life_or_casualty()
			{
				_entry = "SERVICE LIFE OR CASUALTY";
				_expectedResult.Add(new[] { "SERVICE", "LIFE", "CASUALTY" });
			}
		}
	}
}