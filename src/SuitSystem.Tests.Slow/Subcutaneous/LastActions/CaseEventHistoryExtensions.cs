using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Slow.Subcutaneous.LastActions
{
    public static class CaseEventHistoryExtensions
    {
        public static void ShouldOnlyContain(this IList<CaseEvent> history, params SuitCaseEventType[] expected)
        {

            var actual = history.Select(x => x.Event).ToList();

            var missing = actual.Where(a => !expected.Contains(a)).ToList();

            if (missing.Count > 0)
            {
                Assert.Fail("History unexpectedly has the following events: " + missing.Select(x => x.ToString()).ToArray().Join(", "));
            }

            missing = expected.Where(e => !actual.Contains(e)).ToList();

            if (missing.Count > 0)
            {
                Assert.Fail("History is missing the following expected events: "+missing.Select(x=>x.ToString()).ToArray().Join(", "));
            }

            // the item types are the same in both but the counts may differ
            var actualUnique = actual.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
            var expectedUnique = expected.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());

            foreach (var k in actualUnique.Keys)
            {
                var actualCount = actualUnique[k];
                var expectedCount = expectedUnique[k];
                actualCount.ShouldBeEqualTo(expectedCount, "History contains " + k + " " + actualCount + " time(s) but should contain it " + expectedCount + " time(s)");
            }
        }

        public static void ShouldOnlyContain(this IList<BankruptcyCaseEvent> history, params BankruptcyCaseEventType[] expected)
        {

            var actual = history.Select(x => x.Event).ToList();

            var missing = actual.Where(a => !expected.Contains(a)).ToList();

            if (missing.Count > 0)
            {
                Assert.Fail("History unexpectedly has the following events: " + missing.Select(x => x.ToString()).ToArray().Join(", "));
            }

            missing = expected.Where(e => !actual.Contains(e)).ToList();

            if (missing.Count > 0)
            {
                Assert.Fail("History is missing the following expected events: "+missing.Select(x=>x.ToString()).ToArray().Join(", "));
            }

            // the item types are the same in both but the counts may differ
            var actualUnique = actual.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
            var expectedUnique = expected.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());

            foreach (var k in actualUnique.Keys)
            {
                var actualCount = actualUnique[k];
                var expectedCount = expectedUnique[k];
                actualCount.ShouldBeEqualTo(expectedCount, "History contains " + k + " " + actualCount + " time(s) but should contain it " + expectedCount + " time(s)");
            }
        }
    }
}
