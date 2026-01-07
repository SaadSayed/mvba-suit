using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class NoticeOfSaleCoverLetterAttorneyConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_case_attorney : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_its_case_has_active_tracts_with_both_active_and_inactive_tract_property_accounts__should_not_include_the_inactive_tract_property_accounts()
			{
				var converter = IoCUtility.GetInstance<ConvertToAttorneyModelForNoticeOfSaleCoverLetter>();
				var @case = new Case();
				var tract = new Tract();
				tract.TractPropertyAccounts.Add(new TractPropertyAccount{AccountNumber = "a", Inactive = true, Jurisdiction = new Jurisdiction{LetterheadOffice = new Office{MailingAddress = new Address{State = State.Texas}}}} );
				tract.TractPropertyAccounts.Add(new TractPropertyAccount{AccountNumber = "b", Jurisdiction = new Jurisdiction{LetterheadOffice = new Office{MailingAddress = new Address{State = State.Tennessee}}}} );
				@case.Tracts.Add(tract);
				var caseAttorney = new CaseAttorney
				                   {
					                   Case = @case,
									   Attorney = new NonMvbaAttorney()
				                   };
				var converted = converter.Convert(caseAttorney);
				converted.LetterHeadOfficeAddress.ShouldNotContain(State.Texas.Description); // the state code of the inactive property account
				converted.LetterHeadOfficeAddress.ShouldContain(State.Tennessee.Description); // the state code of the active property account
			}	
			
		}
	}
}