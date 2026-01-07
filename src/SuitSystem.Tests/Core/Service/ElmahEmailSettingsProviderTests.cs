using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Service;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class ElmahEmailSettingsProviderTests
	{
		[TestFixture]
		public class When_asked_to_convert_Xml_to_Json
		{
			[Test][Retry(2)]
			public void Given_no_Xml_Specials_in_quoted_values__should_parse_the_values()
			{
				var input = @"<errorMail from=""impact@mvbadevops.com"" to=""issues@mvbadevops.com"" subject=""Elmah - Suit System Error: {0}"" async=""false"" useSsl=""true"" smtpPort=""587"" userName=""AKIAWUHAJVPQW2V4G56P"" password=""asdads"" smtpServer=""email-smtp.us-east-1.amazonaws.com"" />";
				var json = ElmahEmailSettingsProvider.ConvertXmlToJson(input);
				var settings = JsonReaderWriter.DeserializeFromJsonString<LoadEmailSettings.EmailSettings>(json);
				settings.from.ShouldBeEqualTo("impact@mvbadevops.com");
				settings.to.ShouldBeEqualTo("issues@mvbadevops.com");
				settings.useSsl.ShouldBeEqualTo(true);
				settings.smtpPort.ShouldBeEqualTo(587);
				settings.userName.ShouldBeEqualTo("AKIAWUHAJVPQW2V4G56P");
				settings.password.ShouldBeEqualTo("asdads");
				settings.smtpServer.ShouldBeEqualTo("email-smtp.us-east-1.amazonaws.com");
			}
			[Test][Retry(2)]
			public void Given_EQUALS_in_quoted_string_values__should_parse_the_values()
			{
				var input = @"<errorMail from=""impact@mvba=devops.com"" to=""issues@mvb=adevops.com"" subject=""Elmah - Suit System Error: {0}"" async=""false"" useSsl=""true"" smtpPort=""587"" userName=""imp=act@mvbalaw.com"" password=""asda=ds"" smtpServer=""email-smtp.us-east-1.amazonaws.com"" />";
				var json = ElmahEmailSettingsProvider.ConvertXmlToJson(input);
				var settings = JsonReaderWriter.DeserializeFromJsonString<LoadEmailSettings.EmailSettings>(json);
				settings.from.ShouldBeEqualTo("impact@mvba=devops.com");
				settings.to.ShouldBeEqualTo("issues@mvb=adevops.com");
				settings.useSsl.ShouldBeEqualTo(true);
				settings.smtpPort.ShouldBeEqualTo(587);
				settings.userName.ShouldBeEqualTo("imp=act@mvbalaw.com");
				settings.password.ShouldBeEqualTo("asda=ds");
				settings.smtpServer.ShouldBeEqualTo("email-smtp.us-east-1.amazonaws.com");
			}
		}
	}
}
