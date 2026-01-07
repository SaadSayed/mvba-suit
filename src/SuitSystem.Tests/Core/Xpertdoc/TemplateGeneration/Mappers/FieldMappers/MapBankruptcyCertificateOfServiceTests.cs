using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.FieldMappers;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapBankruptcyCertificateOfServiceTests
	{
		[TestFixture]
		public class When_asked_to_get_debtor_language
		{
			[Test][Retry(2)]
			public void Given_one_debtor_should_get_the_debtor_name_and_address_and_us_mail_service_description()
			{
				var debtors = new List<Participant>
				{
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Lawrence W Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					}
				};
				var result = MapBankruptcyCertificateOfService.GetDebtorLanguage(debtors);
				result.ShouldBeEqualTo("Lawrence W Bellinger, 2141 CR 4390 Kempner, Texas 76539 by "+BankruptcyServiceType.Mail.Description);
			}

			[Test][Retry(2)]
			public void Given_two_debtors_with_same_address_should_get_the_debtor_names_and_address_and_us_mail_service_description()
			{
				var debtors = new List<Participant>
				{
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Lawrence W Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					},
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Yesenia Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					},
				};
				var result = MapBankruptcyCertificateOfService.GetDebtorLanguage(debtors);
				result.ShouldBeEqualTo("Lawrence W Bellinger and Yesenia Bellinger, 2141 CR 4390 Kempner, Texas 76539 by "+BankruptcyServiceType.Mail.Description);
			}
			[Test][Retry(2)]
			public void Given_two_debtors_with_same_address_and_one_is_pro_se_should_only_get_the_non_pro_se_debtor_and_us_mail_service_description()
			{
				var debtors = new List<Participant>
				{
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Lawrence W Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					},
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Yesenia Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						},
						Attorneys = { new BankruptcyAttorney{IsProSe = true, Name = "Self"}}
					},
				};
				debtors.Last().Attorneys.Any(x=>x.IsProSe).ShouldBeTrue();
				var result = MapBankruptcyCertificateOfService.GetDebtorLanguage(debtors);
				result.ShouldBeEqualTo("Lawrence W Bellinger, 2141 CR 4390 Kempner, Texas 76539 by "+BankruptcyServiceType.Mail.Description);
			}
			[Test][Retry(2)]
			public void Given_all_debtors_are_pro_se__should_get_empty_string()
			{
				var debtors = new List<Participant>
				{
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Lawrence W Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						},
						Attorneys = { new BankruptcyAttorney{IsProSe = true, Name = "Self"}}
					},
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Yesenia Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						},
						Attorneys = { new BankruptcyAttorney{IsProSe = true, Name = "Self"}}
					},
				};
				debtors.Last().Attorneys.Any(x=>x.IsProSe).ShouldBeTrue();
				var result = MapBankruptcyCertificateOfService.GetDebtorLanguage(debtors);
				result.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_two_debtors_with_different_addresses_should_get_each_debtor_name_and_address_as_sentence_and_us_mail_service_description()
			{
				var debtors = new List<Participant>
				{
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Lawrence W Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					},
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Yesenia Bellinger",
						Address = new Address
						{
							Street = "123 Main St",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					},
				};
				var result = MapBankruptcyCertificateOfService.GetDebtorLanguage(debtors);
				result.ShouldBeEqualTo("Lawrence W Bellinger, 2141 CR 4390 Kempner, Texas 76539 and Yesenia Bellinger, 123 Main St Kempner, Texas 76539 by "+BankruptcyServiceType.Mail.Description);
			}
			[Test][Retry(2)]
			public void Given_two_debtors_where_one_has_an_empty_address_should_only_get_debtor_that_has_an_address_and_us_mail_service_description()
			{
				var debtors = new List<Participant>
				{
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Lawrence W Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					},
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Yesenia Bellinger",
						Address = new Address()
					},
				};
				var result = MapBankruptcyCertificateOfService.GetDebtorLanguage(debtors);
				result.ShouldBeEqualTo("Lawrence W Bellinger, 2141 CR 4390 Kempner, Texas 76539 by "+BankruptcyServiceType.Mail.Description);
			}
			[Test][Retry(2)]
			public void Given_two_debtors_where_one_has_a_null_address_should_only_debtor_that_has_an_address_and_us_mail_service_description()
			{
				var debtors = new List<Participant>
				{
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Lawrence W Bellinger",
						Address = new Address
						{
							Street = "2141 CR 4390",
							City = "Kempner",
							State = State.Texas,
							ZipCode = "76539"
						}
					},
					new Participant
					{
						ParticipantType = BankruptcyParticipantType.Debtor,
						Name = "Yesenia Bellinger",
						Address = null
					},
				};
				var result = MapBankruptcyCertificateOfService.GetDebtorLanguage(debtors);
				result.ShouldBeEqualTo("Lawrence W Bellinger, 2141 CR 4390 Kempner, Texas 76539 by "+BankruptcyServiceType.Mail.Description);
			}
		}
	}
}