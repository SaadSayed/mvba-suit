using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.AttorneyLookupControllerTests
{
    [TestFixture]
    public class When_asked_to_SearchAnswerAndPartyAttorneys : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var repositoryFake = (RepositoryFake)RepositoryShim.GetRepository();
            repositoryFake.DeleteAll(repositoryFake.GetAll<Answer>());
            repositoryFake.DeleteAll(repositoryFake.GetAll<Party>());
        }

        [Test][Retry(2)]
        public void Given_bar_number_search_and_there_are_no_cases__should_return_an_empty_result()
        {
            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchBarNumber = GetRandomBarNumber()
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        private static string GetRandomBarNumber()
        {
            // SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorney.Common.GetRandomBarNumber()
            return new Random().Next(10000000, 99999999).ToString();
        }

        [Test][Retry(2)]
        public void Given_bar_number_search_and_no_answer_attorneys_have_a_bar_number__should_return_an_empty_result()
        {
            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    Name = "Bob"
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchBarNumber = GetRandomBarNumber()
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_bar_number_search_and_an_answer_attorney_has_the_bar_number__should_return_the_attorney()
        {
            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    Name = "Bob",
                    BarNumber = GetRandomBarNumber()
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchBarNumber = answer.Attorney.BarNumber
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_bar_number_search_and_no_party_attorneys_have_the_bar_number__should_return_an_empty_result()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = "Bob"
                }
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchBarNumber = GetRandomBarNumber()
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_bar_number_search_and_a_party_attorney_has_the_bar_number__should_return_the_attorney()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = "Bob",
                    BarNumber = GetRandomBarNumber()
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchBarNumber = party.ExternalAttorney.BarNumber
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_there_are_no_cases__should_return_an_empty_result()
        {
            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = Common.GetRandomName()
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_no_answer_attorneys_have_a_name_should_return_an_empty_result()
        {
            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    BarNumber = GetRandomBarNumber()
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = Common.GetRandomName()
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_an_answer_attorney_has_the_name_and_a_valid_bar_number__should_return_the_attorney()
        {
            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = GetRandomBarNumber()
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = answer.Attorney.Name
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_an_answer_attorney_has_the_name_but_no_bar_number__should_return_an_empty_result()
        {
            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = null
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = answer.Attorney.Name
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_an_answer_attorney_has_the_name_but_an_invalid_bar_number__should_return_an_empty_result()
        {
            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = GetRandomBarNumber() + "1"
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = answer.Attorney.Name
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_no_party_attorneys_have_the_name__should_return_an_empty_result()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName()
                }
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = Common.GetRandomName()
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_a_party_attorney_has_the_name_and_a_valid_bar_number__should_return_the_attorney()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = GetRandomBarNumber()
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = party.ExternalAttorney.Name
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_a_party_attorney_has_the_name_but_no_bar_number__should_return_an_empty_result()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = null
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = party.ExternalAttorney.Name
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_name_search_and_a_party_attorney_has_the_name_but_and_invalid_bar_number__should_return_an_empty_result()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = GetRandomBarNumber() + "1"
                },
                Case = new Case()
            };

            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = party.ExternalAttorney.Name
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_name_and_bar_number_search_and_a_party_attorney_has_the_name_and_the_bar_number_AND_an_answer_attorney_has_the_bar_number_but_a_different_name__should_return_the_party_attorney()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = GetRandomBarNumber()
                },
                Case = new Case()
            };
            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = party.ExternalAttorney.BarNumber
                },
                Case = new Case()
            };
            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = party.ExternalAttorney.Name,
                SearchBarNumber = party.ExternalAttorney.BarNumber
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(1);
            result.Items[0].Name.ShouldBeEqualTo(party.ExternalAttorney.Name);
            result.Items[0].BarNumber.ShouldBeEqualTo(party.ExternalAttorney.BarNumber);
        }

        [Test][Retry(2)]
        public void Given_name_and_bar_number_search_and_a_party_attorney_has_the_name_and_the_bar_number_AND_an_answer_attorney_has_the_bar_number_and_name__should_return_one_copy_of_the_attorney()
        {
            var party = new Party
            {
                ExternalAttorney = new NonMvbaAttorney
                {
                    Name = Common.GetRandomName(),
                    BarNumber = GetRandomBarNumber()
                },
                Case = new Case()
            };
            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(party);

            var answer = new Answer
            {
                Attorney = new NonMvbaAttorney
                {
                    Name = party.ExternalAttorney.Name,
                    BarNumber = party.ExternalAttorney.BarNumber
                },
                Case = new Case()
            };
            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(answer);

            var request = new FindSuitAttorneysByNameAndBarNumberAngular.Request
            {
                SearchName = party.ExternalAttorney.Name,
                SearchBarNumber = party.ExternalAttorney.BarNumber
            };
            var result = SubcutaneousAttorneyLookupControllerWrapper.SearchAnswerAndPartyAttorneys(request);
            result.Items.Count.ShouldBeEqualTo(1);
            result.Items[0].Name.ShouldBeEqualTo(party.ExternalAttorney.Name);
            result.Items[0].BarNumber.ShouldBeEqualTo(party.ExternalAttorney.BarNumber);
        }
    }
}