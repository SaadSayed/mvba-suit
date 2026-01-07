using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service.ParseSearchTermsTests
{
    [TestFixture]
    public class When_asked_to_ParseSearchTerms : IntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given__2_b__should_retain_both()
        {
            const string input = "2 b";
            var result = IoCUtility.GetInstance<IMediator>().Send(new ParseSearchTerms.Request(input)).Result;
            result.Count.ShouldBeEqualTo(1);
            var strings = result.First();
            strings.Length.ShouldBeEqualTo(2);
            strings[0].ShouldBeEqualTo("2");
            strings[1].ShouldBeEqualTo("b");
        }
    }
}