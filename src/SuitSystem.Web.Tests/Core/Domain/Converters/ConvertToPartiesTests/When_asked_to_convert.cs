using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Domain.Converters.ConvertToPartiesTests
{
    [TestFixture]
    public class When_asked_to_convert : SubcutaneousIntegrationTestBase
    {
        private List<Party> _result;
        private List<Tract> _source;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _source = new List<Tract>();
        }

        [Test][Retry(2)]
        public void Given_Tracts_that_have_TaxRecords_for_Subjurisdictions_that_can_be_Plaintiffs()
        {
            Test.Verify(
                with_Tracts_that_have_TaxRecords,
                with_Subjurisdictions_that_can_be_Plaintiffs,
                with_at_least_one_Jurisdiction_used_on_two_different_Subjurisdictions,
                with_at_least_one_Subjurisdiction_used_on_two_different_tax_records,
                when_convert_is_called,
                should_get_one_party_for_each_unique_Subjurisdiction);
        }

        [Test][Retry(2)]
        public void Given_Tracts_that_have_TaxRecords_for_Subjurisdictions_that_cannot_be_Plaintiffs()
        {
            Test.Verify(
                with_Tracts_that_have_TaxRecords,
                with_Subjurisdictions_that_cannot_be_Plaintiffs,
                with_at_least_one_Jurisdiction_used_on_two_different_Subjurisdictions,
                with_at_least_one_Subjurisdiction_used_on_two_different_tax_records,
                when_convert_is_called,
                should_get_one_party_for_each_unique_Jurisdiction);
        }

        private static Tract GetTract()
        {
            var tract = NewTestObject.Tract();
            var tractPropertyAccount = NewTestObject.TractPropertyAccount();
            tractPropertyAccount.TractTaxRecords.Add(NewTestObject.TractTaxRecord());
            tract.TractPropertyAccounts.Add(tractPropertyAccount);
            return tract;
        }

        private void SetSubjurisdictionsCanBePlaintiffsFlag(bool value)
        {
            _source
                .SelectMany(x => x.TractPropertyAccounts)
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.Subjurisdiction)
                .ForEach(x =>
                {
                    x.Jurisdiction = new Jurisdiction
                    {
                        JurisdictionCode = Guid.NewGuid().ToString(),
                        SubjurisdictionsArePlaintiffs = value
                    };
                });
        }

        private void should_get_one_party_for_each_unique_Jurisdiction()
        {
            var distinctJurisdictions = _source
                .SelectMany(x => x.TractPropertyAccounts)
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.Subjurisdiction)
                .Select(x => x.Jurisdiction.PlaintiffLongName)
                .Distinct();
            _result.Count.ShouldBeEqualTo(distinctJurisdictions.Count());
        }

        private void should_get_one_party_for_each_unique_Subjurisdiction()
        {
            var distinctSubjurisdictions = _source
                .SelectMany(x => x.TractPropertyAccounts)
                .SelectMany(x => x.TractTaxRecords)
                .GroupBy(x => x.Subjurisdiction.Jurisdiction.Id + "|" + x.Subjurisdiction.SuitName)
                .Select(x => x.First())
                .Distinct();
            _result.Count.ShouldBeEqualTo(distinctSubjurisdictions.Count());
        }

        private void when_convert_is_called()
        {
            _result = ConvertToPartiesAction.Convert(_source).ToList();
        }

        private void with_Subjurisdictions_that_can_be_Plaintiffs()
        {
            SetSubjurisdictionsCanBePlaintiffsFlag(true);
        }

        private void with_Subjurisdictions_that_cannot_be_Plaintiffs()
        {
            SetSubjurisdictionsCanBePlaintiffsFlag(false);
        }

        private void with_Tracts_that_have_TaxRecords()
        {
            _source.Add(GetTract());
            _source.Add(GetTract());
            _source.Add(GetTract());
        }

        private void with_at_least_one_Jurisdiction_used_on_two_different_Subjurisdictions()
        {
            var firstTract = _source.First();
            var middleTract = _source.First(x => GetSubjurisdiction(x) != GetSubjurisdiction(firstTract));
            var lastTract = _source.First(x => GetSubjurisdiction(x) != GetSubjurisdiction(firstTract) &&
                                               GetSubjurisdiction(x) != GetSubjurisdiction(middleTract));

            // make sure there is a duplicate subjurisdiction
            var duplicateJurisdiction = GetSubjurisdiction(firstTract).Jurisdiction;
            lastTract
                .TractPropertyAccounts
                .First()
                .TractTaxRecords
                .First()
                .Subjurisdiction.Jurisdiction = duplicateJurisdiction;
            return;

            Subjurisdiction GetSubjurisdiction(Tract x) => x.TractPropertyAccounts.First()
                .TractTaxRecords.First()
                .Subjurisdiction;
        }

        private void with_at_least_one_Subjurisdiction_used_on_two_different_tax_records()
        {
            var firstTract = _source.First();
            var middleTract = _source.First(x => x != firstTract);
            var lastTract = _source.First(x => x != firstTract && x != middleTract);

            // make sure there is a duplicate subjurisdiction
            var duplicateSubjurisdiction = firstTract
                .TractPropertyAccounts
                .First()
                .TractTaxRecords
                .First()
                .Subjurisdiction;
            lastTract
                .TractPropertyAccounts
                .First()
                .TractTaxRecords
                .First()
                .Subjurisdiction = duplicateSubjurisdiction;
        }
    }
}