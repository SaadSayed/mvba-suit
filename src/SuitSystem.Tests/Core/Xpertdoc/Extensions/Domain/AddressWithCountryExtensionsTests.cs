using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Tests.Core.Xpertdoc.Extensions.Domain
{
    [UsedImplicitly]
    public class AddressWithCountryExtensionsTests
    {
        public class When_asked_to_FormatUsingCommaSeparator
        {
            [Test][Retry(2)]
            public void Given_default_object__should_return_empty_string()
            {
                var input = new AddressWithCountry();
                var result = input.FormatUsingCommaSeparator();
                result.ShouldBeEqualTo("");
            }
        }
    }
}