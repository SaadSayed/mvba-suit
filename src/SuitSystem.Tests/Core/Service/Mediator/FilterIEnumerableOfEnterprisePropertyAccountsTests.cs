using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[UsedImplicitly]
	public class FilterIEnumerableOfEnterprisePropertyAccountsTests
	{
		[TestFixture]
		public class When_asked_to_FilterOnCannotOweAnyTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
                    },
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
                    }
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                return accounts;
			}

			[Test][Retry(2)]
			public void Given_2017__should_only_return_accounts_that_do_not_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.CannotOweAnyTaxesBefore = 2017;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCannotOweAnyTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_2");
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.CannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCannotOweAnyTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnMostRecentTaxesMustBeAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
                        TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
                        TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                return accounts;
			}

			[Test][Retry(2)]
			public void Given_2016__should_only_return_accounts_that_do_not_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MostRecentTaxesMustBeAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMostRecentTaxesMustBeAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_2");
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MostRecentTaxesMustBeAfter = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMostRecentTaxesMustBeAfter().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnRealPropertyTypeCannotOweAnyTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                return accounts;
			}

			[Test][Retry(2)]
			public void Given_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RealPropertyTypeCannotOweAnyTaxesBefore = 2017;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRealPropertyTypeCannotOweAnyTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RealPropertyTypeCannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRealPropertyTypeCannotOweAnyTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnRealPropertyTypeMostRecentTaxesMustBeAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                return accounts;
			}

			[Test][Retry(2)]
			public void Given_2016__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRealPropertyTypeMostRecentTaxesMustBeAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRealPropertyTypeMostRecentTaxesMustBeAfter().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnPersonalPropertyTypeCannotOweAnyTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                return accounts;
			}

			[Test][Retry(2)]
			public void Given_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore = 2017;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnPersonalPropertyTypeCannotOweAnyTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnPersonalPropertyTypeCannotOweAnyTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnPersonalPropertyTypeMostRecentTaxesMustBeAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
                        PropertyType = PropertyAccountType.Personal.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2016__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnPersonalPropertyTypeMostRecentTaxesMustBeAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnPersonalPropertyTypeMostRecentTaxesMustBeAfter().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnOilPropertyTypeCannotOweAnyTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
                        PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
                        PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
                        PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OilPropertyTypeCannotOweAnyTaxesBefore = 2017;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOilPropertyTypeCannotOweAnyTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OilPropertyTypeCannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOilPropertyTypeCannotOweAnyTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnOilPropertyTypeMostRecentTaxesMustBeAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						PropertyType = PropertyAccountType.Oil.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2016__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOilPropertyTypeMostRecentTaxesMustBeAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOilPropertyTypeMostRecentTaxesMustBeAfter().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnOtherPropertyTypeCannotOweAnyTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.Other.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						PropertyType = PropertyAccountType.Other.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore = 2017;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOtherPropertyTypeCannotOweAnyTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOtherPropertyTypeCannotOweAnyTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnOtherPropertyTypeMostRecentTaxesMustBeAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.Other.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						PropertyType = PropertyAccountType.Other.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2016__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOtherPropertyTypeMostRecentTaxesMustBeAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOtherPropertyTypeMostRecentTaxesMustBeAfter().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnUnknownPropertyTypeCannotOweAnyTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.Unknown.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						PropertyType = PropertyAccountType.Unknown.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore = 2017;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnUnknownPropertyTypeCannotOweAnyTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnUnknownPropertyTypeCannotOweAnyTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnUnknownPropertyTypeMostRecentTaxesMustBeAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.Unknown.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						PropertyType = PropertyAccountType.Unknown.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2016__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnUnknownPropertyTypeMostRecentTaxesMustBeAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnUnknownPropertyTypeMostRecentTaxesMustBeAfter().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnMobileHomePropertyTypeCannotOweAnyTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.MobileHome.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						PropertyType = PropertyAccountType.MobileHome.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore = 2017;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMobileHomePropertyTypeCannotOweAnyTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMobileHomePropertyTypeCannotOweAnyTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						PropertyType = PropertyAccountType.MobileHome.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						PropertyType = PropertyAccountType.MobileHome.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "3",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "4",
						PropertyType = PropertyAccountType.Real.Key,
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
				return accounts;
			}

			[Test][Retry(2)]
			public void Given_2016__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(3);
				result.All(x=>x.EnterprisePropertyAccountId != "L1_1").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnCannotOweAnyTaxesAfter
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel();
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new List<EnterprisePropertyAccount>
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesAfter_contains_2016__should_only_return_accounts_that_do_not_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.CannotOweAnyTaxesAfter = 2016;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCannotOweAnyTaxesAfter().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_1");
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesAfter_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.CannotOweAnyTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCannotOweAnyTaxesAfter().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnCannotOweIn
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					CannotOweIn = 2016
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				}; 
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));

                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CannotOweIn_contains_2016__should_only_return_accounts_that_do_not_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCannotOweIn().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_2");
			}

			[Test][Retry(2)]
			public void Given_CannotOweIn_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.CannotOweIn = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCannotOweIn().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnCurrentDelinquentTaxes : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					NonDelinquent = Option_IncludeExclude.Exclude,
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "1",
						TaxRecords = new List<TaxRecord>()
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1",
						AccountNumber = "2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{CurrentDueDate = new DateTime(2019, 12, 17), DelinquencyDate = new DateTime(2019, 2, 1)} 
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				SetCurrentDateTime(new DateTime(1980, 1,1));
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts,
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentDelinquentTaxes().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true__should_only_return_accounts_that_are_currently_delinquent()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentDelinquentTaxes().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_2");
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentDelinquentTaxes().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnCurrentDelinquentTaxesBySubjurisdiction : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					NonDelinquent = Option_IncludeExclude.Exclude,
					SelectSubjurisdictions = true,
					SubjurisdictionKeys = new List<string>
					{
						"B"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								SubjurisdictionKey = "B",
								CurrentDueDate = new DateTime(2019, 12, 17), 
								DelinquencyDate = new DateTime(2019, 2, 1)
							} 
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				SetCurrentDateTime(new DateTime(1980, 1,1));
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentDelinquentTaxesBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true_and_SelectSubjurisdictions_is_true__should_only_return_accounts_that_are_currently_delinquent_in_the_selected_subjurisdictions()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentDelinquentTaxesBySubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentDelinquentTaxesBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.SelectSubjurisdictions = false;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentDelinquentTaxesBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnCurrentTotalDue : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					ZeroDueAccounts = Option_IncludeExclude.Exclude,
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						NextTotalDue = 0,
						CurrentTotalDue = 0
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						NextTotalDue = 0,
						CurrentTotalDue = 1
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				
				SetCurrentDateTime(new DateTime(1980, 1,1));

				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentTotalDue().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true__should_only_return_accounts_with_CurrentTotalDue_greater_than_Zero()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentTotalDue().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.ZeroDueAccounts = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentTotalDue().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnCurrentTotalDueBySubjurisdiction : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					ZeroDueAccounts = Option_IncludeExclude.Exclude,
					SelectSubjurisdictions = true,
					SubjurisdictionKeys = new List<string>
					{
						"B"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						NextTotalDue = 0,
						CurrentTotalDue = 0,
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						NextTotalDue = 0,
						CurrentTotalDue = 1,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								CurrentTotalDue = 1, 
								SubjurisdictionKey = "B"
							} 
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				SetCurrentDateTime(new DateTime(1980, 1,1));
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.SelectSubjurisdictions = false;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true_and_SelectSubjurisdictions_is_true__should_only_return_accounts_with_CurrentTotalDue_greater_than_Zero_in_the_selected_subjurisdictions()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentTotalDueBySubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.ZeroDueAccounts = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnCurrentWorkableTotalDue : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude,
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								CurrentTotalDue = 1, 
								CurrentFeeDue = 1, 
								SubjurisdictionKey = "B"
							} 
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentWorkableTotalDue().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				SetCurrentDateTime(new DateTime(1980, 1,1));
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentWorkableTotalDue().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true__should_only_return_accounts_with_CurrentTotalDue_greater_than_Zero()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentWorkableTotalDue().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnCurrentWorkableTotalDueBySubjurisdiction : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude,
					SelectSubjurisdictions = true,
					SubjurisdictionKeys = new List<string>
					{
						"B"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						NextTotalDue = 0,
						CurrentTotalDue = 0
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						NextTotalDue = 0,
						CurrentTotalDue = 1,
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								CurrentTotalDue = 1, 
								CurrentFeeDue = 1, 
								SubjurisdictionKey = "B"
							} 
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true_and_SelectSubjurisdictions_is_true__should_only_return_accounts_with_CurrentTotalDue_greater_than_Zero_in_the_selected_subjurisdictions()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentWorkableTotalDueBySubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentWorkableTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				SetCurrentDateTime(new DateTime(1980, 1,1));
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentWorkableTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.SelectSubjurisdictions = false;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnCurrentWorkableTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnExcludeBankruptcies
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Bankruptcies = Option_IncludeExcludeOnly.Exclude
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var account1 = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L1", AccountNumber="1",
				};
				account1.SetBankruptcyCaseNumber("abc", InformationSource.MVBA);
				var accounts = new []
				{
					account1,
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_Exclude__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeBankruptcies().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_not_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Bankruptcies = Option_IncludeExcludeOnly.Only;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeBankruptcies().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnRequiredHolds
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					RequiredHoldKeys = new List<string>
					{
						"O"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						Holds = new List<PropertyAccountHold>
						{
							new PropertyAccountHold
							{
								HoldKey = "O"
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						Holds = new List<PropertyAccountHold>()
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_RequiredHoldKeys_contains_hold_keys__should_only_return_accounts_that_have_those_holds()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRequiredHolds().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_1");
			}

			[Test][Retry(2)]
			public void Given_RequiredHoldKeys_is_empty__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RequiredHoldKeys = new List<string>();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludedHolds().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_RequiredHoldKeys_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RequiredHoldKeys = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludedHolds().CanExecute(state).ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnExcludedHolds
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					ExcludedHoldKeys = new List<string>
					{
						"O"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						Holds = new List<PropertyAccountHold>
						{
							new PropertyAccountHold
							{
								HoldKey = "O"
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						Holds = new List<PropertyAccountHold>()
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_ExcludedHoldKeys_contains_hold_keys__should_only_return_accounts_that_do_not_have_those_holds()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludedHolds().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_ExcludedHoldKeys_is_empty__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.ExcludedHoldKeys = new List<string>();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludedHolds().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_ExcludedHoldKeys_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.ExcludedHoldKeys = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludedHolds().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnExcludeJudgments
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Judgments = Option_IncludeExcludeOnly.Exclude
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var account1 = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L1", AccountNumber="1",
				};
				account1.SetJudgmentDate(new DateTime(2017, 11, 28), InformationSource.MVBA);
				var accounts = new []
				{
					account1,
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Judgments_is_Exclude__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeJudgments().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_Judgments_is_not_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Judgments = Option_IncludeExcludeOnly.Only;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeJudgments().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnExcludeQuarterPayCurrentYearAccounts : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Exclude
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = IoCUtility.GetInstance<IMediator>().CurrentDate().GetCurrentTaxYear(),
								PaidIndicator = PaidIndicatorType.Quarter.Key
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_Exclude__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeQuarterPayCurrentYearAccounts().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_not_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Only;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeQuarterPayCurrentYearAccounts().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnExcludeReturns
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Returns = Option_IncludeExcludeOnly.Exclude
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						TaxRollOwner = new Owner{Address = new Address{ReturnDate =new DateTime(2017, 11, 28) }}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Returns_is_Exclude__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeReturns().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_Returns_is_not_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Returns = Option_IncludeExcludeOnly.Only;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeReturns().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnExcludeSuits
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Suits = Option_IncludeExcludeOnly.Exclude
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var account1 = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L1", AccountNumber="1",
				};
				account1.SetSuitCauseNumber("abc", InformationSource.MVBA);
				var accounts = new []
				{
					account1,
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Suits_is_Exclude__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeSuits().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_Suits_is_not_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Suits = Option_IncludeExcludeOnly.Only;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeSuits().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnMustOweIn
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweIn = 2017
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2016}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_MustOweIn_contains_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMustOweIn().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_MustOweIn_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MustOweIn = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMustOweIn().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnMustOweTaxesBefore
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					MustOweTaxesBefore = 2017
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						TaxRecords = new List<TaxRecord>{new TaxRecord{TaxYear = 2017}}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{TaxYear = 2016},
							new TaxRecord{TaxYear = 2017}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_contains_2017__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMustOweTaxesBefore().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.MustOweTaxesBefore = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnMustOweTaxesBefore().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnNextDelinquentTaxes : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					NonDelinquent = Option_IncludeExclude.Exclude,
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								NextDueDate = new DateTime(2019, 12, 17),
								DelinquencyDate = new DateTime(2019, 2, 1)
							}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_true__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var currentDate = DateTime.Now;
				SetCurrentDateTime(currentDate);
				queryModel.CurrentDate = currentDate;
				queryModel.TaxCalculationMonth = currentDate.Month;
				queryModel.TaxCalculationYear = currentDate.Year;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextDelinquentTaxes().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_false__should_only_return_accounts_that_will_be_delinquent_next_month()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextDelinquentTaxes().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextDelinquentTaxes().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnNextDelinquentTaxesBySubjurisdiction : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					NonDelinquent = Option_IncludeExclude.Exclude,
					SelectSubjurisdictions = true,
					SubjurisdictionKeys = new List<string>
					{
						"B"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								CurrentDueDate = new DateTime(2019, 12, 17),
								NextDueDate = new DateTime(2019, 12, 17),
								DelinquencyDate = new DateTime(2019, 2, 1),
								SubjurisdictionKey = "B"
							}
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_true__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var currentDate = DateTime.Now;
				SetCurrentDateTime(currentDate);
				queryModel.CurrentDate = currentDate;
				queryModel.TaxCalculationMonth = currentDate.Month;
				queryModel.TaxCalculationYear = currentDate.Year;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextDelinquentTaxesBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true_and_SelectSubjurisdictions_is_true__should_only_return_accounts_that_are_currently_delinquent_in_the_selected_subjurisdictions()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextDelinquentTaxesBySubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextDelinquentTaxesBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.SelectSubjurisdictions = false;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextDelinquentTaxesBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnNextTotalDue : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					ZeroDueAccounts = Option_IncludeExclude.Exclude,
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						CurrentTotalDue = 0,
						NextTotalDue = 0
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						CurrentTotalDue = 0,
						NextTotalDue = 1
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_true__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var currentDate = DateTime.Now;
				SetCurrentDateTime(currentDate);
				queryModel.CurrentDate = currentDate;
				queryModel.TaxCalculationMonth = currentDate.Month;
				queryModel.TaxCalculationYear = currentDate.Year;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextTotalDue().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_false__should_only_return_accounts_with_NextTotalDue_greater_than_Zero()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextTotalDue().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.ZeroDueAccounts = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextTotalDue().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnNextTotalDueBySubjurisdiction : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					ZeroDueAccounts = Option_IncludeExclude.Exclude,
					SelectSubjurisdictions = true,
					SubjurisdictionKeys = new List<string>
					{
						"B"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						NextTotalDue = 0,
						CurrentTotalDue = 0,
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								NextTotalDue = 1,
								SubjurisdictionKey = "B"
							}
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_true__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var currentDate = DateTime.Now;
				SetCurrentDateTime(currentDate);
				queryModel.CurrentDate = currentDate;
				queryModel.TaxCalculationMonth = currentDate.Month;
				queryModel.TaxCalculationYear = currentDate.Year;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.SelectSubjurisdictions = false;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true_and_SelectSubjurisdictions_is_true__should_only_return_accounts_with_CurrentTotalDue_greater_than_Zero_in_the_selected_subjurisdictions()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextTotalDueBySubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.ZeroDueAccounts = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnNextWorkableTotalDue : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude,
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								NextTotalDue = 1,
								NextFeeDue = 1
							}
						},
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_false__should_only_return_accounts_with_NextTotalDue_greater_than_Zero()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextWorkableTotalDue().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextWorkableTotalDue().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_true__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var currentDate = DateTime.Now;
				SetCurrentDateTime(currentDate);
				queryModel.CurrentDate = currentDate;
				queryModel.TaxCalculationMonth = currentDate.Month;
				queryModel.TaxCalculationYear = currentDate.Year;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextWorkableTotalDue().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnNextWorkableTotalDueBySubjurisdiction : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude,
					SelectSubjurisdictions = true,
					SubjurisdictionKeys = new List<string>
					{
						"B"
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{NextFeeDue = 1, SubjurisdictionKey = "B"}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_contains_Exclude_and_CalculateTaxesForCurrentMonth_is_true_and_SelectSubjurisdictions_is_true__should_only_return_accounts_with_CurrentTotalDue_greater_than_Zero_in_the_selected_subjurisdictions()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextWorkableTotalDueBySubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_does_not_contain_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextWorkableTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_CalculateTaxesForCurrentMonth_is_true__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var currentDate = DateTime.Now;
				SetCurrentDateTime(currentDate);
				queryModel.CurrentDate = currentDate;
				queryModel.TaxCalculationMonth = currentDate.Month;
				queryModel.TaxCalculationYear = currentDate.Year;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextWorkableTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.SelectSubjurisdictions = false;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnNextWorkableTotalDueBySubjurisdiction().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnOnlyBankruptcies
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Bankruptcies = Option_IncludeExcludeOnly.Only
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var account2 = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L2", AccountNumber="2",
				};
				account2.SetBankruptcyCaseNumber("abc", InformationSource.MVBA);
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					account2
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_not_Only__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Bankruptcies = Option_IncludeExcludeOnly.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyBankruptcies().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_Only__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyBankruptcies().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnOnlyJudgments
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Judgments = Option_IncludeExcludeOnly.Only
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var account2 = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L2", AccountNumber="2",
				};
				account2.SetJudgmentDate(new DateTime(2017, 11, 28), InformationSource.TaxOffice);
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					account2
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Judgments_is_not_Only__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Judgments = Option_IncludeExcludeOnly.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyJudgments().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_Judgments_is_Only__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyJudgments().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnOnlyQuarterPayCurrentYearAccounts : IntegrationTestBase
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Only
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord
							{
								TaxYear = IoCUtility.GetInstance<IMediator>().CurrentDate().GetCurrentTaxYear(),
								PaidIndicator = PaidIndicatorType.Quarter.Key
							}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_not_Only__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyQuarterPayCurrentYearAccounts().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_Only__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyQuarterPayCurrentYearAccounts().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnOnlyReturns
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Returns = Option_IncludeExcludeOnly.Only
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						MvbaOwner = new Owner{Address = new Address{ReturnDate = new DateTime(2017, 11, 28)}}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Returns_is_not_Only__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Returns = Option_IncludeExcludeOnly.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyReturns().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_Returns_is_Only__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlyReturns().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnOnlySuits
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					Suits = Option_IncludeExcludeOnly.Only
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var account2 = new EnterprisePropertyAccount
				{
					JurisdictionKey = "L2", AccountNumber="2",
				};
				account2.SetSuitCauseNumber("abc", InformationSource.MVBA);
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
					},
					account2
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_Suits_is_not_Only__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.Suits = Option_IncludeExcludeOnly.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlySuits().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_Suits_is_Only__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnOnlySuits().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnSelectedHold
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					FilterByHold = "Bob"
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						Holds = new List<PropertyAccountHold>
						{
							new PropertyAccountHold
							{
								HoldKey = "John"
							}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						Holds = new List<PropertyAccountHold>
						{
							new PropertyAccountHold
							{
								HoldKey = "John"
							},
							new PropertyAccountHold
							{
								HoldKey = "Bob"
							}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_FilterByHold_contains_Bob__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedHold().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_FilterByHold_is_empty__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.FilterByHold = "";
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedHold().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_FilterByHold_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.FilterByHold = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedHold().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnSelectedPropertyType
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					FilterByPropertyType = PropertyAccountType.Oil.Description
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						PropertyType = PropertyAccountType.Personal.Description
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						PropertyType = PropertyAccountType.Oil.Description
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_FilterByPropertyType_contains_Oil__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedPropertyType().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_FilterByPropertyType_is_empty__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.FilterByPropertyType = "";
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedPropertyType().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_FilterByPropertyType_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.FilterByPropertyType = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedPropertyType().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnSelectedPropertyTypes
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					FilterByPropertyType = null,
					PropertyTypes = new List<string>
					{
						PropertyAccountType.MobileHome.Key
					}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						PropertyType = PropertyAccountType.Real.Key
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						PropertyType = PropertyAccountType.MobileHome.Key
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_FilterByPropertyType_is_not_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.FilterByPropertyType = PropertyAccountType.Oil.Key;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedPropertyTypes().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_PropertyTypes_contains_a_property_type_and_FilterByPropertyType_is_null__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedPropertyTypes().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_PropertyTypes_contains_all_property_types__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedPropertyTypes().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_PropertyTypes_is_empty__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.PropertyTypes = new List<string>();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedPropertyTypes().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnSelectedSubjurisdiction
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					FilterBySubjurisdictionKey = "002"
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "001"}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "001"},
							new TaxRecord{SubjurisdictionKey = "002"}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_FilterBySubjurisdictionKey_contains_002__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_FilterBySubjurisdictionKey_is_empty__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.FilterBySubjurisdictionKey = "";
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_FilterBySubjurisdictionKey_is_null__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.FilterBySubjurisdictionKey = null;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdiction().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnSelectedSubjurisdictions
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					SelectSubjurisdictions = true,
					SubjurisdictionKeys = new List<string>
					{
						"002"
					},
					AccountsWithNoAttorneyFees = Option_IncludeExclude.Include,
					ZeroDueAccounts = Option_IncludeExclude.Include,
					NonDelinquent = Option_IncludeExclude.Include
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "001"}
						}
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "001"},
							new TaxRecord{SubjurisdictionKey = "002"}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_is_not_Include__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdictions().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NonDelinquentAccounts_is_not_Include__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.NonDelinquent = Option_IncludeExclude.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdictions().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.SelectSubjurisdictions = false;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdictions().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SubjurisdictionKeys_contains_002__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdictions().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_is_not_Include__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.ZeroDueAccounts = Option_IncludeExclude.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnSelectedSubjurisdictions().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnValidNames
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					InvalidNames = Option_IncludeExclude.Exclude
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						MvbaOwner = new Owner()
					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L2", AccountNumber="2",
						MvbaOwner = new Owner
						{
							Name = "Bob",
							Address = new Address
							{
								Street = "700 Jeffrey Way",
								City = "Round Rock",
								State = "Texas"
							}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_InvalidNames_is_Exclude__should_only_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnValidNames().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L2_2");
			}

			[Test][Retry(2)]
			public void Given_InvalidNames_is_not_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.InvalidNames = Option_IncludeExclude.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnValidNames().CanExecute(state).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_FilterOnRequireDelinquentTaxesInAtLeastOneSelectedSubjurisdiction
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					RequireExcludeAccountsWithSelectedSubjurisdictions = Option_IncludeExcludeOnly.Only,
					RequireExcludeAccountsSubjurisdictionKeys = new List<string>{"000"}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						MvbaOwner = new Owner(),
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "001"},
							new TaxRecord{SubjurisdictionKey = "002"}
						}

					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="2",
						MvbaOwner = new Owner(),
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "000"},
							new TaxRecord{SubjurisdictionKey = "003"}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_RequireExcludeAccountsWithSelectedSubjurisdictions_is_Include__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RequireExcludeAccountsWithSelectedSubjurisdictions = Option_IncludeExcludeOnly.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRequireDelinquentTaxesInAtLeastOneSelectedSubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_RequireExcludeAccountsWithSelectedSubjurisdictions_is_Exclude__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RequireExcludeAccountsWithSelectedSubjurisdictions = Option_IncludeExcludeOnly.Exclude;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRequireDelinquentTaxesInAtLeastOneSelectedSubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_RequireExcludeAccountsWithSelectedSubjurisdictions_is_Only__should_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRequireDelinquentTaxesInAtLeastOneSelectedSubjurisdiction().CanExecute(state).ShouldBeTrue();
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnRequireDelinquentTaxesInAtLeastOneSelectedSubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_2");
			}
		}
		[TestFixture]
		public class When_asked_to_FilterOnExcludeAccountsWithDelinquentTaxesInAnySelectedSubjurisdiction
		{
			private static SubstantialListQueryModel CreateMatchingQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					RequireExcludeAccountsWithSelectedSubjurisdictions = Option_IncludeExcludeOnly.Exclude,
					RequireExcludeAccountsSubjurisdictionKeys = new List<string>{"002"}
				};
				return queryModel;
			}

			private static IEnumerable<EnterprisePropertyAccount> CreatePropertyAccounts()
			{
				var accounts = new []
				{
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="1",
						MvbaOwner = new Owner(),
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "001"},
							new TaxRecord{SubjurisdictionKey = "002"}
						}

					},
					new EnterprisePropertyAccount
					{
						JurisdictionKey = "L1", AccountNumber="2",
						MvbaOwner = new Owner(),
						TaxRecords = new List<TaxRecord>
						{
							new TaxRecord{SubjurisdictionKey = "000"},
							new TaxRecord{SubjurisdictionKey = "003"}
						}
					}
				};
                accounts.ForEach(x => x.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(x.JurisdictionKey, x.AccountNumber));
                return accounts;
			}

			[Test][Retry(2)]
			public void Given_RequireExcludeAccountsWithSelectedSubjurisdictions_is_Include__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RequireExcludeAccountsWithSelectedSubjurisdictions = Option_IncludeExcludeOnly.Include;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeAccountsWithDelinquentTaxesInAnySelectedSubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_RequireExcludeAccountsWithSelectedSubjurisdictions_is_Only__CanExecute_should_return_false()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				queryModel.RequireExcludeAccountsWithSelectedSubjurisdictions = Option_IncludeExcludeOnly.Only;
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeAccountsWithDelinquentTaxesInAnySelectedSubjurisdiction().CanExecute(state).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_RequireExcludeAccountsWithSelectedSubjurisdictions_is_Exclude__should_return_accounts_that_match()
			{
				var accounts = CreatePropertyAccounts();
				var queryModel = CreateMatchingQueryModel();
				var state = new EnterprisePropertyAccountsFilterState
				{
					QueryModel = queryModel,
					EnterprisePropertyAccounts = accounts
				};
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeAccountsWithDelinquentTaxesInAnySelectedSubjurisdiction().CanExecute(state).ShouldBeTrue();
				FilterIEnumerableOfEnterprisePropertyAccounts.FilterOnExcludeAccountsWithDelinquentTaxesInAnySelectedSubjurisdiction().Execute(state);
				var result = state.EnterprisePropertyAccounts.ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().EnterprisePropertyAccountId.ShouldBeEqualTo("L1_2");
			}
		}
	}
}