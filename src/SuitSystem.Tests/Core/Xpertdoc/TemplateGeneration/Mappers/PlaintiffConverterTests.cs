using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class PlaintiffConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Plaintiff : IntegrationTestBase
		{
			private ConvertToPartyModelForTemplates _converter;
			private Party _party;

			protected override void Before_Each_Test()
			{
				_party = new Party
					{
						Case = new Case(),
						PartyType = SuitCaseEntityType.Plaintiff
					};
				_converter = IoCUtility.GetInstance<ConvertToPartyModelForTemplates>();
			}

			[Test][Retry(2)]
			public void Should_return_a_Plaintiff_with_CollectingFor_populated()
			{
				const string name = "John Smith";
				_party.Name = name;
				var result = _converter.Convert(_party);
				result.CollectingFor.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_a_Plaintiff_with_Name_populated()
			{
				const string name = "John Smith";
				_party.Name = name;
				var result = _converter.Convert(_party);
				result.Name.ShouldBeEqualTo(name);
			}
		}
	}
}