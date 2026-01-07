using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.YearTotalsReport;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Tests.Core.Service.YearTotalsReport
{
	[UsedImplicitly]
	public class GetYearTotalsReportDataTests
	{
		[TestFixture]
		public class When_asked_to_FilterSelectedSubjurisdictions
		{
			[Test][Retry(2)]
			public void Given_a_non_client_subjurisdiction__should_remove_it()
			{
				IList<Subjurisdiction> selectedSubjurisdictions = new List<Subjurisdiction>
				{
					new Subjurisdiction
					{
						ContractSortName = "A",
						IsClient = true
					},
					new Subjurisdiction
					{
						ContractSortName = "B",
						IsClient = false
					}
				};
				var result = GetYearTotalsReportData.FilterSelectedSubjurisdictions(selectedSubjurisdictions);
				result.Count.ShouldBeEqualTo(1);
				result.All(x => x.IsClient).ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterTaxRecords : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_account_where_all_tax_records_are_filtered__should_remove_the_account()
			{
				var selectedSubjurisdictions = new HashSet<string>();
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
							},
							new TaxRecord
							{
								SubjurisdictionKey = "B",
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Include.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(0);
			}

			private static IEnumerable<DataloadSummaryRow> FilterTaxRecords(Option_IncludeExcludeOnly insolvencyFilterType, ICollection<string> selectedSubjurisdictions, IEnumerable<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId> accounts, Jurisdiction jurisdiction)
			{
				var summaryRows = GetYearTotalsReportData.ConvertAccountsToDataloadSummaryRows(accounts);
				return GetYearTotalsReportData.FilterSummaryRows(insolvencyFilterType, selectedSubjurisdictions, summaryRows, jurisdiction.HasDataloadKey ? jurisdiction.DataLoadKey : null);
			}

			[Test][Retry(2)]
			public void Given_account_with_no_tax_records__should_remove_the_account()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>()
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Include.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_tax_record_where_subjurisdiction_was_not_selected__should_remove_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
							},
							new TaxRecord
							{
								SubjurisdictionKey = "B",
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Include.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
				var account = result.First();
				account.SubjurisdictionKey.ShouldNotBeEqualTo("B");
			}

			[Test][Retry(2)]
			public void Given_InsolvencyType_No_and_account_with_tax_record_where_subjurisdiction_was_selected_and_InsolvencyType_is_No___should_keep_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.No.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Exclude.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
				var account = result.First();
				account.SubjurisdictionKey.ShouldBeEqualTo("A");
			}

			[Test][Retry(2)]
			public void Given_InsolvencyType_No_and_account_with_tax_record_where_subjurisdiction_was_selected_but_InsolvencyType_is_Yes___should_remove_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.No.Key,
							},
							new TaxRecord
							{
								SubjurisdictionKey = "B",
								CancelIndicator = CancelIndicatorType.Insolvent.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Exclude.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
				var account = result.First();
				account.SubjurisdictionKey.ShouldNotBeEqualTo("B");
			}

			[Test][Retry(2)]
			public void Given_InsolvencyType_Only_and_account_with_tax_record_where_subjurisdiction_was_selected_and_InsolvencyType_is_Yes___should_keep_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.Insolvent.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Only.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
				var account = result.First();
				account.SubjurisdictionKey.ShouldBeEqualTo("A");
			}

			[Test][Retry(2)]
			public void Given_InsolvencyType_Only_and_account_with_tax_record_where_subjurisdiction_was_selected_but_InsolvencyType_is_No___should_remove_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.Insolvent.Key,
							},
							new TaxRecord
							{
								SubjurisdictionKey = "B",
								CancelIndicator = CancelIndicatorType.No.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Only.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
				var account = result.First();
				account.SubjurisdictionKey.ShouldNotBeEqualTo("B");
			}

			[Test][Retry(2)]
			public void Given_InsolvencyType_Yes_and_account_with_tax_record_where_subjurisdiction_was_selected__should_keep_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Include.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_InsolvencyType_Yes_and_account_with_tax_record_where_subjurisdiction_was_selected_and_InsolvencyType_is_No___should_keep_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.No.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Include.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
				var account = result.First();
				account.SubjurisdictionKey.ShouldBeEqualTo("A");
			}

			[Test][Retry(2)]
			public void Given_InsolvencyType_Yes_and_account_with_tax_record_where_subjurisdiction_was_selected_and_InsolvencyType_is_Yes___should_keep_the_tax_record()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = "ABC"
				};
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.Insolvent.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Include.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(1);
				var account = result.First();
				account.SubjurisdictionKey.ShouldBeEqualTo("A");
			}

			[Test][Retry(2)]
			public void Given_jurisdiction_DataLoadKey_is_OFFLINE___should_return_an_empty_list()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = Jurisdiction.DataloadStatus_Offline
                };
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.No.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Exclude.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_jurisdiction_DataLoadKey_is_PURGED___should_return_an_empty_list()
			{
				var jurisdiction = new Jurisdiction
				{
					DataLoadKey = Jurisdiction.DataloadStatus_Purged
                };
				var selectedSubjurisdictions = new HashSet<string>
				{
					"A",
					"B"
				};
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "A",
								CancelIndicator = CancelIndicatorType.No.Key,
							}
						}
					}
				};
				var result = FilterTaxRecords(IncludeExcludeOnly.Exclude.EnumValue, selectedSubjurisdictions, accounts, jurisdiction).ToList();
				result.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class When_asked_to_GetJurisdictionGrandTotal
		{
			private const string subjurisdiction1Key = "subj1";
			private const string subjurisdiction2Key = "subj2";
			private const string subjurisdiction3Key = "subj3";
			private List<EnterprisePropertyAccount> _enterprisePropertyAccounts;
			private List<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId> _accounts;
			private YearTotalDetail _total;
			private IEnumerable<YearTotalDetail> _subjurisdictionYearTotals;
			private const string subjurisdiction1Name = "Subway1";
			private const string subjurisdiction2Name = "Subway2";
			private const string subjurisdiction3Name = "Subway3";

			[OneTimeSetUp]
			public void BeforeFirstTest()
			{
				_enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "other",
						PropertyType = PropertyAccountType.Other.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2016,
								BaseTax = 1,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdiction1Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "canceled",
						PropertyType = PropertyAccountType.MobileHome.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction2Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "real",
						PropertyType = PropertyAccountType.Real.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 3,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Half.Key,
								SubjurisdictionKey = subjurisdiction1Key
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction2Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "personal",
						PropertyType = PropertyAccountType.Personal.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 4,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								SubjurisdictionKey = subjurisdiction2Key
							},
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 5,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdiction1Key
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 6,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction3Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "mineral",
						PropertyType = PropertyAccountType.Oil.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 7,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction3Key
							}
						}
					}
				};
                _enterprisePropertyAccounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                _accounts = _enterprisePropertyAccounts
					.Select(x => new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						EnterprisePropertyAccountId = x.EnterprisePropertyAccountId,
						PropertyType = x.PropertyType,
						TaxRecords = x.TaxRecords
					})
					.Cast<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>()
					.ToList();

				var subjurisdiction1YearTotals = GetYearTotalsReportData.GetSubjurisdictionYearTotals(subjurisdiction1Key, subjurisdiction1Name, _accounts.Where(x => x.TaxRecords.Any(y => y.SubjurisdictionKey == subjurisdiction1Key)).ToList());
				var subjurisdiction2YearTotals = GetYearTotalsReportData.GetSubjurisdictionYearTotals(subjurisdiction2Key, subjurisdiction2Name, _accounts.Where(x => x.TaxRecords.Any(y => y.SubjurisdictionKey == subjurisdiction2Key)).ToList());
				var subjurisdiction3YearTotals = GetYearTotalsReportData.GetSubjurisdictionYearTotals(subjurisdiction3Key, subjurisdiction3Name, _accounts.Where(x => x.TaxRecords.Any(y => y.SubjurisdictionKey == subjurisdiction3Key)).ToList());

				_subjurisdictionYearTotals = new[] { subjurisdiction1YearTotals, subjurisdiction2YearTotals, subjurisdiction3YearTotals }
					.SelectMany(x => x)
					.ToList();

				var summaryRows = GetYearTotalsReportData.ConvertAccountsToDataloadSummaryRows(_accounts);
				_total = GetYearTotalsReportData.GetJurisdictionGrandTotal(summaryRows, _subjurisdictionYearTotals);
			}

			[Test][Retry(2)]
			public void CanceledBaseTax__should_be_the_sum_of_base_taxes_for_all_canceled_tax_records()
			{
				_total.CanceledBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void CanceledTaxRecordCount__should_be_the_number_of_tax_records_that_are_marked_canceled()
			{
				_total.CanceledTaxRecordCount.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count(x => x.CancelIndicator == CancelIndicatorType.Yes.Key));
			}

			[Test][Retry(2)]
			public void IsTotal__should_be__True()
			{
				_total.IsTotal.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void OutstandingBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Real_Personal_or_Oil()
			{
				_total.OutstandingBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingMineralBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Oil()
			{
				_total.OutstandingMineralBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingMineralPropertyCount__should_be_the_number_of_Oil_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingMineralPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingPersonalBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Personal()
			{
				_total.OutstandingPersonalBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingPersonalPropertyCount__should_be_the_number_of_Personal_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingPersonalPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingPropertyCount__should_be_the_number_of_accounts_with_non_paid_non_canceled_tax_records()
			{
				_total.OutstandingPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingRealBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Real()
			{
				_total.OutstandingRealBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingRealPropertyCount__should_be_the_number_of_Personal_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingRealPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingRealPropertyCount__should_be_the_number_of_Real_Personal_and_Oil_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingTaxRecordCount__should_be_the_number_of_non_paid_non_canceled_tax_records_across_all_accounts()
			{
				_total.OutstandingTaxRecordCount.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key));
			}

			[Test][Retry(2)]
			public void PaidBaseTax__should_be_the_sum_of_base_taxes_for_all_paid_tax_records()
			{
				_total.PaidBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator == PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void PaidOrCanceledBaseTaxPercentage__should_be_the_ratio_of_base_taxes_for_paid_or_canceled_tax_records_to_the_total_basetax_of_all_tax_records()
			{
				var paidOrCanceledSum = _enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.Yes.Key || x.PaidIndicator == PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax);
				var totalSum = _enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Sum(x => x.BaseTax);
				_total.PaidOrCanceledBaseTaxPercentage.ShouldBeEqualTo(100m * paidOrCanceledSum / totalSum);
			}

			[Test][Retry(2)]
			public void PaidOrCanceledTaxRecordCountPercentage__should_be_the_ratio_of_paid_or_canceled_tax_records_to_the_total_number_of_tax_records()
			{
				var totalTaxRecords = _enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count();
				_total.PaidOrCanceledTaxRecordCountPercentage.ShouldBeEqualTo(100m * (_total.PaidTaxRecordCount + _total.CanceledTaxRecordCount) / totalTaxRecords);
			}

			[Test][Retry(2)]
			public void PaidTaxRecordCount__should_be_the_number_of_tax_records_that_are_marked_paid()
			{
				_total.PaidTaxRecordCount.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count(x => x.PaidIndicator == PaidIndicatorType.Yes.Key));
			}

			[Test][Retry(2)]
			public void PropertyCount__should_be_the_number_of_accounts()
			{
				_total.PropertyCount.ShouldBeEqualTo(_accounts.Count);
			}

			[Test][Retry(2)]
			public void SubjurisdictionName__should_be_null()
			{
				_total.SubjurisdictionName.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void TaxYear_should_be__TOTAL()
			{
				_total.TaxYear.ShouldBeEqualTo("TOTAL");
			}

			[Test][Retry(2)]
			public void TotalBaseTax__should_be_base_tax_sum_for_all_tax_records_in_all_accounts()
			{
				_total.TotalBaseTax.ShouldBeEqualTo(_accounts.SelectMany(x => x.TaxRecords).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void TotalTaxRecordCount__should_be_the_total_number_of_tax_records_across_all_accounts()
			{
				_total.TotalTaxRecordCount.ShouldBeEqualTo(_accounts.SelectMany(x => x.TaxRecords).Count());
			}
		}

		[TestFixture]
		public class When_asked_to_GetJurisdictionTotalForSpecificYear
		{
			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_canceled__Should_not_include_it_in_the_outstanding_mineral_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingMineralPropertyCount.ShouldBeEqualTo(0);
			}

			private static YearTotalDetail GetJurisdictionTotalForSpecificYear(TaxRecordsPropertyTypeAndEnterprisePropertyAccountId[] accounts, YearTotalDetail[] dataRows)
			{
				var summaryRows = GetYearTotalsReportData.ConvertAccountsToDataloadSummaryRows(accounts);
				return GetYearTotalsReportData.GetJurisdictionTotalForSpecificYear(summaryRows, dataRows);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_canceled__Should_not_include_it_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_paid__Should_not_include_it_in_the_outstanding_mineral_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingMineralPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_paid__Should_not_include_it_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_canceled__Should_not_include_it_in_the_outstanding_personal_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPersonalPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_canceled__Should_not_include_it_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_paid__Should_not_include_it_in_the_outstanding_personal_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPersonalPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_paid__Should_not_include_it_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_canceled__Should_not_include_it_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_canceled__Should_not_include_it_in_the_outstanding_real_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingRealPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_paid__Should_not_include_it_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_paid__Should_not_include_it_in_the_outstanding_real_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingRealPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_oil_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_mineral_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingMineralPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_oil_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_other_than_real_oil_or_personal__Should_not_include_them_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = PropertyAccountType.GetAll()
					.Where(x => x != PropertyAccountType.Oil)
					.Where(x => x != PropertyAccountType.Real)
					.Where(x => x != PropertyAccountType.Personal)
					.Select(x =>
						new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
						{
							PropertyType = x.Key,
							TaxRecords = new List<TaxRecord>()
						})
					.ToArray();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Personal_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_personal_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPersonalPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Personal_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Real_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Real_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_real_property_count()
			{
				var dataRows = Array.Empty<YearTotalDetail>();
				var accounts = new[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key
							}
						}
					}
				};
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingRealPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_base_tax_greater_than_zero__should_set_OutstandingBaseTaxPercentage_to_ratio_of_outstanding_base_tax_divided_by_total_base_tax()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingBaseTax = 1,
						TotalBaseTax = 3
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				Math.Round(result.OutstandingBaseTaxPercentage, 2).ShouldBeEqualTo(Math.Round(100.0m * 1 / 3, 2));
			}

			[Test][Retry(2)]
			public void Given_base_tax_greater_than_zero__should_set_PaidOrCanceledBaseTaxPercentage_to_ratio_of_paid_and_canceled_base_taxes_divided_by_total_base_tax()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledBaseTax = 1,
						PaidBaseTax = 1,
						TotalBaseTax = 3
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				Math.Round(result.PaidOrCanceledBaseTaxPercentage, 2).ShouldBeEqualTo(Math.Round(100.0m * 2 / 3, 2));
			}

			[Test][Retry(2)]
			public void Given_negative_canceled_base_tax__should_not_add_it_to_the_total()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledBaseTax = -1
					},
					new YearTotalDetail
					{
						CanceledBaseTax = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.CanceledBaseTax.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_canceled_item_count__should_not_add_it_to_the_total()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledTaxRecordCount = -1
					},
					new YearTotalDetail
					{
						CanceledTaxRecordCount = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.CanceledTaxRecordCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_outstanding_base_tax__should_not_add_it_to_the_total()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingBaseTax = -1
					},
					new YearTotalDetail
					{
						OutstandingBaseTax = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingBaseTax.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_outstanding_item_count__should_not_add_it_to_the_total()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingTaxRecordCount = -1
					},
					new YearTotalDetail
					{
						OutstandingTaxRecordCount = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingTaxRecordCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_outstanding_mineral_base_tax__should_not_add_it_to_the_outstanding_mineral_base_tax()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingMineralBaseTax = -1
					},
					new YearTotalDetail
					{
						OutstandingMineralBaseTax = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingMineralBaseTax.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_outstanding_personal_base_tax__should_not_add_it_to_the_outstanding_personal_base_tax()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingPersonalBaseTax = -1
					},
					new YearTotalDetail
					{
						OutstandingPersonalBaseTax = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPersonalBaseTax.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_outstanding_real_base_tax__should_not_add_it_to_the_outstanding_real_base_tax()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingRealBaseTax = -1
					},
					new YearTotalDetail
					{
						OutstandingRealBaseTax = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingRealBaseTax.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_paid_base_tax__should_not_add_it_to_the_total()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						PaidBaseTax = -1
					},
					new YearTotalDetail
					{
						PaidBaseTax = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.PaidBaseTax.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_negative_paid_item_count__should_not_add_it_to_the_total()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						PaidTaxRecordCount = -1
					},
					new YearTotalDetail
					{
						PaidTaxRecordCount = -2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.PaidTaxRecordCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_total_base_tax_is_zero__should_set_OutstandingBaseTaxPercentage_to_0()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingBaseTax = 1,
						TotalBaseTax = 0
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingBaseTaxPercentage.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_total_base_tax_is_zero__should_set_PaidOrCanceledBaseTaxPercentage_to_100()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledBaseTax = 1,
						PaidBaseTax = 1,
						TotalBaseTax = 0
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.PaidOrCanceledBaseTaxPercentage.ShouldBeEqualTo(100);
			}

			[Test][Retry(2)]
			public void Given_total_item_count_greater_than_zero__should_set_PaidOrCanceledItemCountPercentage_to_ratio_of_paid_and_canceled_item_counts_divided_by_total_item_count()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledTaxRecordCount = 1,
						PaidTaxRecordCount = 2,
						TotalTaxRecordCount = 4
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				Math.Round(result.PaidOrCanceledTaxRecordCountPercentage, 2).ShouldBeEqualTo(Math.Round(100.0m * 3 / 4, 2));
			}

			[Test][Retry(2)]
			public void Given_total_item_count_is_zero__should_set_PaidOrCanceledItemCountPercentage_to_100()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledTaxRecordCount = 1,
						PaidTaxRecordCount = 1,
						TotalTaxRecordCount = 0
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.PaidOrCanceledTaxRecordCountPercentage.ShouldBeEqualTo(100);
			}

			[Test][Retry(2)]
			public void Should_set_canceled_base_tax_to_the_sum_of_the_data_row_base_taxes()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledBaseTax = 1
					},
					new YearTotalDetail
					{
						CanceledBaseTax = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.CanceledBaseTax.ShouldBeEqualTo(dataRows.Sum(x => x.CanceledBaseTax));
			}

			[Test][Retry(2)]
			public void Should_set_canceled_item_count_to_the_sum_of_the_data_row_item_counts()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						CanceledTaxRecordCount = 1
					},
					new YearTotalDetail
					{
						CanceledTaxRecordCount = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.CanceledTaxRecordCount.ShouldBeEqualTo(dataRows.Sum(x => x.CanceledTaxRecordCount));
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_base_tax_to_the_sum_of_the_data_row_base_taxes()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingBaseTax = 1
					},
					new YearTotalDetail
					{
						OutstandingBaseTax = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingBaseTax.ShouldBeEqualTo(dataRows.Sum(x => x.OutstandingBaseTax));
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_item_count_to_the_sum_of_the_data_row_item_counts()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingTaxRecordCount = 1
					},
					new YearTotalDetail
					{
						OutstandingTaxRecordCount = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingTaxRecordCount.ShouldBeEqualTo(dataRows.Sum(x => x.OutstandingTaxRecordCount));
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_mineral_base_tax_to_the_sum_of_the_data_row_base_taxes_where_the_account_type_is_oil()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingMineralBaseTax = 1
					},
					new YearTotalDetail
					{
						OutstandingMineralBaseTax = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingMineralBaseTax.ShouldBeEqualTo(dataRows.Sum(x => x.OutstandingMineralBaseTax));
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_personal_base_tax_to_the_sum_of_the_data_row_base_taxes_where_the_account_type_is_personal()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingPersonalBaseTax = 1
					},
					new YearTotalDetail
					{
						OutstandingPersonalBaseTax = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingPersonalBaseTax.ShouldBeEqualTo(dataRows.Sum(x => x.OutstandingPersonalBaseTax));
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_real_base_tax_to_the_sum_of_the_data_row_base_taxes_where_the_account_type_is_real()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						OutstandingRealBaseTax = 1
					},
					new YearTotalDetail
					{
						OutstandingRealBaseTax = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.OutstandingRealBaseTax.ShouldBeEqualTo(dataRows.Sum(x => x.OutstandingRealBaseTax));
			}

			[Test][Retry(2)]
			public void Should_set_paid_base_tax_to_the_sum_of_the_data_row_base_taxes()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						PaidBaseTax = 1
					},
					new YearTotalDetail
					{
						PaidBaseTax = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.PaidBaseTax.ShouldBeEqualTo(dataRows.Sum(x => x.PaidBaseTax));
			}

			[Test][Retry(2)]
			public void Should_set_paid_item_count_to_the_sum_of_the_data_row_item_counts()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						PaidTaxRecordCount = 1
					},
					new YearTotalDetail
					{
						PaidTaxRecordCount = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.PaidTaxRecordCount.ShouldBeEqualTo(dataRows.Sum(x => x.PaidTaxRecordCount));
			}

			[Test][Retry(2)]
			public void Should_set_the_tax_year_to_the_tax_year_of_one_of_the_data_rows()
			{
				// they're supposed to all have the same tax year so it shouldn't matter which one it picks
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						TaxYear = "2017"
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.TaxYear.ShouldBeEqualTo(dataRows.First().TaxYear);
			}

			[Test][Retry(2)]
			public void Should_set_total_base_tax_to_the_sum_of_the_data_row_base_taxes()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						TotalBaseTax = 1
					},
					new YearTotalDetail
					{
						TotalBaseTax = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.TotalBaseTax.ShouldBeEqualTo(dataRows.Sum(x => x.TotalBaseTax));
			}

			[Test][Retry(2)]
			public void Should_set_total_item_count_to_the_sum_of_the_data_row_item_counts()
			{
				var dataRows = new[]
				{
					new YearTotalDetail
					{
						TotalTaxRecordCount = 1
					},
					new YearTotalDetail
					{
						TotalTaxRecordCount = 2
					}
				};
				var accounts = Array.Empty<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetJurisdictionTotalForSpecificYear(accounts, dataRows);
				result.TotalTaxRecordCount.ShouldBeEqualTo(dataRows.Sum(x => x.TotalTaxRecordCount));
			}
		}

		[TestFixture]
		public class When_asked_to_GetJurisdictionYearTotals
		{
			[Test][Retry(2)]
			public void Given_no_year_totals__should_return_an_empty_list()
			{
				// ReSharper disable once CollectionNeverUpdated.Local
				var summaryRows = new List<DataloadSummaryRow>();
				// ReSharper disable once CollectionNeverUpdated.Local
				var dataRows = new List<YearTotalClient>();
				var result = GetYearTotalsReportData.GetJurisdictionYearTotals(summaryRows, dataRows);
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_year_totals__should_return_a_list_containing_1_entry_for_each_tax_year()
			{
				var jurisdiction = new Jurisdiction
				{
					ContractSortName = "Bob",
					JurisdictionCode = "L011"
				};
				var subjurisdiction1Key = Subjurisdiction.CreateKey(jurisdiction.JurisdictionCode, "subj1");
				var subjurisdiction2Key = Subjurisdiction.CreateKey(jurisdiction.JurisdictionCode, "subj2");
				var subjurisdiction3Key = Subjurisdiction.CreateKey(jurisdiction.JurisdictionCode, "subj3");

				var enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "other",
						PropertyType = PropertyAccountType.Other.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2016,
								BaseTax = 1,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdiction1Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "canceled",
						PropertyType = PropertyAccountType.MobileHome.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction2Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "real",
						PropertyType = PropertyAccountType.Real.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 3,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Half.Key,
								SubjurisdictionKey = subjurisdiction3Key
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction1Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "personal",
						PropertyType = PropertyAccountType.Personal.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 4,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								SubjurisdictionKey = subjurisdiction2Key
							},
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 5,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdiction3Key
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 6,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction1Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "mineral",
						PropertyType = PropertyAccountType.Oil.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 7,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdiction2Key
							}
						}
					}
				};

				var accounts = enterprisePropertyAccounts
					.Select(x => new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						EnterprisePropertyAccountId = x.EnterprisePropertyAccountId,
						PropertyType = x.PropertyType,
						TaxRecords = x.TaxRecords
					})
					.Cast<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>()
					.ToList();

				var selectedSubjurisdictionKeys = accounts.SelectMany(x => x.TaxRecords).Select(x => x.SubjurisdictionKey).ToHashSet();
				var request = new YearTotalsReportRequest
				{
					Jurisdiction = jurisdiction,
					SelectedSubjurisdictions = selectedSubjurisdictionKeys.Select(x => new Subjurisdiction
						{
							SubjurisdictionCode = new SubjurisdictionKey(x).SubjurisdictionCode,
							Jurisdiction = jurisdiction,
							ContractSortName = "Name_" + x
						})
						.ToList()
				};
				var summaryRows = GetYearTotalsReportData.ConvertAccountsToDataloadSummaryRows(accounts);
				var subjurisdictionYearTotals = GetYearTotalsReportData.GetYearTotalsRowsForEachSubjurisdiction(request, selectedSubjurisdictionKeys, summaryRows);
				var result = GetYearTotalsReportData.GetJurisdictionYearTotals(summaryRows, subjurisdictionYearTotals);
				result.Count.ShouldBeEqualTo(accounts.SelectMany(x => x.TaxRecords).Select(x => x.TaxYear).Distinct().Count());
			}
		}

		[TestFixture]
		public class When_asked_to_GetSubjurisdictionSubTotal
		{
			private const string subjurisdictionKey = "subj";
			private List<EnterprisePropertyAccount> _enterprisePropertyAccounts;
			private List<YearTotalDetail> _subjurisdictionYearTotals;
			private List<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId> _accounts;
			private YearTotalDetail _total;
			private const string subjurisdictionName = "Subway";

			[OneTimeSetUp]
			public void BeforeFirstTest()
			{
				_enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "other",
						PropertyType = PropertyAccountType.Other.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2016,
								BaseTax = 1,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "canceled",
						PropertyType = PropertyAccountType.MobileHome.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "real",
						PropertyType = PropertyAccountType.Real.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 3,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Half.Key,
								SubjurisdictionKey = subjurisdictionKey
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "personal",
						PropertyType = PropertyAccountType.Personal.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 4,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								SubjurisdictionKey = subjurisdictionKey
							},
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 5,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdictionKey
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 6,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "mineral",
						PropertyType = PropertyAccountType.Oil.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 7,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					}
				};
                _enterprisePropertyAccounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                _accounts = _enterprisePropertyAccounts
					.Select(x => new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						EnterprisePropertyAccountId = x.EnterprisePropertyAccountId,
						PropertyType = x.PropertyType,
						TaxRecords = x.TaxRecords
					})
					.Cast<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>()
					.ToList();

				_subjurisdictionYearTotals = GetYearTotalsReportData.GetSubjurisdictionYearTotals(subjurisdictionKey, subjurisdictionName, _accounts);
				var summaryRows = GetYearTotalsReportData.ConvertAccountsToDataloadSummaryRows(_accounts);
				_total = GetYearTotalsReportData.GetSubjurisdictionSubTotal(summaryRows, subjurisdictionName, _subjurisdictionYearTotals);
			}

			[Test][Retry(2)]
			public void CanceledBaseTax__should_be_the_sum_of_base_taxes_for_all_canceled_tax_records()
			{
				_total.CanceledBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void CanceledTaxRecordCount__should_be_the_number_of_tax_records_that_are_marked_canceled()
			{
				_total.CanceledTaxRecordCount.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count(x => x.CancelIndicator == CancelIndicatorType.Yes.Key));
			}

			[Test][Retry(2)]
			public void IsTotal__should_be__True()
			{
				_total.IsTotal.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void OutstandingBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Real_Personal_or_Oil()
			{
				_total.OutstandingBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingMineralBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Oil()
			{
				_total.OutstandingMineralBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingMineralPropertyCount__should_be_the_number_of_Oil_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingMineralPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingPersonalBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Personal()
			{
				_total.OutstandingPersonalBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingPersonalPropertyCount__should_be_the_number_of_Personal_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingPersonalPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingPropertyCount__should_be_the_number_of_accounts_with_non_paid_non_canceled_tax_records()
			{
				_total.OutstandingPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingRealBaseTax__should_be_the_non_paid_non_canceled_base_tax_sum_for_all_tax_records_in_accounts_of_type_Real()
			{
				_total.OutstandingRealBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real).SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void OutstandingRealPropertyCount__should_be_the_number_of_Personal_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingRealPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingRealPropertyCount__should_be_the_number_of_Real_Personal_and_Oil_accounts_that_have_non_paid_non_canceled_base_taxes()
			{
				_total.OutstandingPropertyCount.ShouldBeEqualTo(_enterprisePropertyAccounts.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Real || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Personal || PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.Oil).Count(x => x.TaxRecords.Any(y => y.CancelIndicator == CancelIndicatorType.No.Key && y.PaidIndicator != PaidIndicatorType.Yes.Key)));
			}

			[Test][Retry(2)]
			public void OutstandingTaxRecordCount__should_be_the_number_of_non_paid_non_canceled_tax_records_across_all_accounts()
			{
				_total.OutstandingTaxRecordCount.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator != PaidIndicatorType.Yes.Key));
			}

			[Test][Retry(2)]
			public void PaidBaseTax__should_be_the_sum_of_base_taxes_for_all_paid_tax_records()
			{
				_total.PaidBaseTax.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.No.Key && x.PaidIndicator == PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void PaidOrCanceledBaseTaxPercentage__should_be_the_ratio_of_base_taxes_for_paid_or_canceled_tax_records_to_the_total_basetax_of_all_tax_records()
			{
				var paidOrCanceledSum = _enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Where(x => x.CancelIndicator == CancelIndicatorType.Yes.Key || x.PaidIndicator == PaidIndicatorType.Yes.Key).Sum(x => x.BaseTax);
				var totalSum = _enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Sum(x => x.BaseTax);
				_total.PaidOrCanceledBaseTaxPercentage.ShouldBeEqualTo(100m * paidOrCanceledSum / totalSum);
			}

			[Test][Retry(2)]
			public void PaidOrCanceledTaxRecordCountPercentage__should_be_the_ratio_of_paid_or_canceled_tax_records_to_the_total_number_of_tax_records()
			{
				var totalTaxRecords = _enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count();
				_total.PaidOrCanceledTaxRecordCountPercentage.ShouldBeEqualTo(100m * (_total.PaidTaxRecordCount + _total.CanceledTaxRecordCount) / totalTaxRecords);
			}

			[Test][Retry(2)]
			public void PaidTaxRecordCount__should_be_the_number_of_tax_records_that_are_marked_paid()
			{
				_total.PaidTaxRecordCount.ShouldBeEqualTo(_enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Count(x => x.PaidIndicator == PaidIndicatorType.Yes.Key));
			}

			[Test][Retry(2)]
			public void PropertyCount__should_be_the_number_of_accounts()
			{
				_total.PropertyCount.ShouldBeEqualTo(_accounts.Count);
			}

			[Test][Retry(2)]
			public void SubjurisdictionName__should_be_the_given_subjurisdiction_name()
			{
				_total.SubjurisdictionName.ShouldBeEqualTo(subjurisdictionName);
			}

			[Test][Retry(2)]
			public void TaxYear_should_be__TOTAL()
			{
				_total.TaxYear.ShouldBeEqualTo("TOTAL");
			}

			[Test][Retry(2)]
			public void TotalBaseTax__should_be_base_tax_sum_for_all_tax_records_in_all_accounts()
			{
				_total.TotalBaseTax.ShouldBeEqualTo(_accounts.SelectMany(x => x.TaxRecords).Sum(x => x.BaseTax));
			}

			[Test][Retry(2)]
			public void TotalTaxRecordCount__should_be_the_total_number_of_tax_records_across_all_accounts()
			{
				_total.TotalTaxRecordCount.ShouldBeEqualTo(_accounts.SelectMany(x => x.TaxRecords).Count());
			}
		}

		[TestFixture]
		public class When_asked_to_GetSubjurisdictionTotalForSpecificYear
		{
			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_canceled__Should_not_include_it_in_the_outstanding_mineral_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingMineralPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_canceled__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_not_in_the_subjurisdiction__Should_not_include_it_in_the_outstanding_mineral_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "bar",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingMineralPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_not_in_the_subjurisdiction__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "bar",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_paid__Should_not_include_it_in_the_outstanding_mineral_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingMineralPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_oil_but_paid__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_canceled__Should_not_include_it_in_the_outstanding_personal_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPersonalPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_canceled__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_not_in_the_subjurisdiction__Should_not_include_it_in_the_outstanding_personal_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "bar",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPersonalPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_not_in_the_subjurisdiction__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "bar",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_paid__Should_not_include_it_in_the_outstanding_personal_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPersonalPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Personal_but_paid__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_canceled__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_canceled__Should_not_include_it_in_the_outstanding_real_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingRealPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_not_in_the_subjurisdiction__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "bar",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_not_in_the_subjurisdiction__Should_not_include_it_in_the_outstanding_real_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "bar",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingRealPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_paid__Should_not_include_it_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_account_with_property_type_Real_but_paid__Should_not_include_it_in_the_outstanding_real_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Yes.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingRealPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_oil_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_mineral_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingMineralPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_oil_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_other_than_real_oil_or_personal__Should_not_include_them_in_the_outstanding_property_count()
			{
				var accounts = PropertyAccountType.GetAll()
					.Where(x => x != PropertyAccountType.Oil)
					.Where(x => x != PropertyAccountType.Real)
					.Where(x => x != PropertyAccountType.Personal)
					.Select(x =>
						new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
						{
							PropertyType = x.Key,
							TaxRecords = new List<TaxRecord>()
						})
					.Cast<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>()
					.ToArray();
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Personal_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_personal_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPersonalPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Personal_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Real_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_accounts_with_property_type_Real_in_the_requested_subjurisdiction_and_unpaid_and_not_canceled__Should_include_them_in_the_outstanding_real_property_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Half.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					},
					new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "foo",
								PaidIndicator = PaidIndicatorType.No.Key,
								CancelIndicator = CancelIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("foo", "", accounts, 2017);
				result.OutstandingRealPropertyCount.ShouldBeEqualTo(accounts.Length);
			}

			[Test][Retry(2)]
			public void Given_base_tax_greater_than_zero__should_set_OutstandingBaseTaxPercentage_to_ratio_of_outstanding_base_tax_divided_by_total_base_tax()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				Math.Round(result.OutstandingBaseTaxPercentage, 2).ShouldBeEqualTo(Math.Round(100.0m * 1 / 3, 2));
			}

			[Test][Retry(2)]
			public void Given_base_tax_greater_than_zero__should_set_PaidOrCanceledBaseTaxPercentage_to_ratio_of_paid_and_canceled_base_taxes_divided_by_total_base_tax()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				Math.Round(result.PaidOrCanceledBaseTaxPercentage, 2).ShouldBeEqualTo(Math.Round(100.0m * 2 / 3, 2));
			}

			[Test][Retry(2)]
			public void Given_total_base_tax_is_zero__should_set_OutstandingBaseTaxPercentage_to_0()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = -1, // negative so it sums to 0
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};

				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.OutstandingBaseTaxPercentage.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_total_base_tax_is_zero__should_set_PaidOrCanceledBaseTaxPercentage_to_100()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = -1, // negative so it sums to zero
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};

				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.PaidOrCanceledBaseTaxPercentage.ShouldBeEqualTo(100);
			}

			[Test][Retry(2)]
			public void Given_total_item_count_greater_than_zero__should_set_PaidOrCanceledItemCountPercentage_to_ratio_of_paid_and_canceled_item_counts_divided_by_total_item_count()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};

				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				Math.Round(result.PaidOrCanceledTaxRecordCountPercentage, 2).ShouldBeEqualTo(Math.Round(100.0m * 3 / 4, 2));
			}

			[Test][Retry(2)]
			public void Given_total_item_count_is_zero__should_set_PaidOrCanceledItemCountPercentage_to_100()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>()
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.PaidOrCanceledTaxRecordCountPercentage.ShouldBeEqualTo(100);
			}

			[Test][Retry(2)]
			public void Should_set_canceled_base_tax_to_the_sum_of_the_canceled_base_taxes()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};

				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.CanceledBaseTax.ShouldBeEqualTo(3);
			}

			[Test][Retry(2)]
			public void Should_set_canceled_item_count_to_the_number_of_canceled_tax_records()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.CanceledTaxRecordCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_base_tax_to_the_sum_of_the_outstanding_base_taxes()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.OutstandingBaseTax.ShouldBeEqualTo(3);
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_item_count_to_the_number_of_tax_records_with_outstanding_taxes()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.OutstandingTaxRecordCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_mineral_base_tax_to_the_sum_of_the_outstanding_base_taxes_where_the_account_type_is_oil()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.OutstandingMineralBaseTax.ShouldBeEqualTo(3);
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_personal_base_tax_to_the_sum_of_the_outstanding_base_taxes_where_the_account_type_is_personal()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.OutstandingPersonalBaseTax.ShouldBeEqualTo(3);
			}

			[Test][Retry(2)]
			public void Should_set_outstanding_real_base_tax_to_the_sum_of_the_outstanding_base_taxes_where_the_account_type_is_real()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.OutstandingRealBaseTax.ShouldBeEqualTo(3);
			}

			[Test][Retry(2)]
			public void Should_set_paid_base_tax_to_the_sum_of_the_paid_base_taxes()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};

				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.PaidBaseTax.ShouldBeEqualTo(3);
			}

			[Test][Retry(2)]
			public void Should_set_paid_item_count_to_the_number_of_tax_records_with_paid_taxes()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.PaidTaxRecordCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Should_set_the_subjurisdiction_name_to_the_given_subjurisdiction_name()
			{
				const string subjurisdictionName = "foo";
				var accounts = Array.Empty<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", subjurisdictionName, accounts, 2017);
				result.SubjurisdictionName.ShouldBeEqualTo(subjurisdictionName);
			}

			[Test][Retry(2)]
			public void Should_set_the_tax_year_to_the_given_tax_year()
			{
				var accounts = Array.Empty<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				const int taxYear = 2017;
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, taxYear);
				result.TaxYear.ShouldBeEqualTo(taxYear.ToString());
			}

			[Test][Retry(2)]
			public void Should_set_total_base_tax_to_the_sum_of_the_all_base_taxes()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.TotalBaseTax.ShouldBeEqualTo(3);
			}

			[Test][Retry(2)]
			public void Should_set_total_item_count_to_the_number_of_tax_records()
			{
				var accounts = new ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId[]
				{
					new EnterprisePropertyAccount
					{
						PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								BaseTax = 2,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								TaxYear = 2017
							},
							new TaxRecord
							{
								BaseTax = 1,
								SubjurisdictionKey = "",
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								TaxYear = 2017
							}
						}
					}
				};
				var result = GetYearTotalsReportData.GetSubjurisdictionTotalForSpecificYear("", "", accounts, 2017);
				result.TotalTaxRecordCount.ShouldBeEqualTo(2);
			}
		}

		[TestFixture]
		public class When_asked_to_GetSubjurisdictionYearTotals
		{
			[Test][Retry(2)]
			public void Given_no_year_totals__should_return_an_empty_list()
			{
				// ReSharper disable once CollectionNeverUpdated.Local
				var accounts = new List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				// ReSharper disable once CollectionNeverUpdated.Local
				var result = GetYearTotalsReportData.GetSubjurisdictionYearTotals("", "", accounts);
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_year_totals__should_return_a_list_containing_1_entry_for_each_tax_year()
			{
				const string subjurisdictionKey = "subj";

				var enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "other",
						PropertyType = PropertyAccountType.Other.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2016,
								BaseTax = 1,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "canceled",
						PropertyType = PropertyAccountType.MobileHome.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "real",
						PropertyType = PropertyAccountType.Real.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 3,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Half.Key,
								SubjurisdictionKey = subjurisdictionKey
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 2,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "personal",
						PropertyType = PropertyAccountType.Personal.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2015,
								BaseTax = 4,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Quarter.Key,
								SubjurisdictionKey = subjurisdictionKey
							},
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 5,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.Yes.Key,
								SubjurisdictionKey = subjurisdictionKey
							},
							new TaxRecord
							{
								TaxYear = 2014,
								BaseTax = 6,
								CancelIndicator = CancelIndicatorType.Yes.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "test",
						AccountNumber = "mineral",
						PropertyType = PropertyAccountType.Oil.Description,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = 2013,
								BaseTax = 7,
								CancelIndicator = CancelIndicatorType.No.Key,
								PaidIndicator = PaidIndicatorType.No.Key,
								SubjurisdictionKey = subjurisdictionKey
							}
						}
					}
				};

				var accounts = enterprisePropertyAccounts
					.Select(x => new TaxRecordsPropertyTypeAndEnterprisePropertyAccountId
					{
						EnterprisePropertyAccountId = x.EnterprisePropertyAccountId,
						PropertyType = x.PropertyType,
						TaxRecords = x.TaxRecords
					})
					.ToList();

				const string subjurisdictionName = "Subway";
				var result = GetYearTotalsReportData.GetSubjurisdictionYearTotals(subjurisdictionKey, subjurisdictionName, accounts);
				result.Count.ShouldBeEqualTo(accounts.SelectMany(x => x.TaxRecords).Select(x => x.TaxYear).Distinct().Count());
				result.First().TaxYear.ShouldBeEqualTo("2013");
			}
		}

		[TestFixture]
		public class When_asked_to_GetYearTotalsRowsForJurisdiction
		{
			[Test][Retry(2)]
			public void Should_set_JurisdictionName_to_ContractSortName_if_the_jurisdiction_has_a_primary_dataload()
			{
				var request = new YearTotalsReportRequest
				{
					Jurisdiction = new Jurisdiction
					{
						JurisdictionCode = "L011",
						ContractSortName = "Foo",
					}
				};
				var accounts = new List<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				// ReSharper disable once CollectionNeverUpdated.Local
				var subjurisdictionYearTotals = new List<YearTotalClient>();
				var result = GetYearTotalsRowsForJurisdiction(request, accounts, subjurisdictionYearTotals);
				result.JurisdictionName.ShouldBeEqualTo(request.Jurisdiction.JurisdictionCode + ": " + request.Jurisdiction.GetContractSortNameWithOfflineStatus());
			}

			private static YearTotalClient GetYearTotalsRowsForJurisdiction(YearTotalsReportRequest request, IEnumerable<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId> accounts, List<YearTotalClient> subjurisdictionYearTotals)
			{
				var summaryRows = GetYearTotalsReportData.ConvertAccountsToDataloadSummaryRows(accounts);
				return GetYearTotalsReportData.GetYearTotalsRowsForJurisdiction(request, summaryRows, subjurisdictionYearTotals);
			}

			[Test][Retry(2)]
			public void Should_set_JurisdictionName_to_ContractSortName_plus_offline_warning_if_the_jurisdiction_has_no_primary_dataload()
			{
				var request = new YearTotalsReportRequest
				{
					Jurisdiction = new Jurisdiction
					{
						JurisdictionCode = "L011",
						ContractSortName = "Foo"
					}
				};
				var accounts = new List<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				// ReSharper disable once CollectionNeverUpdated.Local
				var subjurisdictionYearTotals = new List<YearTotalClient>();
				var result = GetYearTotalsRowsForJurisdiction(request, accounts, subjurisdictionYearTotals);
				result.JurisdictionName.ShouldBeEqualTo(request.Jurisdiction.JurisdictionCode + ": " + request.Jurisdiction.GetContractSortNameWithOfflineStatus());
			}

			[Test][Retry(2)]
			public void Should_set_SubjurisdictionName()
			{
				var request = new YearTotalsReportRequest
				{
					Jurisdiction = new Jurisdiction
					{
						JurisdictionCode = "L011",
						ContractSortName = "Foo"
					}
				};
				var accounts = new List<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId>();
				// ReSharper disable once CollectionNeverUpdated.Local
				var subjurisdictionYearTotals = new List<YearTotalClient>();
				var result = GetYearTotalsRowsForJurisdiction(request, accounts, subjurisdictionYearTotals);
				result.SubjurisdictionName.ShouldBeEqualTo("Summary for " + request.Jurisdiction.JurisdictionCode + ": " + request.Jurisdiction.ContractSortName);
			}
		}
	}
}