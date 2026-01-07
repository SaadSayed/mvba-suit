using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	[UsedImplicitly]
	public class StartDataloadLoadTests
	{
		[TestFixture]
		public class When_asked_to_SetSuitFields
		{
			[Test][Retry(2)]
			public void Given_the_first_non_empty_suit_cause_number_is_in_the_first_record__should_take_it()
			{
				var record1 = new DataloadAccountTaxRecord
				{
					CauseNumber = "P",
					JudgmentDate = "2018/09/24",
				};

				var record2 = new DataloadAccountTaxRecord
				{
					CauseNumber = "Q",
					JudgmentDate = "2018/10/01",
				};
				var propertyAccount = new PropertyAccount();
				StartDataloadLoadAsync.SetSuitFields(new List<DataloadAccountTaxRecord>{ record1, record2 }, propertyAccount);
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo("P");
			}

			[Test][Retry(2)]
			public void Given_the_first_non_empty_suit_cause_number_is_in_the_last_record__should_take_it()
			{
				var record1 = new DataloadAccountTaxRecord
				{
					CauseNumber = "",
					JudgmentDate = "2018/09/24",
				};

				var record2 = new DataloadAccountTaxRecord
				{
					CauseNumber = "Q",
					JudgmentDate = "2018/10/01",
				};

				var propertyAccount = new PropertyAccount();
				StartDataloadLoadAsync.SetSuitFields(new List<DataloadAccountTaxRecord> { record1, record2 }, propertyAccount);
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo("Q");
			}
			[Test][Retry(2)]
			public void Given_the_first_non_empty_suit_cause_number_is_in_the_first_record__should_take_its_judgment_date()
			{
				var record1 = new DataloadAccountTaxRecord
				{
					CauseNumber = "P",
					JudgmentDate = "2018/09/24",
				};

				var record2 = new DataloadAccountTaxRecord
				{
					CauseNumber = "Q",
					JudgmentDate = "2018/10/01",
				};

				var propertyAccount = new PropertyAccount();
				StartDataloadLoadAsync.SetSuitFields(new List<DataloadAccountTaxRecord> { record1, record2 }, propertyAccount);
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(new DateTime(2018, 9 ,24));
			}

			[Test][Retry(2)]
			public void Given_the_first_non_empty_suit_cause_number_is_in_the_last_record__should_take_its_judgment_date()
			{
				var record1 = new DataloadAccountTaxRecord
				{
					CauseNumber = "",
					JudgmentDate = "2018/09/24",
				};

				var record2 = new DataloadAccountTaxRecord
				{
					CauseNumber = "Q",
					JudgmentDate = "2018/10/01",
				};

				var propertyAccount = new PropertyAccount();
				StartDataloadLoadAsync.SetSuitFields(new List<DataloadAccountTaxRecord> { record1, record2 }, propertyAccount);
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(new DateTime(2018, 10, 1));
			}
		}

		[TestFixture]
		public class When_asked_to_SetBankruptcyFields
		{
			[Test][Retry(2)]
			public void Given_the_first_non_empty_suit_cause_number_is_in_the_first_record__should_take_it()
			{
				var record1 = new DataloadAccountTaxRecord
				{
					Bankruptcy = "P"
				};

				var record2 = new DataloadAccountTaxRecord
				{
					Bankruptcy = "Q"
				};
				var propertyAccount = new PropertyAccount();
				StartDataloadLoadAsync.SetBankruptcyFields(new List<DataloadAccountTaxRecord> { record1, record2 }, propertyAccount);
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo("P");
			}

			[Test][Retry(2)]
			public void Given_the_first_non_empty_suit_cause_number_is_in_the_last_record__should_take_it()
			{
				var record1 = new DataloadAccountTaxRecord
				{
					Bankruptcy = ""
				};

				var record2 = new DataloadAccountTaxRecord
				{
					Bankruptcy = "Q"
				};

				var propertyAccount = new PropertyAccount();
				StartDataloadLoadAsync.SetBankruptcyFields(new List<DataloadAccountTaxRecord> { record1, record2 }, propertyAccount);
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo("Q");
			}
		}

		[TestFixture]
		public class When_asked_to_OrderRecords
		{
			[Test][Retry(2)]
			public void Given_two_records_with_different_property_account_types__should_return_the_one_with_the_lower_display_order_number()
			{

				var jurisdiction = new Jurisdiction { JurisdictionCode = "L11" };
				foreach (var type1 in PropertyAccountType.GetAll())
				{
					foreach (var type2 in PropertyAccountType.GetAll())
					{
						if (type1 == type2)
						{
							continue;
						}

						var record1 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2018", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };
						var record2 = new DataloadAccountTaxRecord { PropertyType = type2.Key, TaxYear = "2018", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };
						var expect = type1.DisplayOrderNumber < type2.DisplayOrderNumber ? record1 : record2;
						var subjurisdictionCache = new SubjurisdictionCache(null);
						subjurisdictionCache.Add(new Subjurisdiction{SubjurisdictionCode= "ABC", Jurisdiction = jurisdiction, DisplayOrderNumber= 3});
						var result = StartDataloadLoadAsync.OrderRecords(new List<DataloadAccountTaxRecord> { record1, record2 }, subjurisdictionCache);
						result.First().ShouldBeSameInstanceAs(expect);
					}
				}
			}
			[Test][Retry(2)]
			public void Given_two_records_with_the_same_property_account_types_but_different_tax_years__should_return_the_one_with_the_higher_tax_year()
			{
				var jurisdiction = new Jurisdiction { JurisdictionCode = "L11" };
				foreach (var type1 in PropertyAccountType.GetAll())
				{
					var record1 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2017", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };
					var record2 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2018", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };
					var record3 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2016", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };
					var expect = record2;
					var subjurisdictionCache = new SubjurisdictionCache(null);
					subjurisdictionCache.Add(new Subjurisdiction { SubjurisdictionCode = "ABC", Jurisdiction = jurisdiction, DisplayOrderNumber = 3 });
					var result = StartDataloadLoadAsync.OrderRecords(new List<DataloadAccountTaxRecord> { record1, record2, record3 }, subjurisdictionCache);
					result.First().ShouldBeSameInstanceAs(expect);
				}
			}
			[Test][Retry(2)]
			public void Given_two_records_with_the_same_property_account_types_and_tax_years_but_different_subjurisdictions__should_return_the_one_with_the_lower_subjurisdiction_display_order_number()
			{
				var jurisdiction = new Jurisdiction { JurisdictionCode = "L11" };
				foreach (var type1 in PropertyAccountType.GetAll())
				{
					var record1 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2017", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };
					var record2 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2017", SubjurisdictionCode = "XYZ", JurisdictionCode = jurisdiction.JurisdictionCode };
					var record3 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2016", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };

                    var expect = record1;
					var subjurisdictionCache = new SubjurisdictionCache(null);
					subjurisdictionCache.Add(new Subjurisdiction { Id = 1, SubjurisdictionCode = "ABC", Jurisdiction = jurisdiction, DisplayOrderNumber = 3 });
					subjurisdictionCache.Add(new Subjurisdiction{ Id = 2, SubjurisdictionCode = "XYZ", Jurisdiction = jurisdiction, DisplayOrderNumber = 4});
					var result = StartDataloadLoadAsync.OrderRecords(new List<DataloadAccountTaxRecord> { record1, record2, record3 }, subjurisdictionCache);
					result.First().ShouldBeSameInstanceAs(expect);
				}
			}
			[Test][Retry(2)]
			public void Given_two_records_with_the_same_property_account_types_and_tax_years_but_different_subjurisdictions_and_one_subjurisdiction_code_is_unknown__should_return_the_other_record()
			{
				var jurisdiction = new Jurisdiction { JurisdictionCode = "L11" };
				foreach (var type1 in PropertyAccountType.GetAll())
				{
					var record1 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2017", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode};
					var record2 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2017", SubjurisdictionCode = "XYZ", JurisdictionCode = jurisdiction.JurisdictionCode };
					var record3 = new DataloadAccountTaxRecord { PropertyType = type1.Key, TaxYear = "2016", SubjurisdictionCode = "ABC", JurisdictionCode = jurisdiction.JurisdictionCode };

					var expect = record2;
					var subjurisdictionCache = new SubjurisdictionCache(null, false);
					subjurisdictionCache.Add(new Subjurisdiction { SubjurisdictionCode = "XYZ", Jurisdiction = jurisdiction, DisplayOrderNumber = 4 });
					var result = StartDataloadLoadAsync.OrderRecords(new List<DataloadAccountTaxRecord> { record1, record2, record3 }, subjurisdictionCache);
					result.First().ShouldBeSameInstanceAs(expect);
				}
			}
		}

		[TestFixture]
		public class When_asked_to_UpdateHolds
		{
			[Test][Retry(2)]
			public void Given_a_local_hold_that_came_from_mvba_and_no_matching_hold_in_the_dataload_account__should_preserve_the_hold()
			{
				var localHold = new PropertyAccountHold
				{
					HoldKey = "A",
					AlteringUser = "Bob",
					Date = new DateTime(2018, 1, 24)
				};
				var localHolds = new List<PropertyAccountHold>
				{
					localHold
				};
				var dlAccount = new PropertyAccount
				{
					Holds = new List<PropertyAccountHold>()
				};
                var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					Holds = localHolds
				};
				FilterDataloadAccounts.UpdateHolds(dlAccount, enterprisePropertyAccount, Fetch);
				dlAccount.Holds.ShouldNotBeNull();
				dlAccount.Holds.Count.ShouldBeEqualTo(1);
				dlAccount.Holds.First().ShouldBeSameInstanceAs(localHold);
				dlAccount.Holds.First().HoldKey.ShouldBeEqualTo("A");
				dlAccount.Holds.First().AlteringUser.ShouldBeEqualTo("Bob");
				dlAccount.Holds.First().Date.ShouldBeEqualTo(new DateTime(2018, 1, 24));
                return;
                IReadOnlyList<PropertyAccountHold> Fetch(string x) => localHolds;
            }

			[Test][Retry(2)]
			public void Given_a_local_hold_that_came_from_the_client_and_no_matching_hold_in_the_dataload_account__should_delete_the_hold()
			{
				var localHolds = new List<PropertyAccountHold>
				{
					new PropertyAccountHold
					{
						HoldKey = "A",
						AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName
					}
				};
				var dlAccount = new PropertyAccount
				{
					Holds = new List<PropertyAccountHold>()
				};
                var existingAccountHashes = new EnterprisePropertyAccount
				{
					Holds = localHolds
				};
				FilterDataloadAccounts.UpdateHolds(dlAccount, existingAccountHashes, Fetch);
				dlAccount.Holds.ShouldNotBeNull();
				dlAccount.Holds.Count.ShouldBeEqualTo(0);
                return;
                IReadOnlyList<PropertyAccountHold> Fetch(string x) => localHolds;
            }

			[Test][Retry(2)]
			public void Given_same_hold_type_in_local_and_dataload_account_and_localHold_came_from_mvba__should_change_altering_user_to_client()
			{
				var localHolds = new List<PropertyAccountHold>
				{
					new PropertyAccountHold
					{
						HoldKey = "A",
						AlteringUser = "Bob"
					}
				};
				var dlAccount = new PropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "A",
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName
						}
					}
				};
                var existingAccountHashes = new EnterprisePropertyAccount
				{
					Holds = localHolds
				};
				FilterDataloadAccounts.UpdateHolds(dlAccount, existingAccountHashes, Fetch);
				dlAccount.Holds.ShouldNotBeNull();
				dlAccount.Holds.Count.ShouldBeEqualTo(1);
				dlAccount.Holds.First().HoldKey.ShouldBeEqualTo("A");
				dlAccount.Holds.First().AlteringUser.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
                return;
                IReadOnlyList<PropertyAccountHold> Fetch(string x) => localHolds;
            }

			[Test][Retry(2)]
			public void Given_same_hold_type_in_local_and_dataload_account_and_localHold_came_from_mvba__should_preserve_mvba_create_date()
			{
				var localHolds = new List<PropertyAccountHold>
				{
					new PropertyAccountHold
					{
						HoldKey = "A",
						AlteringUser = "Bob",
						Date = new DateTime(2000, 1, 1)
					}
				};
				var dlAccount = new PropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "A",
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2018, 1, 24)
						}
					}
				};
                var existingAccountHashes = new EnterprisePropertyAccount
				{
					Holds = localHolds
				};
				FilterDataloadAccounts.UpdateHolds(dlAccount, existingAccountHashes, Fetch);
				dlAccount.Holds.ShouldNotBeNull();
				dlAccount.Holds.Count.ShouldBeEqualTo(1);
				dlAccount.Holds.First().HoldKey.ShouldBeEqualTo("A");
				dlAccount.Holds.First().Date.ShouldBeEqualTo(new DateTime(2000, 1, 1));
                return;
                IReadOnlyList<PropertyAccountHold> Fetch(string x) => localHolds;
            }

			[Test][Retry(2)]
			public void Given_same_hold_type_in_local_and_dataload_account_and_localHold_came_from_the_client_and_dlHold_came_from_mvba__should_change_altering_user_to_mvba_and_use_mvba_date()
			{
				// b/c the client removed the hold but one of our users added it back
				var localHolds = new List<PropertyAccountHold>
				{
					new PropertyAccountHold
					{
						HoldKey = "A",
						AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName
					}
				};
				var dlHold = new PropertyAccountHold
				{
					HoldKey = "A",
					AlteringUser = "Bob",
					Date = new DateTime(2018, 1, 24)
				};
				var dlAccount = new PropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						dlHold
					}
				};
                var existingAccountHashes = new EnterprisePropertyAccount
				{
					Holds = localHolds
				};
				FilterDataloadAccounts.UpdateHolds(dlAccount, existingAccountHashes, Fetch);
				dlAccount.Holds.ShouldNotBeNull();
				dlAccount.Holds.Count.ShouldBeEqualTo(1);
				dlAccount.Holds.First().ShouldBeSameInstanceAs(dlHold);
				dlAccount.Holds.First().HoldKey.ShouldBeEqualTo("A");
				dlAccount.Holds.First().AlteringUser.ShouldBeEqualTo("Bob");
				dlAccount.Holds.First().Date.ShouldBeEqualTo(new DateTime(2018, 1, 24));
                return;
                IReadOnlyList<PropertyAccountHold> Fetch(string x) => localHolds;
            }
		}

		[TestFixture]
		public class When_asked_to_convert_the_DelinquencyDate
		{
			[Test][Retry(2)]
			public void Given_a_tax_record_with_non_half_pay_paid_indicator__should_use_the_given_delinquency_date()
			{
				var record = new DataloadAccountTaxRecord
				{
					PaidIndicator = "Regular",
					DelinquencyDate = "2016/02/01"
				};
				var taxRecord = new TaxRecord();
				StartDataloadLoadAsync.SetDelinquencyDate(record, taxRecord);
				taxRecord.DelinquencyDate.PropertiesShouldBeEqualTo(new DateTime(2016, 2, 1));
			}

			[Test][Retry(2)]
			public void Given_a_tax_record_with_half_pay_paid_indicator_and_delinquency_month_not_equal_to_2__should_use_the_given_delinquency_date()
			{
				var record = new DataloadAccountTaxRecord
				{
					PaidIndicator = "Half",
					DelinquencyDate = "2016/03/01"
				};
				var taxRecord = new TaxRecord();
				StartDataloadLoadAsync.SetDelinquencyDate(record, taxRecord);
				taxRecord.DelinquencyDate.PropertiesShouldBeEqualTo(new DateTime(2016, 3, 1));
			}

			[Test][Retry(2)]
			public void Given_a_tax_record_with_half_pay_paid_indicator_and_delinquency_month_equal_to_2__should_change_the_delinquency_date_to_July()
			{
				var record = new DataloadAccountTaxRecord
				{
					PaidIndicator = "Half",
					DelinquencyDate = "2016/02/01"
				};
				var taxRecord = new TaxRecord();
				StartDataloadLoadAsync.SetDelinquencyDate(record, taxRecord);
				taxRecord.DelinquencyDate.PropertiesShouldBeEqualTo(new DateTime(2016, 7, 1));
			}
		}
	}
}