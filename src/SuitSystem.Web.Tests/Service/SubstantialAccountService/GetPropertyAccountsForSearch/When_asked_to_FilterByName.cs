using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.SubstantialAccountService.GetPropertyAccountsForSearch
{
    [TestFixture]
    public class When_asked_to_FilterByName : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_2_accounts_and_one_has_all_wanted_words_in_the_owner_name__should_only_return_the_one_that_matches()
        {
            var inputs = new List<EnterprisePropertyAccount>
            {
                new EnterprisePropertyAccount
                {
                    MvbaOwner = new Owner
                    {
                        Name = "Bob Alex Jones"
                    }
                },
                new EnterprisePropertyAccount
                {
                    MvbaOwner = new Owner
                    {
                        Name = "Mary Ann Jones"
                    }
                }
            };
            var queryModel = new SubstantialListQueryModel
            {
                SearchName = "Bob Jones"
            };
            var result = SuitSystem.Core.Web.Actions.Account.Mediator.GetPropertyAccountsForSearchAngular.FilterByName(inputs, queryModel).ToList();
            result.Count.ShouldBeEqualTo(1);
            result.Single().CurrentOwner.Name.ShouldBeEqualTo(inputs.First().CurrentOwner.Name);
        }

        [Test][Retry(2)]
        public void Given_2_accounts_and_one_has_all_wanted_words_in_the_owner_address_care_of__should_only_return_the_one_that_matches()
        {
            var inputs = new List<EnterprisePropertyAccount>
            {
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Mary Ann Jones"
                    }
                },
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Robert Johnson",
                        Address = new Address
                        {
                            CareOf = "Bob Alex Jones"
                        }
                    }
                }
            };
            var queryModel = new SubstantialListQueryModel
            {
                SearchName = "Bob Jones"
            };
            var result = SuitSystem.Core.Web.Actions.Account.Mediator.GetPropertyAccountsForSearchAngular.FilterByName(inputs, queryModel).ToList();
            result.Count.ShouldBeEqualTo(1);
            result.Single().CurrentOwner.Name.ShouldBeEqualTo(inputs.Last().CurrentOwner.Name);
        }

        [Test][Retry(2)]
        public void Given_2_accounts_and_one_has_all_wanted_words_in_owner_name_or_owner_address_care_of_but_not_all_are_in_only_the_name_or_address__should_not_return_any_matches()
        {
            var inputs = new List<EnterprisePropertyAccount>
            {
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Mary Ann Jones"
                    }
                },
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Robert Johnson",
                        Address = new Address
                        {
                            CareOf = "Bob Alex Jones"
                        }
                    }
                }
            };
            var queryModel = new SubstantialListQueryModel
            {
                SearchName = "Bob Johnson"
            };
            var result = SuitSystem.Core.Web.Actions.Account.Mediator.GetPropertyAccountsForSearchAngular.FilterByName(inputs, queryModel).ToList();
            result.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_2_accounts_and_one_has_all_wanted_words_and_all_SearchName_words_are_single_character__should_return_the_match()
        {
            var inputs = new List<EnterprisePropertyAccount>
            {
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "2 B BUILDERS LLC"
                    }
                },
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Robert Johnson",
                        Address = new Address
                        {
                            CareOf = "Bob Alex Jones"
                        }
                    }
                }
            };
            var queryModel = new SubstantialListQueryModel
            {
                SearchName = "2 b"
            };
            var result = SuitSystem.Core.Web.Actions.Account.Mediator.GetPropertyAccountsForSearchAngular.FilterByName(inputs, queryModel).ToList();
            result.Count.ShouldBeEqualTo(1);
            result.Single().CurrentOwner.Name.ShouldBeEqualTo(inputs.First().CurrentOwner.Name);
        }

        [Test][Retry(2)]
        public void Given_2_accounts_and_one_has_all_wanted_words_and_some_SearchName_words_are_single_character__should_return_the_match()
        {
            var inputs = new List<EnterprisePropertyAccount>
            {
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "2 B BUILDERS LLC"
                    }
                },
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Robert LLC",
                        Address = new Address
                        {
                            CareOf = "Bob Alex Jones"
                        }
                    }
                }
            };
            var queryModel = new SubstantialListQueryModel
            {
                SearchName = "2 llc"
            };
            var result = SuitSystem.Core.Web.Actions.Account.Mediator.GetPropertyAccountsForSearchAngular.FilterByName(inputs, queryModel).ToList();
            result.Count.ShouldBeEqualTo(1);
            result.Single().CurrentOwner.Name.ShouldBeEqualTo(inputs.First().CurrentOwner.Name);
        }

        [Test][Retry(2)]
        public void Given_multiple_search_terms_and_one_search_term_has_a_DASH_and_one_of_multiple_accounts_has_all_wanted_words_INCLUDING_the_DASH__should_return_the_match()
        {
            var inputs = new List<EnterprisePropertyAccount>
            {
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "2-B BUILDERS LLC"
                    }
                },
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Robert LLC",
                        Address = new Address
                        {
                            CareOf = "Bob Alex Jones"
                        }
                    }
                }
            };
            var queryModel = new SubstantialListQueryModel
            {
                SearchName = "2-b llc"
            };
            var result = SuitSystem.Core.Web.Actions.Account.Mediator.GetPropertyAccountsForSearchAngular.FilterByName(inputs, queryModel).ToList();
            result.Count.ShouldBeEqualTo(1);
            result.Single().CurrentOwner.Name.ShouldBeEqualTo(inputs.First().CurrentOwner.Name);
        }

        [Test][Retry(2)]
        public void Given_multiple_search_terms_and_one_search_term_has_a_DASH_and_one_of_multiple_accounts_has_all_wanted_words_EXCLUDING_the_DASH__should_return_the_match()
        {
            var inputs = new List<EnterprisePropertyAccount>
            {
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "2B BUILDERS LLC"
                    }
                },
                new EnterprisePropertyAccount
                {
                    TaxRollOwner = new Owner
                    {
                        Name = "Robert LLC",
                        Address = new Address
                        {
                            CareOf = "Bob Alex Jones"
                        }
                    }
                }
            };
            var queryModel = new SubstantialListQueryModel
            {
                SearchName = "2-b llc"
            };
            var result = SuitSystem.Core.Web.Actions.Account.Mediator.GetPropertyAccountsForSearchAngular.FilterByName(inputs, queryModel).ToList();
            result.Count.ShouldBeEqualTo(1);
            result.Single().CurrentOwner.Name.ShouldBeEqualTo(inputs.First().CurrentOwner.Name);
        }
    }
}