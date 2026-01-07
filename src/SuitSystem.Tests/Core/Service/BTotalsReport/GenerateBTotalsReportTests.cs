using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Collections;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.BTotalsReport;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.YearTotalsReport;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Tests.Core.Service.BTotalsReport
{
	[UsedImplicitly]
	public class GenerateBTotalsReportTests
	{
		[TestFixture]
		public class When_asked_to_GetBreakDownTotalsForSubjurisdiction
		{
			[Test][Retry(2)]
			public void Given_1_tax_record_for_the_requested_subjurisdiction_and_a_matching_selected_bucket__should_return_a_list_containing__1_priority_total_entry_for_the_requested_bucket_priority_having_values_from_the_tax_record__and__1_year_total_entry_for_the_requested_bucket_having_values_from_the_tax_record()
			{
				const string subjurisdictionKey = "7";
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2015
						}
					},
					AccountNumber = "a",
					JurisdictionKey = "1",
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
				};
				enterprisePropertyAccount.SetSuitCauseNumber("aaa", InformationSource.MVBA);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = GetBreakDownTotalsForSubjurisdiction(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(1);

				var yearTotalRow = result.Last();
				yearTotalRow.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				yearTotalRow.BaseTax.ShouldBeEqualTo(123.45m);
				yearTotalRow.IsTotal.ShouldBeFalse();
				yearTotalRow.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				yearTotalRow.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });
			}

			private static IEnumerable<BreakDownTotal> GetBreakDownTotalsForSubjurisdiction(string subjurisdictionKey, CachedEnumerable<GenerateBTotalsReport.BTotalsRow> bTotals, IReadOnlyCollection<BTotalsBucketType> priorities)
			{
				var priorityLookup = priorities
					.Select((x, i) => new
					{
						Index = i,
						x.Key
					})
					.ToDictionary(x => x.Key, x => x.Index);
				var descriptionLookup = priorities.ToDictionary(x => x.Key, x => x.Description);
				var breakDownTotals = GenerateBTotalsReport.GetBreakDownTotalsForSubjurisdiction(subjurisdictionKey, bTotals, priorityLookup, descriptionLookup);
				return breakDownTotals;
			}

			[Test][Retry(2)]
			public void Given_2_tax_records_in_1_property_account_for_the_requested_subjurisdiction_and_a_matching_selected_bucket__should_return_a_list_containing__1_priority_total_entry_for_the_requested_bucket_having_values_that_are_sums_for_the_tax_records__and__2_year_total_entries_for_the_requested_bucket_having_values_from_each_tax_record_respectively()
			{
				const string subjurisdictionKey = "7";
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2014
						},
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 543.21m,
							TaxYear = 2015
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "a",
					JurisdictionKey = "1"
				};
				enterprisePropertyAccount.SetSuitCauseNumber("bbb", InformationSource.MVBA);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = GetBreakDownTotalsForSubjurisdiction(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(2);

				var firstTaxRecordYear = result.First();
				firstTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				firstTaxRecordYear.BaseTax.ShouldBeEqualTo(123.45m);
				firstTaxRecordYear.TaxYear.ShouldBeEqualTo(2014);
				firstTaxRecordYear.IsTotal.ShouldBeFalse();
				firstTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				firstTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var secondTaxRecordYear = result.Last();
				secondTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				secondTaxRecordYear.BaseTax.ShouldBeEqualTo(543.21m);
				secondTaxRecordYear.TaxYear.ShouldBeEqualTo(2015);
				secondTaxRecordYear.IsTotal.ShouldBeFalse();
				secondTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				secondTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });
			}

			[Test][Retry(2)]
			public void Given_2_total_tax_records_for_different_years_in_2_different_property_accounts_for_the_requested_subjurisdiction_and_a_matching_selected_bucket__should_return_a_list_containing__1_priority_total_entry_for_the_requested_bucket_having_values_that_are_sums_for_the_tax_records__and__2_year_total_entries_for_the_requested_bucket_having_values_from_each_tax_year_respectively()
			{
				const string subjurisdictionKey = "7";
				var enterprisePropertyAccount1 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 543.21m,
							TaxYear = 2015
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "a",
					JurisdictionKey = "1"
				};
				enterprisePropertyAccount1.SetSuitCauseNumber("ccc", InformationSource.MVBA);
				var enterprisePropertyAccount2 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2014
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "b",
					JurisdictionKey = "1"
				};
				enterprisePropertyAccount2.SetSuitCauseNumber("ddd", InformationSource.MVBA);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount1,
					                       enterprisePropertyAccount2
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = GetBreakDownTotalsForSubjurisdiction(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(2);

				var firstTaxRecordYear = result.First();
				firstTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				firstTaxRecordYear.BaseTax.ShouldBeEqualTo(123.45m);
				firstTaxRecordYear.TaxYear.ShouldBeEqualTo(2014);
				firstTaxRecordYear.IsTotal.ShouldBeFalse();
				firstTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[1].EnterprisePropertyAccountId });
				firstTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[1].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var secondTaxRecordYear = result.Last();
				secondTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				secondTaxRecordYear.BaseTax.ShouldBeEqualTo(543.21m);
				secondTaxRecordYear.TaxYear.ShouldBeEqualTo(2015);
				secondTaxRecordYear.IsTotal.ShouldBeFalse();
				secondTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				secondTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });
			}

			[Test][Retry(2)]
			public void Given_2_total_tax_records_for_the_same_year_but_different_buckets_and_in_2_different_property_accounts_for_the_requested_subjurisdiction__should_return_a_list_containing__2_priority_total_entries_one_for_each_bucket_having_values_that_are_sums_for_the_tax_records_with_that_selected_bucket_and_in_the_requested_priority_order__and__2_year_total_entries_one_for_each_bucket_type_having_values_from_the_respective_tax_year()
			{
				const string subjurisdictionKey = "7";
				var enterprisePropertyAccount1 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 543.21m,
							TaxYear = 2014
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "a",
					JurisdictionKey = "1"
				};
				enterprisePropertyAccount1.SetSuitCauseNumber("eee", InformationSource.MVBA);
				var enterprisePropertyAccount2 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2014
						}
					},
					BTotalsBucket = BTotalsBucketType.JudgmentDate.Key,
					AccountNumber = "b",
					JurisdictionKey = "1"
				};
				enterprisePropertyAccount2.SetSuitCauseNumber("fff", InformationSource.TaxOffice);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount1,
					                       enterprisePropertyAccount2
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.JudgmentDate,
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = GetBreakDownTotalsForSubjurisdiction(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(2);

				var firstPriorityFirstTaxYearSummary = result.First();
				firstPriorityFirstTaxYearSummary.Priority.ShouldBeEqualTo(0); // index of JudgmentDate
				firstPriorityFirstTaxYearSummary.BaseTax.ShouldBeEqualTo(123.45m);
				firstPriorityFirstTaxYearSummary.TaxYear.ShouldBeEqualTo(2014);
				firstPriorityFirstTaxYearSummary.IsTotal.ShouldBeFalse();
				firstPriorityFirstTaxYearSummary.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[1].EnterprisePropertyAccountId });
				firstPriorityFirstTaxYearSummary.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[1].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var secondPriorityFirstTaxYearSummary = result.Last();
				secondPriorityFirstTaxYearSummary.Priority.ShouldBeEqualTo(1); // index of CauseNumber
				secondPriorityFirstTaxYearSummary.BaseTax.ShouldBeEqualTo(543.21m);
				secondPriorityFirstTaxYearSummary.TaxYear.ShouldBeEqualTo(2014);
				secondPriorityFirstTaxYearSummary.IsTotal.ShouldBeFalse();
				secondPriorityFirstTaxYearSummary.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				secondPriorityFirstTaxYearSummary.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });
			}

			[Test][Retry(2)]
			public void Given_none_of_the_inputs_are_for_the_requested_subjurisdiction__should_return_a_list_containing__one_entry_for_each_requested_bucket_each_having_zero_values()
			{
				const string subjurisdictionKey = "7";
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       new EnterprisePropertyAccount
					                       {
						                       TaxRecords = new List<TaxRecord>
						                                    {
							                                    new TaxRecord
							                                    {
								                                    SubjurisdictionKey = subjurisdictionKey + 1
							                                    }
						                                    },
											   AccountNumber = "a",
											   JurisdictionKey = "1"
					                       }
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber,
					                 BTotalsBucketType.JudgmentDate
				                 };
				var result = GetBreakDownTotalsForSubjurisdiction(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class When_asked_to_AddTotalsRows
		{
			[Test][Retry(2)]
			public void Given_1_tax_record_for_the_requested_subjurisdiction_and_a_matching_selected_bucket__should_return_a_list_containing__1_priority_total_entry_for_the_requested_bucket_priority_having_values_from_the_tax_record__and__1_year_total_entry_for_the_requested_bucket_having_values_from_the_tax_record()
			{
				const string jurisdictionCode = "1";
				var subjurisdictionKey = Subjurisdiction.CreateKey(jurisdictionCode,"7");
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2015
						}
					},
					AccountNumber = "a",
					JurisdictionKey = jurisdictionCode,
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
				};
				enterprisePropertyAccount.SetSuitCauseNumber("aaa", InformationSource.MVBA);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = AddTotalsRows(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(2);

				var priorityTotalRow = result.Last();
				priorityTotalRow.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				priorityTotalRow.BaseTax.ShouldBeEqualTo(123.45m);
				priorityTotalRow.IsTotal.ShouldBeTrue();
				priorityTotalRow.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				priorityTotalRow.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });

				var yearTotalRow = result.First();
				yearTotalRow.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				yearTotalRow.BaseTax.ShouldBeEqualTo(123.45m);
				yearTotalRow.IsTotal.ShouldBeFalse();
				yearTotalRow.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				yearTotalRow.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });
			}

			private static IEnumerable<BreakDownTotal> AddTotalsRows(string subjurisdictionKey, CachedEnumerable<GenerateBTotalsReport.BTotalsRow> bTotals, System.Collections.Generic.IReadOnlyList<BTotalsBucketType> priorities)
			{
				var priorityLookup = priorities
					.Select((x, i) => new
					{
						Index = i,
						x.Key
					})
					.ToDictionary(x => x.Key, x => x.Index);
				var sk = new SubjurisdictionKey(subjurisdictionKey);
				var descriptionLookup = priorities.ToDictionary(x => x.Key, x => x.Description);
				var breakDownTotals = GenerateBTotalsReport.GetBreakDownTotalsForSubjurisdiction(subjurisdictionKey, bTotals, priorityLookup, descriptionLookup);
				var jurisdiction = new Jurisdiction{JurisdictionCode = sk.JurisdictionKey};
				var selectedSubjurisdictions = new List<Subjurisdiction>
				{
					new Subjurisdiction{SubjurisdictionCode = sk.SubjurisdictionCode, Jurisdiction = jurisdiction}
				};
				var request = new GenerateBTotalsReport.Request(priorities, jurisdiction,false, selectedSubjurisdictions, ReportOutputType.StoreToRavenDb, new List<PropertyAccountType>());
				var yearTotalsClients = new List<YearTotalClient>
				{
					new YearTotalClient { SubjurisdictionKey = subjurisdictionKey, BreakDownTotals = breakDownTotals},
					new YearTotalClient{ SubjurisdictionKey = subjurisdictionKey, BreakDownTotals = new List<BreakDownTotal>()} // for jurisdiction totals
				};
				GenerateBTotalsReport.AddTotalsRows(request, yearTotalsClients, priorityLookup);
				return yearTotalsClients[0].BreakDownTotals;
			}

			[Test][Retry(2)]
			public void Given_2_tax_records_in_1_property_account_for_the_requested_subjurisdiction_and_a_matching_selected_bucket__should_return_a_list_containing__1_priority_total_entry_for_the_requested_bucket_having_values_that_are_sums_for_the_tax_records__and__2_year_total_entries_for_the_requested_bucket_having_values_from_each_tax_record_respectively()
			{
				const string jurisdictionCode = "1";
				var subjurisdictionKey = Subjurisdiction.CreateKey(jurisdictionCode, "7");
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2014
						},
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 543.21m,
							TaxYear = 2015
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "a",
					JurisdictionKey = jurisdictionCode
				};
				enterprisePropertyAccount.SetSuitCauseNumber("bbb", InformationSource.MVBA);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = AddTotalsRows(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(3);

				var priorityTotalRow = result.Last();
				priorityTotalRow.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				priorityTotalRow.BaseTax.ShouldBeEqualTo(666.66m);
				priorityTotalRow.ItemCount.ShouldBeEqualTo(2); // 2 tax records
				priorityTotalRow.PropertyCount.ShouldBeEqualTo(1); // 1 property account
				priorityTotalRow.IsTotal.ShouldBeTrue();
				priorityTotalRow.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				priorityTotalRow.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2014), new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });

				var firstTaxRecordYear = result.First();
				firstTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				firstTaxRecordYear.BaseTax.ShouldBeEqualTo(123.45m);
				firstTaxRecordYear.TaxYear.ShouldBeEqualTo(2014);
				firstTaxRecordYear.IsTotal.ShouldBeFalse();
				firstTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				firstTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var secondTaxRecordYear = result.Skip(1).First();
				secondTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				secondTaxRecordYear.BaseTax.ShouldBeEqualTo(543.21m);
				secondTaxRecordYear.TaxYear.ShouldBeEqualTo(2015);
				secondTaxRecordYear.IsTotal.ShouldBeFalse();
				secondTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				secondTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });
			}

			[Test][Retry(2)]
			public void Given_2_total_tax_records_for_different_years_in_2_different_property_accounts_for_the_requested_subjurisdiction_and_a_matching_selected_bucket__should_return_a_list_containing__1_priority_total_entry_for_the_requested_bucket_having_values_that_are_sums_for_the_tax_records__and__2_year_total_entries_for_the_requested_bucket_having_values_from_each_tax_year_respectively()
			{
				const string jurisdictionCode = "1";
				var subjurisdictionKey = Subjurisdiction.CreateKey(jurisdictionCode, "7");
				var enterprisePropertyAccount1 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 543.21m,
							TaxYear = 2015
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "a",
					JurisdictionKey = jurisdictionCode,
                    EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(jurisdictionCode, "a")
				};
				enterprisePropertyAccount1.SetSuitCauseNumber("ccc", InformationSource.MVBA);
				var enterprisePropertyAccount2 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2014
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "b",
					JurisdictionKey = "1",
                    EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId("1", "b")
                };
				enterprisePropertyAccount2.SetSuitCauseNumber("ddd", InformationSource.MVBA);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount1,
					                       enterprisePropertyAccount2
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = AddTotalsRows(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(3);

				var priorityTotalRow = result.Last();
				priorityTotalRow.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				priorityTotalRow.BaseTax.ShouldBeEqualTo(666.66m);
				priorityTotalRow.ItemCount.ShouldBeEqualTo(2); // 2 tax records
				priorityTotalRow.PropertyCount.ShouldBeEqualTo(2); // 2 property accounts
				priorityTotalRow.IsTotal.ShouldBeTrue();
				priorityTotalRow.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId, propertyAccounts[1].EnterprisePropertyAccountId });
				priorityTotalRow.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[1].EnterprisePropertyAccountId, subjurisdictionKey, 2014), new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });

				var firstTaxRecordYear = result.First();
				firstTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				firstTaxRecordYear.BaseTax.ShouldBeEqualTo(123.45m);
				firstTaxRecordYear.TaxYear.ShouldBeEqualTo(2014);
				firstTaxRecordYear.IsTotal.ShouldBeFalse();
				firstTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[1].EnterprisePropertyAccountId });
				firstTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[1].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var secondTaxRecordYear = result.Skip(1).First();
				secondTaxRecordYear.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				secondTaxRecordYear.BaseTax.ShouldBeEqualTo(543.21m);
				secondTaxRecordYear.TaxYear.ShouldBeEqualTo(2015);
				secondTaxRecordYear.IsTotal.ShouldBeFalse();
				secondTaxRecordYear.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				secondTaxRecordYear.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2015) });
			}

			[Test][Retry(2)]
			public void Given_2_total_tax_records_for_the_same_year_but_different_buckets_and_in_2_different_property_accounts_for_the_requested_subjurisdiction__should_return_a_list_containing__2_priority_total_entries_one_for_each_bucket_having_values_that_are_sums_for_the_tax_records_with_that_selected_bucket_and_in_the_requested_priority_order__and__2_year_total_entries_one_for_each_bucket_type_having_values_from_the_respective_tax_year()
			{
				const string jurisdictionCode = "1";
				var subjurisdictionKey = Subjurisdiction.CreateKey(jurisdictionCode, "7");
				var enterprisePropertyAccount1 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 543.21m,
							TaxYear = 2014
						}
					},
					BTotalsBucket = BTotalsBucketType.CauseNumber.Key,
					AccountNumber = "a",
					JurisdictionKey = jurisdictionCode
				};
				enterprisePropertyAccount1.SetSuitCauseNumber("eee", InformationSource.MVBA);
				var enterprisePropertyAccount2 = new EnterprisePropertyAccount
				{
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							SubjurisdictionKey = subjurisdictionKey,
							BaseTax = 123.45m,
							TaxYear = 2014
						}
					},
					BTotalsBucket = BTotalsBucketType.JudgmentDate.Key,
					AccountNumber = "b",
					JurisdictionKey = "1"
				};
				enterprisePropertyAccount2.SetSuitCauseNumber("fff", InformationSource.TaxOffice);
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       enterprisePropertyAccount1,
					                       enterprisePropertyAccount2
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.JudgmentDate,
					                 BTotalsBucketType.CauseNumber
				                 };
				var result = AddTotalsRows(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(4);

				var firstPriorityTotalRow = result.Skip(2).First();
				firstPriorityTotalRow.Priority.ShouldBeEqualTo(0); // index of JudgmentDate
				firstPriorityTotalRow.BaseTax.ShouldBeEqualTo(123.45m);
				firstPriorityTotalRow.ItemCount.ShouldBeEqualTo(1); // 1 tax records
				firstPriorityTotalRow.PropertyCount.ShouldBeEqualTo(1); // 1 property accounts
				firstPriorityTotalRow.IsTotal.ShouldBeTrue();
				firstPriorityTotalRow.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[1].EnterprisePropertyAccountId });
				firstPriorityTotalRow.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[1].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var secondPriorityTotalRow = result.Last();
				secondPriorityTotalRow.Priority.ShouldBeEqualTo(1); // index of CauseNumber
				secondPriorityTotalRow.BaseTax.ShouldBeEqualTo(543.21m);
				secondPriorityTotalRow.ItemCount.ShouldBeEqualTo(1); // 1 tax records
				secondPriorityTotalRow.PropertyCount.ShouldBeEqualTo(1); // 1 property accounts
				secondPriorityTotalRow.IsTotal.ShouldBeTrue();
				secondPriorityTotalRow.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				secondPriorityTotalRow.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var firstPriorityFirstTaxYearSummary = result.First();
				firstPriorityFirstTaxYearSummary.Priority.ShouldBeEqualTo(0); // index of JudgmentDate
				firstPriorityFirstTaxYearSummary.BaseTax.ShouldBeEqualTo(123.45m);
				firstPriorityFirstTaxYearSummary.TaxYear.ShouldBeEqualTo(2014);
				firstPriorityFirstTaxYearSummary.IsTotal.ShouldBeFalse();
				firstPriorityFirstTaxYearSummary.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[1].EnterprisePropertyAccountId });
				firstPriorityFirstTaxYearSummary.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[1].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });

				var secondPriorityFirstTaxYearSummary = result.Skip(1).First();
				secondPriorityFirstTaxYearSummary.Priority.ShouldBeEqualTo(1); // index of CauseNumber
				secondPriorityFirstTaxYearSummary.BaseTax.ShouldBeEqualTo(543.21m);
				secondPriorityFirstTaxYearSummary.TaxYear.ShouldBeEqualTo(2014);
				secondPriorityFirstTaxYearSummary.IsTotal.ShouldBeFalse();
				secondPriorityFirstTaxYearSummary.EnterprisePropertyAccountIds.ShouldContainAll(new[] { propertyAccounts[0].EnterprisePropertyAccountId });
				secondPriorityFirstTaxYearSummary.TaxRecordIds.ShouldContainAll(new[] { new GenerateBTotalsReport.TaxRecordIdentifier(propertyAccounts[0].EnterprisePropertyAccountId, subjurisdictionKey, 2014) });
			}

			[Test][Retry(2)]
			public void Given_none_of_the_inputs_are_for_the_requested_subjurisdiction__should_return_a_list_containing__one_entry_for_each_requested_bucket_each_having_zero_values()
			{
				const string jurisdictionCode = "1";
				var subjurisdictionKey = Subjurisdiction.CreateKey(jurisdictionCode, "7");
				var propertyAccounts = new List<EnterprisePropertyAccount>
				                       {
					                       new EnterprisePropertyAccount
					                       {
						                       TaxRecords = new List<TaxRecord>
						                                    {
							                                    new TaxRecord
							                                    {
								                                    SubjurisdictionKey = subjurisdictionKey + 1
							                                    }
						                                    },
											   AccountNumber = "a",
											   JurisdictionKey = jurisdictionCode
					                       }
				                       };
				var bTotals = GenerateBTotalsReport.MapReduce(propertyAccounts).Memoize();

				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber,
					                 BTotalsBucketType.JudgmentDate
				                 };
				var result = AddTotalsRows(subjurisdictionKey, bTotals, priorities).ToList();
				result.Count.ShouldBeEqualTo(2);

				var firstPriorityTotalRow = result.First();
				firstPriorityTotalRow.Priority.ShouldBeEqualTo(0); // index of CauseNumber
				firstPriorityTotalRow.BaseTax.ShouldBeEqualTo(0);
				firstPriorityTotalRow.IsTotal.ShouldBeTrue();
				firstPriorityTotalRow.EnterprisePropertyAccountIds.ShouldBeNull();
				firstPriorityTotalRow.TaxRecordIds.ShouldBeNull();

				var secondPriorityTotalRow = result.Last();
				secondPriorityTotalRow.Priority.ShouldBeEqualTo(1); // index of JudgmentDate
				secondPriorityTotalRow.BaseTax.ShouldBeEqualTo(0);
				secondPriorityTotalRow.IsTotal.ShouldBeTrue();
				secondPriorityTotalRow.EnterprisePropertyAccountIds.ShouldBeNull();
				secondPriorityTotalRow.TaxRecordIds.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_update_buckets
		{
			[Test][Retry(2)]
			public void Given_a_property_account_with_a_selected_bucket_and_a_priority_list_where_a_different_bucket_is_the_first_match__should_end_up_with_the_new_bucket_selected()
			{
				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber,
					                 BTotalsBucketType.JudgmentDate,
				                 };
				var selectedBucketBefore = BTotalsBucketType.CauseNumber.Key;
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					BTotalsBucket = selectedBucketBefore,
					AccountNumber = "a",
					JurisdictionKey = "1"
				};
				enterprisePropertyAccount.SetJudgmentDate(new DateTime(2015, 4, 2), InformationSource.MVBA);
				var accounts = new List<EnterprisePropertyAccount>
				               {
					               enterprisePropertyAccount
				               };
				var result = GenerateBTotalsReport.UpdateBucketPriorities(priorities, accounts).ToList();
				var selectedBucket = result.Single().BTotalsBucket;
				selectedBucket.ShouldBeEqualTo(BTotalsBucketType.JudgmentDate.Key);
			}

			[Test][Retry(2)]
			public void Given_a_property_account_with_a_selected_bucket_and_a_priority_list_where_the_same_bucket_is_the_first_match__should_end_up_with_the_same_bucket_selected()
			{
				var priorities = new List<BTotalsBucketType>
				                 {
					                 BTotalsBucketType.CauseNumber,
					                 BTotalsBucketType.JudgmentDate
				                 };
				var selectedBucketBefore = BTotalsBucketType.CauseNumber.Key;
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					BTotalsBucket = selectedBucketBefore,
					AccountNumber = "a",
					JurisdictionKey = "1"

				};
				enterprisePropertyAccount.SetSuitCauseNumber("abc123", InformationSource.MVBA);
				enterprisePropertyAccount.SetJudgmentDate(new DateTime(2015, 4, 2), InformationSource.MVBA);
				var accounts = new List<EnterprisePropertyAccount>
				               {
					               enterprisePropertyAccount
				               };
				var result = GenerateBTotalsReport.UpdateBucketPriorities(priorities, accounts).ToList();
				var selectedBucket = result.Single().BTotalsBucket;
				selectedBucket.ShouldBeEqualTo(selectedBucketBefore);
			}
		}
	}
}