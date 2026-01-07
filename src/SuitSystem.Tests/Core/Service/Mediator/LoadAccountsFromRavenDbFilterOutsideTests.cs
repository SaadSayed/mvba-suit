using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class LoadAccountsFromRavenDbFilterOutsideTests : IntegrationTestBase
	{
		[TestFixture]
		public class When_asked_to_ExcludeNonDelinquentTaxRecords
		{
			[Test][Retry(2)]
			public void Given_an_account_with_a_tax_record_where_the_delinquency_date_is_equal_to_the_comparison_date__should_not_remove_the_tax_record()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							DelinquencyDate = new DateTime(2017, 05, 31)
						}
					}
				};
				var currentMonth = new DateTime(2017, 5, 31);
				var result = LoadAccountsFromRavenDbFilterOutside.ExcludeNonDelinquentTaxRecords(account, currentMonth);
				result.TaxRecords.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_an_account_with_a_tax_record_where_the_delinquency_date_is_greater_than_the_comparison_date__should_remove_the_tax_record()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							DelinquencyDate = new DateTime(2017, 06, 13)
						}
					}
				};
				var currentMonth = new DateTime(2017, 5, 31);
				var result = LoadAccountsFromRavenDbFilterOutside.ExcludeNonDelinquentTaxRecords(account, currentMonth);
				result.TaxRecords.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_an_account_with_a_tax_record_where_the_delinquency_date_is_less_than_to_the_comparison_date__should_not_remove_the_tax_record()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							DelinquencyDate = new DateTime(2017, 05, 30)
						}
					}
				};
				var currentMonth = new DateTime(2017, 5, 31);
				var result = LoadAccountsFromRavenDbFilterOutside.ExcludeNonDelinquentTaxRecords(account, currentMonth);
				result.TaxRecords.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_is_set_to_Exclude__should_exclude_non_delinquent_tax_records()
			{
				var queryModel = new SubstantialListQueryModel
				{
					NonDelinquent = Option_IncludeExclude.Exclude
				};
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							DelinquencyDate = new DateTime(2017, 06, 13)
						}
					}
				};
				var currentMonth = new DateTime(2017, 5, 31);
				var result = LoadAccountsFromRavenDbFilterOutside.ExcludeNonDelinquentTaxRecords(queryModel, new[] { account }, currentMonth).ToList();
				result.Count.ShouldBeEqualTo(1);
				var first = result.First();
				first.TaxRecords.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_is_set_to_Include__should_include_non_delinquent_tax_records()
			{
				var queryModel = new SubstantialListQueryModel
				{
					NonDelinquent = Option_IncludeExclude.Include
				};
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							DelinquencyDate = new DateTime(2017, 06, 13)
						}
					}
				};
				var currentMonth = new DateTime(2017, 5, 31);
				var result = LoadAccountsFromRavenDbFilterOutside.ExcludeNonDelinquentTaxRecords(queryModel, new[] { account }, currentMonth).ToList();
				result.Count.ShouldBeEqualTo(1);
				var first = result.First();
				first.TaxRecords.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_GetDelinquencyDate
		{
			[Test][Retry(2)]
			public void Given_a_letter_date_is_not_null__should_return_the_letter_date()
			{
				var letterDate = new DateTime(2017, 6, 19);
				var firstTaxCalcMonth = new DateTime(2017, 6, 2);
				var result = LoadAccountsFromRavenDbFilterOutside.GetDelinquencyDate(letterDate, firstTaxCalcMonth);
				result.ShouldBeEqualTo(letterDate);
			}

			[Test][Retry(2)]
			public void Given_a_letter_date_is_null__should_return_the_last_day_of_the_first_tax_calc_month()
			{
				DateTime? letterDate = null;
				var firstTaxCalcMonth = new DateTime(2017, 6, 2);
				// ReSharper disable once ExpressionIsAlwaysNull
				var result = LoadAccountsFromRavenDbFilterOutside.GetDelinquencyDate(letterDate, firstTaxCalcMonth);
				result.ShouldBeEqualTo(new DateTime(2017, 6, 30));
			}
		}

		[TestFixture]
		public class When_asked_to_IncludeSelectedNonClientSubjurisdictions
		{
			[Test][Retry(2)]
			public void Given_an_account_where_NonClientTaxRecords_is_empty__should_not_change_the_tax_records()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord()
					},
					NonClientTaxRecords = new List<TaxRecord>()
				};
				var selectedSubjurisdictionCodes = new HashSet<string>
				{
					"L001_ABC"
				};
				var result = LoadAccountsFromRavenDbFilterOutside.IncludeSelectedNonClientSubjurisdictions(account, selectedSubjurisdictionCodes);
				result.TaxRecords.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_an_account_where_NonClientTaxRecords_is_not_empty_and_selected_subjurisdictions_contains_matching_subjurisdiction_codes__should_copy_tax_records_with_matching_subjurisdiction_codes_to_TaxRecords()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = "L001_AAA"
						}
					},
					NonClientTaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = "L001_BBB"
						},
						new TaxRecord
						{
							SubjurisdictionKey = "L001_CCC"
						}
					}
				};
				var selectedSubjurisdictionCodes = new HashSet<string>
				{
					"L001_CCC"
				};
				var result = LoadAccountsFromRavenDbFilterOutside.IncludeSelectedNonClientSubjurisdictions(account, selectedSubjurisdictionCodes);
				result.TaxRecords.Count.ShouldBeEqualTo(2);
				result.TaxRecords.Count(x => x.SubjurisdictionKey == "L001_AAA").ShouldBeEqualTo(1);
				result.TaxRecords.Count(x => x.SubjurisdictionKey == "L001_CCC").ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_an_account_where_NonClientTaxRecords_is_not_empty_but_selected_subjurisdictions_does_not_contain_matching_subjurisdiction_codes__should_not_change_the_tax_records()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = "L001_AAA"
						}
					},
					NonClientTaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = "L001_BBB"
						}
					}
				};
				var selectedSubjurisdictionCodes = new HashSet<string>
				{
					"L001_CCC"
				};
				var result = LoadAccountsFromRavenDbFilterOutside.IncludeSelectedNonClientSubjurisdictions(account, selectedSubjurisdictionCodes);
				result.TaxRecords.Count.ShouldBeEqualTo(1);
				result.TaxRecords.First().SubjurisdictionKey.ShouldBeEqualTo("L001_AAA");
			}

			[Test][Retry(2)]
			public void Given_an_account_where_NonClientTaxRecords_is_not_empty_but_selected_subjurisdictions_is_empty__should_not_change_the_tax_records()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = "L001_AAA"
						}
					},
					NonClientTaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = "L001_BBB"
						}
					}
				};
				var selectedSubjurisdictionCodes = new HashSet<string>();
				var result = LoadAccountsFromRavenDbFilterOutside.IncludeSelectedNonClientSubjurisdictions(account, selectedSubjurisdictionCodes);
				result.TaxRecords.Count.ShouldBeEqualTo(1);
				result.TaxRecords.First().SubjurisdictionKey.ShouldBeEqualTo("L001_AAA");
			}

			[Test][Retry(2)]
			public void Given_an_account_where_NonClientTaxRecords_is_null__should_not_change_the_tax_records()
			{
				var account = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord()
					},
					NonClientTaxRecords = null
				};
				var selectedSubjurisdictionCodes = new HashSet<string>
				{
					"L001_ABC"
				};
				var result = LoadAccountsFromRavenDbFilterOutside.IncludeSelectedNonClientSubjurisdictions(account, selectedSubjurisdictionCodes);
				result.TaxRecords.Count.ShouldBeEqualTo(1);
			}
		}
	}
}