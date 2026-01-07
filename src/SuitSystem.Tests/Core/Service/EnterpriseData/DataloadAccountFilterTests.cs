using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Tests.Core.Service.EnterpriseData
{
	[UsedImplicitly]
	public class DataloadAccountFilterTests
	{
		[TestFixture]
		public class When_asked_to_CleanTaxOfficeCommentHistory
		{
			[Test][Retry(2)]
			public void Given_no_entries__nothing_should_change()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>()
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(0);
			}
			

			[Test][Retry(2)]
			public void Given_only_non_TaxOfficeComment_entries__nothing_should_change()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Suit.Description
						}
					}
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_2_TaxOfficeComment_with_different_Description__should_keep_both()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.TaxOfficeComment.Description,
							Description = "BAD ADDRESS"
						},
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.TaxOfficeComment.Description,
							Description = "MOVED"
						}
					}
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_2_TaxOfficeComment_with_same_Description__should_keep_earliest_CreateDate()
			{
				var expected = new DateTime(2019, 1, 1);
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2020, 2, 19),
							TypeCode = PropertyAccountHistoryType.TaxOfficeComment.Description,
							Description = "BAD ADDRESS"
						},
						new PropertyAccountHistory
						{
							CreateDate = expected,
							TypeCode = PropertyAccountHistoryType.TaxOfficeComment.Description,
							Description = "BAD ADDRESS"
						}
					}
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(1);
				input.History.Single().CreateDate.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_1_TaxOfficeComment_and_1_DataLoad_with_different_Description__should_keep_both_and_change_types_to_TaxOfficeComment()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.DataLoad.Description,
							Description = "BAD ADDRESS"
						},
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.TaxOfficeComment.Description,
							Description = "MOVED"
						}
					}
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(2);
				input.History.ForEach(x => x.TypeCode.ShouldBeEqualTo(PropertyAccountHistoryType.TaxOfficeComment.Description));
			}

			[Test][Retry(2)]
			public void Given_1_DataLoad__should_change_type_to_TaxOfficeComment()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.DataLoad.Description,
							Description = "BAD ADDRESS"
						}
					}
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(1);
				input.History.Single().TypeCode.ShouldBeEqualTo(PropertyAccountHistoryType.TaxOfficeComment.Description);
			}

			[Test][Retry(2)]
			public void Given_1_TaxOfficeComment_and_non_TaxOfficeComment__should_keep_all()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.DataLoad.Description,
							Description = "BAD ADDRESS"
						},
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							Description = "BAD ADDRESS"
						}
					}
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(2);
			}
			[Test][Retry(2)]
			public void Given_2_identical_TaxOfficeComment_and_non_TaxOfficeComment__should_keep_unique_TaxOfficeComment_and_all_non_TaxOfficeComment()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 1, 1),
							TypeCode = PropertyAccountHistoryType.DataLoad.Description,
							Description = "BAD ADDRESS"
						},
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2019, 1, 1),
							TypeCode = PropertyAccountHistoryType.DataLoad.Description,
							Description = "BAD ADDRESS"
						},
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2020, 1, 1),
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
						}
					}
				};
				FilterDataloadAccounts.CleanTaxOfficeCommentHistory(input);
				input.History.Count.ShouldBeEqualTo(2);
				input.History.First().TypeCode.ShouldBeEqualTo(PropertyAccountHistoryType.TaxOfficeComment.Description);
				input.History.Last().TypeCode.ShouldBeEqualTo(PropertyAccountHistoryType.AddressHistory.Description);
			}
		}

		[TestFixture]
		public class When_asked_to_CleanAddressHistory
		{
			[Test][Retry(2)]
			public void Given_no_entries__nothing_should_change()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>()
				};
				FilterDataloadAccounts.CleanAddressHistory(input);
				input.History.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_only_non_AddressHistory_entries__nothing_should_change()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Suit.Description
						}
					}
				};
				FilterDataloadAccounts.CleanAddressHistory(input);
				input.History.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_2_AddressHistory_with_same_Description_but_one_null_OwnerDetails_and_one_non_null_OwnerDetails__should_keep_both()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							OwnerDetails = null
						},
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							OwnerDetails = new Owner()
						}
					}
				};
				FilterDataloadAccounts.CleanAddressHistory(input);
				input.History.Count.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_2_AddressHistory_with_different_Description__should_keep_both()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							Description = "X",
							OwnerDetails = null
						},
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							Description = "Y",
							OwnerDetails = null
						}
					}
				};
				FilterDataloadAccounts.CleanAddressHistory(input);
				input.History.Count.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_2_AddressHistory_with_same_Description_and_different_Owner_hashes__should_keep_both()
			{
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							Description = "X",
							OwnerDetails = new Owner
							{
								Name = "Bob"
							}
						},
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							Description = "X",
							OwnerDetails = new Owner
							{
								Name = "Mary"
							}
						}
					}
				};
				FilterDataloadAccounts.CleanAddressHistory(input);
				input.History.Count.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_2_AddressHistory_with_same_Description_but_same_Owner_hashes__should_keep_the_one_with_earliest_CreateDate()
			{
				var earliestDate = new DateTime(2018, 1,1);
				var input = new PropertyAccount
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2019, 1,1),
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							Description = "X",
							OwnerDetails = new Owner
							{
								Name = "Bob"
							}
						},
						new PropertyAccountHistory
						{
							CreateDate = earliestDate,
							TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
							Description = "X",
							OwnerDetails = new Owner
							{
								Name = "Bob"
							}
						}
					}
				};
				FilterDataloadAccounts.CleanAddressHistory(input);
				input.History.Count.ShouldBeEqualTo(1);
				input.History.Single().CreateDate.ShouldBeEqualTo(earliestDate);
			}
		}

		[TestFixture]
		public class When_asked_to_FilterAccountTaxRecords
		{
			[Test][Retry(2)]
			public void Given_any_canceled_tax_records__should_remove_them()
			{
				var taxRecords = new List<TaxRecord>
				{
					new TaxRecord
					{
						CancelIndicator = CancelIndicatorType.Yes.Key
					}
				};
				var filtered = FilterDataloadAccounts.FilterAccountTaxRecords(taxRecords);
				filtered.Count.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_any_paid_tax_records__should_remove_them()
			{
				var taxRecords = new List<TaxRecord>
				{
					new TaxRecord
					{
						PaidIndicator = "Yes"
					}
				};
				var filtered = FilterDataloadAccounts.FilterAccountTaxRecords(taxRecords);
				filtered.Count.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_any_non_paid_non_canceled_tax_records__should_order_them_by_tax_year_and_subjurisdiction_key()
			{
				var taxRecords = new List<TaxRecord>
				{
					new TaxRecord
					{
						TaxYear = 2018,
						SubjurisdictionKey = "B2"
					},
					new TaxRecord
					{
						TaxYear = 2018,
						SubjurisdictionKey = "B1"
					},
					new TaxRecord
					{
						TaxYear = 2017,
						SubjurisdictionKey = "B2"
					},
					new TaxRecord
					{
						TaxYear = 2017,
						SubjurisdictionKey = "B1"
					},
				};
				var filtered = FilterDataloadAccounts.FilterAccountTaxRecords(taxRecords);
				filtered.Count.ShouldBeEqualTo(4);

				filtered[0].TaxYear.ShouldBeEqualTo(2017);
				filtered[1].TaxYear.ShouldBeEqualTo(2017);
				filtered[2].TaxYear.ShouldBeEqualTo(2018);
				filtered[3].TaxYear.ShouldBeEqualTo(2018);

				filtered[0].SubjurisdictionKey.ShouldBeEqualTo("B1");
				filtered[1].SubjurisdictionKey.ShouldBeEqualTo("B2");
				filtered[2].SubjurisdictionKey.ShouldBeEqualTo("B1");
				filtered[3].SubjurisdictionKey.ShouldBeEqualTo("B2");
			}
		}
		[TestFixture]
		public class When_asked_to_PreserveTaxRollOwnerAddress_from_a_OneOffEnterprisePropertyAccount
		{
			private readonly DateTime _dataloadDate = new DateTime(2018, 9, 21);
			private readonly DateTime _currentDateTime = new DateTime(2018, 10, 11);

			[Test][Retry(2)]
			public void Given_the_address_changed__should_not_preserve_the_current_effective_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "100 Main St",
							EffectiveDate = new DateTime(2018, 1, 1)
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							EffectiveDate = new DateTime(2018, 8, 29)
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
				propertyAccount.TaxRollOwner.Address.EffectiveDate.ShouldBeEqualTo(new DateTime(2018, 8, 29));
			}
			[Test][Retry(2)]
			public void Given_the_address_changed__should_keep_the_new_return_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "100 Main St",
							ReturnDate = null
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							ReturnDate = new DateTime(2018, 8, 29)
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
				propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeEqualTo(new DateTime(2018, 8, 29));
			}
			[Test][Retry(2)]
			public void Given_the_address_changed__should_set_history_CreateDate_to_the_current_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "100 Main St",
							ReturnDate = null
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							ReturnDate = new DateTime(2018, 8, 29)
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.History.Count.ShouldBeEqualTo(1);
				propertyAccount.History.Single().CreateDate.ShouldBeEqualTo(_currentDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC());
			}
			[Test][Retry(2)]
			public void Given_the_address_changed__should_set_history_EventDate_to_the_dataload_file_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "100 Main St",
							ReturnDate = null
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							ReturnDate = new DateTime(2018, 8, 29)
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.History.Count.ShouldBeEqualTo(1);
				propertyAccount.History.Single().EventDate.ShouldBeEqualTo(_dataloadDate);
			}

			[Test][Retry(2)]
			public void Given_the_address_changed__should_set_the_add_date_to_the_dataload_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "100 Main St",
							ReturnDate = null
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							ReturnDate = new DateTime(2018, 8, 29)
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
				propertyAccount.TaxRollOwner.Address.AddressAddDate.ShouldBeEqualTo(_dataloadDate);
			}
			[Test][Retry(2)]
			public void Given_the_address_did_not_change_and_the_current_return_date_is_null__should_keep_the_new_return_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							ReturnDate = null
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							ReturnDate = new DateTime(2018, 8, 29)
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
				propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeEqualTo(new DateTime(2018, 8, 29));
			}
			[Test][Retry(2)]
			public void Given_the_address_did_not_change_and_the_current_return_date_is_not_null_and_there_are_supporting_history_records__should_keep_the_current_return_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							ReturnDate = new DateTime(2018, 1, 1)
						}
					},
                    History = new List<PropertyAccountHistory>
                    {
                        new PropertyAccountHistory
                        {
                            Description = "Mail returned for: foo",
                            OwnerDetails = new Owner
                            {
                                Address = new Address
                                {
                                    Street = "700 jeffrey way"
                                }
                            }
                        }
                    }
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way"
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
				propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeEqualTo(new DateTime(2018, 1, 1));
			}
			[Test][Retry(2)]
			public void Given_the_address_did_not_change__should_preserve_the_current_effective_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							EffectiveDate = new DateTime(2018, 1, 1)
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							EffectiveDate = new DateTime(2018, 8, 29)
						}
					}
				};
				FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
				propertyAccount.TaxRollOwner.Address.EffectiveDate.ShouldBeEqualTo(new DateTime(2018, 1, 1));
			}
		}
		[TestFixture]
		public class When_asked_to_PreserveTaxRollOwnerAddress_from_an_EnterprisePropertyAccount
		{
            private readonly DateTime _dataloadDate = new DateTime(2018, 9, 21);
            private readonly DateTime _currentDateTime = new DateTime(2018, 10, 11);

            [Test][Retry(2)]
            public void Given_the_address_changed__should_not_preserve_the_current_effective_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "100 Main St",
                            EffectiveDate = new DateTime(2018, 1, 1)
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            EffectiveDate = new DateTime(2018, 8, 29)
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.TaxRollOwner.Address.EffectiveDate.ShouldBeEqualTo(new DateTime(2018, 8, 29));
            }
            [Test][Retry(2)]
            public void Given_the_address_changed__should_keep_the_new_return_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "100 Main St",
                            ReturnDate = null
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            ReturnDate = new DateTime(2018, 8, 29)
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeEqualTo(new DateTime(2018, 8, 29));
            }
            [Test][Retry(2)]
            public void Given_the_address_changed__should_set_history_CreateDate_to_the_current_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "100 Main St",
                            ReturnDate = null
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            ReturnDate = new DateTime(2018, 8, 29)
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.History.Count.ShouldBeEqualTo(1);
                propertyAccount.History.Single().CreateDate.ShouldBeEqualTo(_currentDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC());
            }
            [Test][Retry(2)]
            public void Given_the_address_changed__should_set_history_EventDate_to_the_dataload_file_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "100 Main St",
                            ReturnDate = null
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            ReturnDate = new DateTime(2018, 8, 29)
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.History.Count.ShouldBeEqualTo(1);
                propertyAccount.History.Single().EventDate.ShouldBeEqualTo(_dataloadDate);
            }

            [Test][Retry(2)]
            public void Given_the_address_changed__should_set_the_add_date_to_the_dataload_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "100 Main St",
                            ReturnDate = null
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            ReturnDate = new DateTime(2018, 8, 29)
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.TaxRollOwner.Address.AddressAddDate.ShouldBeEqualTo(_dataloadDate);
            }
            [Test][Retry(2)]
            public void Given_the_address_did_not_change_and_the_current_return_date_is_null__should_keep_the_new_return_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            ReturnDate = null
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            ReturnDate = new DateTime(2018, 8, 29)
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeEqualTo(new DateTime(2018, 8, 29));
            }
            [Test][Retry(2)]
            public void Given_the_address_did_not_change_and_the_current_return_date_is_not_null_and_there_are_supporting_history_records__should_keep_the_current_return_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            ReturnDate = new DateTime(2018, 1, 1)
                        }
                    },
                    History = new List<PropertyAccountHistory>
                    {
                        new PropertyAccountHistory
                        {
                            Description = "Mail returned for: foo",
                            OwnerDetails = new Owner
                            {
                                Address = new Address
                                {
                                    Street = "700 jeffrey way"
                                }
                            }
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way"
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeEqualTo(new DateTime(2018, 1, 1));
            }
            [Test][Retry(2)]
            public void Given_the_address_did_not_change__should_preserve_the_current_effective_date()
            {
                var epa = new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            EffectiveDate = new DateTime(2018, 1, 1)
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Address = new Address
                        {
                            Street = "700 Jeffrey Way",
                            EffectiveDate = new DateTime(2018, 8, 29)
                        }
                    }
                };
                FilterDataloadAccounts.PreserveTaxRollOwnerAddress(propertyAccount, epa, epa.GetType() == typeof(EnterprisePropertyAccount), _dataloadDate, _currentDateTime);
                propertyAccount.TaxRollOwner.Address.EffectiveDate.ShouldBeEqualTo(new DateTime(2018, 1, 1));
            }
        }
        [TestFixture]
		public class When_asked_to_CopyFieldsToPreserveFromRavenDb_from_a_OneOffEnterprisePropertyAccount
		{
			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_hold__should_keep_it()
			{
				var epa = new OneOffEnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = "a",
							Date = new DateTime(2018, 8, 21),
							HoldKey = "X"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				hold.Date.ShouldBeEqualTo(propertyAccount.OneOffDataLoad.FileDate);
				hold.AlteringUser.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
			} 
			[Test][Retry(2)]
			public void Given_dataload_account_has_hold_type_that_already_exists_and_altering_user_is_dataload__should_keep_it()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2018, 8, 21),
							HoldKey = "X"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				hold.Date.ShouldBeEqualTo(epa.Holds.First().Date);
				hold.AlteringUser.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_hold_type_that_already_exists_and_altering_user_is_NOT_dataload__should_change_altering_user_to_dataload_but_keep_the_original_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = "laird",
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var epaHoldsHashBefore = epa.HoldsHash;
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2018, 8, 21),
							HoldKey = "X"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				hold.Date.ShouldBeEqualTo(epa.Holds.First().Date);
				hold.AlteringUser.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
				epa.HoldsHash.ShouldBeEqualTo(epaHoldsHashBefore); // don't change the original object
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history__should_keep_it()
			{
				var epa = new OneOffEnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 8, 21),
							User = "a",
							EventDate = new DateTime(2018, 8, 22)
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.First();
				history.EventDate.ShouldBeEqualTo(new DateTime(2018, 8, 22));
				history.User.ShouldBeEqualTo("a");
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history_with_null_User__should_set_it()
			{
				var epa = new OneOffEnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 8, 21),
							EventDate = new DateTime(2018, 8, 22)
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.First();
				history.User.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history_with_null_EventDate__should_set_it()
			{
				var epa = new OneOffEnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 8, 21),
							User = "a",
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.First();
				history.EventDate.ShouldBeEqualTo(propertyAccount.OneOffDataLoad.FileDate);
			}

			[Test][Retry(2)]
			public void Given_existing_account_has_hold_type_that_was_added_by_dataload_but_new_dataload_does_not_have_it__should_remove_the_hold()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>()
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_existing_account_has_hold_type_that_was_added_by_mvba_and_new_dataload_does_not_have_it__should_keep_it()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = "laird",
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>()
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				hold.Date.ShouldBeEqualTo(epa.Holds.First().Date);
				hold.AlteringUser.ShouldBeEqualTo(epa.Holds.First().AlteringUser);
				hold.HoldKey.ShouldBeEqualTo(epa.Holds.First().HoldKey);
			}

			[Test][Retry(2)]
			public void Should_preserve_the_MvbaOwner()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					MvbaOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.MvbaOwner.ShouldBeSameInstanceAs(epa.MvbaOwner);
			}
			
			[Test][Retry(2)]
			public void Given_PropertyAccount_TaxRollOwner_is_different_and_the_Address_is_not_null__should_clear_the_return_date()
			{
				var epa = new OneOffEnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX",
							ReturnDate = new DateTime(2018, 8, 21)
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					OneOffDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					TaxRollOwner = new Owner
					{
						Name = "Mary",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_CopyFieldsToPreserveFromRavenDb_from_an_EnterprisePropertyAccount
		{
			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_hold__should_keep_it()
			{
				var epa = new EnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = "a",
							Date = new DateTime(2018, 8, 21),
							HoldKey = "X"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				// ReSharper disable once PossibleNullReferenceException
				hold.Date.ShouldBeEqualTo(propertyAccount.PrimaryDataLoad.FileDate);
				hold.AlteringUser.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_hold_type_that_already_exists_and_altering_user_is_dataload__should_keep_it()
			{
				var epa = new EnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2018, 8, 21),
							HoldKey = "X"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				hold.Date.ShouldBeEqualTo(epa.Holds.First().Date);
				hold.AlteringUser.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_hold_type_that_already_exists_and_altering_user_is_NOT_dataload__should_change_altering_user_to_dataload_but_keep_the_original_date()
			{
				var epa = new EnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = "laird",
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var epaHoldsHashBefore = epa.HoldsHash;
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2018, 8, 21),
							HoldKey = "X"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				hold.Date.ShouldBeEqualTo(epa.Holds.First().Date);
				hold.AlteringUser.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
				epa.HoldsHash.ShouldBeEqualTo(epaHoldsHashBefore); // don't change the original object
			}
			[Test][Retry(2)]
			public void Given_existing_account_has_hold_type_that_was_added_by_dataload_but_new_dataload_does_not_have_it__should_remove_the_hold()
			{
				var epa = new EnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>()
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_existing_account_has_hold_type_that_was_added_by_mvba_and_new_dataload_does_not_have_it__should_keep_it()
			{
				var epa = new EnterprisePropertyAccount
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = "laird",
							Date = new DateTime(2020, 1, 14),
							HoldKey = "X"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					Holds = new List<PropertyAccountHold>()
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.Holds.ShouldNotBeNull();
				propertyAccount.Holds.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var hold = propertyAccount.Holds.First();
				hold.Date.ShouldBeEqualTo(epa.Holds.First().Date);
				hold.AlteringUser.ShouldBeEqualTo(epa.Holds.First().AlteringUser);
				hold.HoldKey.ShouldBeEqualTo(epa.Holds.First().HoldKey);
			}

			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history_and_existing_account_has_no_history__should_keep_it()
			{
				var epa = new EnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 8, 21),
							User = "a",
							EventDate = new DateTime(2018, 8, 22)
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.First();
				history.EventDate.ShouldBeEqualTo(new DateTime(2018, 8, 22));
				history.User.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history_and_existing_account_most_recent_address_history_is_different__should_keep_it()
			{
				var epa = new EnterprisePropertyAccount
                {
                    History = new List<PropertyAccountHistory>
                    {
                        new PropertyAccountHistory
                        {
                            OwnerDetails = new Owner
                            {
                                Name = "Bob"
                            },
                            TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
                            Description = "Name changed",
                            EventDate = DateTime.Now
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 8, 21),
							User = "a",
							EventDate = new DateTime(2018, 8, 22)
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(2);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.OrderBy(x=>x.EventDate).First();
				history.EventDate.ShouldBeEqualTo(new DateTime(2018, 8, 22));
				history.User.ShouldBeEqualTo("a");
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history_and_existing_account_most_recent_address_history_has_same_owner_hash_and_description__should_NOT_keep_it()
			{
				var epa = new EnterprisePropertyAccount
                {
                    History = new List<PropertyAccountHistory>
                    {
                        new PropertyAccountHistory
                        {
                            OwnerDetails = new Owner
                            {
                                Name = "Bob"
                            },
                            User = "a",
                            TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
                            Description = "Name changed",
                            CreateDate = new DateTime(2018, 8, 21),
                            EventDate = new DateTime(2018, 8, 22),
                        }
                    }
                };
                var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
                    {
                        new PropertyAccountHistory
                        {
                            EventDate = DateTime.Now,
                            CreateDate = DateTime.Now,
                            User = "b",
                            OwnerDetails = new Owner
                            {
                                Name = "Bob"
                            },
                            Description = "Name changed"
                        }
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.OrderBy(x=>x.EventDate).First();
				history.EventDate.ShouldBeEqualTo(new DateTime(2018, 8, 22));
				history.User.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history_with_null_User__should_set_it()
			{
				var epa = new EnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 8, 21),
							EventDate = new DateTime(2018, 8, 22)
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.First();
				history.EventDate.ShouldBeEqualTo(new DateTime(2018, 8, 22));
				history.User.ShouldBeEqualTo(SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName);
			}
			[Test][Retry(2)]
			public void Given_dataload_account_has_a_new_history_with_null_EventDate__should_set_it()
			{
				var epa = new EnterprisePropertyAccount();
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = new DateTime(2018, 8, 21),
							User = "a",
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.History.Count.ShouldBeEqualTo(1);
				// ReSharper disable once AssignNullToNotNullAttribute
				var history = propertyAccount.History.First();
				// ReSharper disable once PossibleNullReferenceException
				history.EventDate.ShouldBeEqualTo(propertyAccount.PrimaryDataLoad.FileDate);
				history.User.ShouldBeEqualTo("a");
			}
			
			[Test][Retry(2)]
			public void Should_preserve_the_MvbaOwner()
			{
				var epa = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    MvbaOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX"
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
                    AccountNumber = "x",
                    PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.MvbaOwner.ShouldBeSameInstanceAs(epa.MvbaOwner);
			}

			[Test][Retry(2)]
			public void Given_PropertyAccount_TaxRollOwner_is_different_and_the_Address_is_not_null__should_clear_the_return_date()
			{
				var epa = new EnterprisePropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX",
							ReturnDate = new DateTime(2018, 8, 21)
						}
					}
				};
				var propertyAccount = new PropertyAccount
				{
					PrimaryDataLoad = new SuitSystem.Core.Common.Messaging.SuitSystem.Messages.DataLoad
					{
						FileDate = new DateTime(2018, 1, 2)
					},
					TaxRollOwner = new Owner
					{
						Name = "Mary",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX"
						}
					}
				};
				FilterDataloadAccounts.CopyFieldsToPreserveFromRavenDb(propertyAccount, epa, !(propertyAccount.PrimaryDataLoad is null));
				propertyAccount.TaxRollOwner.Address.ReturnDate.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_if_an_account_should_be_preserved
		{
            // ReSharper disable once SuggestBaseTypeForParameter
            private static Tuple<bool, string> Check(EnterprisePropertyAccount account, HashSet<string> accountsInBatches=null, HashSet<string> accountsInSuitsOrBankruptcies = null)
			{
				// ReSharper disable once ConditionIsAlwaysTrueOrFalse
				// if (account.AccountNumber is null)
				// {
				// 	account.AccountNumber = "abc123";
				// }

				if (accountsInBatches is null)
				{
					accountsInBatches = new HashSet<string>();
				}
				if (accountsInSuitsOrBankruptcies is null)
				{
					accountsInSuitsOrBankruptcies = new HashSet<string>();
				}
				var result = FilterDataloadAccounts.AccountShouldBePreserved(account, accountsInBatches, accountsInSuitsOrBankruptcies);
				return result;
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_BankruptcyInformationSource_and_null_MvbaBankruptcyCaseNumber_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetBankruptcyCaseNumber(null, InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_BankruptcyInformationSource_and_empty_MvbaBankruptcyCaseNumber_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount
                {
                    AccountNumber = "x"
                };
				account.SetBankruptcyCaseNumber("", InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_SuitInformationSource_and_empty_MvbaSuitCauseNumber_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetSuitCauseNumber("", InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_SuitInformationSource_and_empty_when_trimmed_MvbaSuitCauseNumber_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetSuitCauseNumber("\r\n\t ", InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_non_empty_LegalInfo_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    LegalInfo = new LegalInfo{Acres = 7}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_empty_LegalInfo_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    LegalInfo = new LegalInfo()
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_null_LegalInfo_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    LegalInfo = null
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has__Bankruptcy__history__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Bankruptcy.Description
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has__Comment__history_with_create_date_after_20140101_with_description_containing_legacy_system_marker__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							CreateDate = new DateTime(2014, 1, 1),
							Description = "abc " + "(comment from the legacy system)" + "def"
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has__Comment__history_with_create_date_before_2014__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							CreateDate = new DateTime(2013, 12, 31)
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has__Comment__history_with_create_date_on_or_after_after_20140101_and_null_description__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							CreateDate = new DateTime(2014, 1, 1),
							Description = null
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has__Comment__history_with_create_date_on_or_after_after_20140101_with_description_that_does_not_contain_legacy_system_marker__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							CreateDate = new DateTime(2014, 1, 1),
							Description = "abc " + "def"
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has__Suit__history__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							TypeCode = PropertyAccountHistoryType.Suit.Description
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_BankruptcyInformationSource_and_non_empty_when_trimmed_MvbaBankruptcyCaseNumber__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetBankruptcyCaseNumber("abc", InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_SuitInformationSource_and_non_empty_when_trimmed_MvbaSuitCauseNumber__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetSuitCauseNumber("abc", InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_SuitInformationSource_and_null_MvbaSuitCauseNumber_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetSuitCauseNumber(null, InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_BankruptcyInformationSource_and_empty_when_trimmed_MvbaBankruptcyCaseNumber_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetBankruptcyCaseNumber(" \t\r\n", InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_any_non_Other_holds_that_were_not_created_by_the_dataload_user__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "Bob",
							AlteringUser = "Jones"
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_SuitInformationSource_and_non_null_MvbaJudgmentDate__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetJudgmentDate(new DateTime(2017, 9, 28), InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_no_history_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_uppercase_account_number_is_in_a_suit_or_bankruptcy_tract__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
					AccountNumber = "ABC123",
				};
				var result = Check(account, accountsInSuitsOrBankruptcies: new HashSet<string>{account.AccountNumber.ToUpper()});
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_lowercase_account_number_is_in_a_suit_or_bankruptcy_tract__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
					AccountNumber = "abc123",
				};
				var result = Check(account, accountsInSuitsOrBankruptcies: new HashSet<string>{account.AccountNumber.ToUpper()});
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_no_tax_records_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    TaxRecords = new List<TaxRecord>()
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}


			[Test][Retry(2)]
			public void Given_the_account_has_no_holds_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_MVBA_SuitInformationSource_and_null_MvbaJudgmentDate_and_nothing_else_of_interest__should_NOT_be_preserved()
			{
				var account = new EnterprisePropertyAccount{ AccountNumber = "x"};
				account.SetJudgmentDate(null, InformationSource.MVBA);
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_null_tax_records_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
                {
                    AccountNumber = "x"
					// ReSharper disable once AssignNullToNotNullAttribute
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_only__Worksheet_downloaded__history_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							Description = "Worksheet downloaded"
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_only_non_Other_holds_that_were_created_by_the_dataload_user_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "Bob",
							AlteringUser = SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_has_only_Other_holds_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
                    AccountNumber = "x",
                    Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "Other"
						}
					}
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_account_is_in_any_Batch__should_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L001",
					AccountNumber = "ABC123",
                    EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId("L001", "ABC123")
                };
				var accountsInBatches = new HashSet<string>
				{
					EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(account.JurisdictionKey, account.AccountNumber)
				};
				var result = Check(account, accountsInBatches);
				result.Item1.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_account_is_not_in_any_Batch_and_nothing_else_of_interest__should_not_be_preserved()
			{
				var account = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L001",
					AccountNumber = "ABC123"
				};
				var result = Check(account, new HashSet<string>());
				result.Item1.ShouldBeFalse();
			}
		}

	}
}