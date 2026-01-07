using FluentAssert;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	public class MvbaContactConverterTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_a_jurisdiction__should_map_the_values_from_the_expected_fields()
		{
            var jurisdiction = new Jurisdiction
            {
                Id = 5,
                ContractLongName = "J1",
                MvbaContactPerson = "MvbaContact",
                SuitContactOffice = new Office
                {
                    Name = "SCO",
                    MailingAddress = new Address
                    {
                        Street = "700 Jeffrey Way",
                        City = "Round Rock"
                    }
                },
                SuitAlternatePhone = new Phone
                {
                    Number = "5121234567"
                },
                BranchOffice = new Office
                {
                    PhoneNumber = new Phone
                    {
                        Number = "5123343405"
                    }
                },
                LetterheadOffice = new Office
                {
                    Name = "Letter",
                    MailingAddress = new Address
                    {
                        Street = "700 Jeffrey Way"
                    }
                }
            };

            var result = ConvertToMvbaContactModelForTemplates.Convert(jurisdiction);

            var expectedResult = new MvbaContactModelForTemplates
            {
                ContactOfficeName = jurisdiction.SuitContactOffice.MailingAddress.City,
                ContactPerson = jurisdiction.MvbaContactPerson,
                ContactPhone = jurisdiction.SuitAlternatePhone.ToString(),
                BranchOfficeContactPhone = jurisdiction.BranchOffice.PhoneNumber.ToString(),
                HasContactPerson = true
            };

            var mapperTester = new MappingTester<MvbaContactModelForTemplates>();
            var mapResult = mapperTester.Verify(result, expectedResult);
            mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
		}
	}
}