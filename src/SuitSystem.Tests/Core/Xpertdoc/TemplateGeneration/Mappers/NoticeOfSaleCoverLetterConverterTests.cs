using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class NoticeOfSaleCoverLetterDefendantConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_Tract_with_1_inactive_property_account_and_1_active_property_account__should_use_the_info_of_the_Active_property_account()
			{
				var converter = IoCUtility.GetInstance<ConvertToDefendantModelForNoticeOfSaleCoverLetter>();
				var @case = new Case{Id = 1};
				var defendant = new Defendant
				{
					Id = 3,
					Name = "Bob"
				};
				@case.Defendants.Add(defendant);
				var tract = new Tract
				{
					Id = 2
				};
				@case.Tracts.Add(tract);
				tract.TractPropertyAccounts.Add(new TractPropertyAccount { AccountNumber = "a", Inactive = true, Jurisdiction = new Jurisdiction { LetterheadOffice = new Office { MailingAddress = new Address { State = State.Texas } }, IsTaxCollectionJurisdiction = true } });
				tract.TractPropertyAccounts.Add(new TractPropertyAccount{AccountNumber = "b", Jurisdiction = new Jurisdiction{LetterheadOffice = new Office{MailingAddress = new Address{State = State.Tennessee}}}});
				defendant.LinkTract(tract);
				var result = converter.Convert(defendant);
				result.LetterHeadOfficeAddress.ShouldContain(State.Tennessee.Description); // active property account info
			}
		}
	}
}