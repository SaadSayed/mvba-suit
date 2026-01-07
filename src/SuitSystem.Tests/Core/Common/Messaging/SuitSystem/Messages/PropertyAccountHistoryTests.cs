using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

using Address = SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address;
using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Tests.Core.Common.Messaging.SuitSystem.Messages
{
	[UsedImplicitly]
	public class PropertyAccountHistoryTests
	{
		[TestFixture]
		public class When_asked_to_get_address_history_description
		{
			[Test][Retry(2)]
			public void Given_a_manual_return_entered_by_a_user()
			{
				const string expected =
					"Mail returned for: SHAW TIMOTHY 8876 US Highway 59 S Marshall, TX 75672-4184 (source: MVBA)";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"Return|SHAW TIMOTHY||8876 US Highway 59 S|Marshall|TX|75672|4184|12/12/2017|manual|MVBA|",
					OwnerDetails = new Owner
					{
						Address = new Address
						{
							ChangedByLoginName = "marc"
						}
					}
				};
				var userCache = new UserCache(new []{new User{ LoginName = "marc", Key = "marc", FirstName="Marc", LastName="Salinas"}}, null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_a_manual_update_is_updated_by_the_tax_office()
			{
				const string expected =
					"Address updated manually by Marc Salinas. [Previous address: TEXTRON BUSINESS SERVICES INC % HAMILTON DENNIS L & ELIZABAETH 699 An County Road 137 Palestine, TX 75801-0838 - source: manual update by Marc Salinas, 05/31/2008]";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"manually|TEXTRON BUSINESS SERVICES INC|% HAMILTON DENNIS L & ELIZABAETH|699 An County Road 137|Palestine|tx|75801|0838|||manual|05/31/2008",
					OwnerDetails = new Owner
					{
						Address = new Address
						{
							ChangedByLoginName = "marc"
						}
					}
				};
				var userCache = new UserCache(new[] { new User { LoginName = "marc", Key = "marc", FirstName = "Marc", LastName = "Salinas" } }, null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}


			[Test][Retry(2)]
			public void Given_a_tax_office_address_is_manually_updated()
			{
				const string expected =
					"Address updated manually. [Previous address: JD MINERALS PO Box 1520 Palestine, TX 75802-1520 - source: tax office, 04/22/2007]";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description = "manually|JD MINERALS||PO Box 1520|Palestine|TX|75802|1520|||tax office|04/22/2007",
					OwnerDetails = new Owner
					{
						Name = "JD MINERALS",
					},
				};
				var userCache = new UserCache(new User[] {  }, null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}


			[Test][Retry(2)]
			public void
				Given_a_tax_office_address_with_blank_city_and_state_that_was_returned_but_unknown_type_updated_by_the_tax_office()
			{
				const string expected =
					"Address updated by tax office. [Previous address: BRISCOE PARKER MYRTIE LAST KNOWN ADDRESS INCORRECT/ CURRENT ADDRESS, - source: tax office, 04/22/2007]";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"tax office|BRISCOE PARKER MYRTIE|LAST KNOWN ADDRESS INCORRECT/|CURRENT ADDRESS|||||||tax office|04/22/2007"
				};
				var userCache = new UserCache(Array.Empty<User>(), null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}


			[Test][Retry(2)]
			public void Given_a_tax_office_address_with_blank_street_that_was_updated_by_the_tax_office()
			{
				const string expected =
					"Address updated by tax office. [Previous address: HARRIS MARY JILL HEROD & JACK FULTON HEROD JR % MARY BRIGMAN Montgemary, TX 77356 - source: tax office, 04/22/2007]";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"tax office|HARRIS MARY JILL HEROD & JACK FULTON HEROD JR|% MARY BRIGMAN||Montgemary|TX|77356||||tax office|04/22/2007"
				};
				var userCache = new UserCache(Array.Empty<User>(), null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_a_tax_office_address_without_zipplus_that_was_updated_by_the_tax_office()
			{
				const string expected =
					"Address updated by tax office. [Previous address: DRINNING ROBERT WAYNE ETUX KATHY AN 4471 Acr 404 Palestine, TX 75803 - source: tax office, 02/17/2012]";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"tax office|DRINNING ROBERT WAYNE ETUX KATHY AN||4471 Acr 404|Palestine|TX|75803||||tax office|02/17/2012"
				};
				var userCache = new UserCache(Array.Empty<User>(), null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_return_from_mass_mail()
			{
				const string expected =
					"Mail returned for: SHAW TIMOTHY RR 1 Box 228 Marshall, TX 75670 (source: mass mail)";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"Return|SHAW TIMOTHY||RR 1 Box 228|Marshall|TX|75670||02/12/2010|ACS-I|mass mail|",
					OwnerDetails = new Owner
					{
						Address = new Address()
                    }
				};
				var userCache = new UserCache(new[] { new User { LoginName = "marc", Key = "marc", FirstName = "Marc", LastName = "Salinas" } }, null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_return_entered_by_the_tax_office()
			{
				const string expected =
					"Mail returned for: COOK KIM FULLER 11 Elk Park Rd Woodland Park, CO 80863-8932 (source: tax office)";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"Return|COOK KIM FULLER||11 Elk Park Rd|Woodland Park|CO|80863|8932|08/28/2007|manual|tax office|",
					OwnerDetails = new Owner
					{
						Address = new Address
						{
							ChangedByLoginName = "marc"
						}
					}
				};
				var userCache = new UserCache(new[] { new User { LoginName = "marc", Key = "marc", FirstName = "Marc", LastName = "Salinas" } }, null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_return_removed()
			{
				const string expected = PropertyAccountHistory.MailReturnRemovedForMessage + "COOK KIM FULLER 11 Elk Park Rd Woodland Park, CO 80863-8932 (source: tax office)";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description = PropertyAccountHistory.MailReturnRemovedForMessage,
					OwnerDetails = new Owner
					{
                        Name = "COOK KIM FULLER",
						Address = new Address
						{
							Street = "11 Elk Park Rd",
                            City = "Woodland Park",
                            State = "CO",
                            ZipCode = "80863",
                            ZipPlus = "8932",
                            ReturnDate = new DateTime(2007, 8, 28),
                            AddressType = "tax office"
						}
					}
				};
				var userCache = new UserCache(new[] { new User { LoginName = "marc", Key = "marc", FirstName = "Marc", LastName = "Salinas" } }, null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_return_processed_electronically_BusInk()
			{
				const string expected =
					"Address updated by return processed electronically. [Previous address: COOK KIM FULLER 4860 W Bayberry St Tucson, AZ 85742-4114 - source: tax office, 10/08/2009]";
				var historyItem = new PropertyAccountHistory
				{
					TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
					Description =
						"return processed electronically|COOK KIM FULLER||4860 W Bayberry St|Tucson|AZ|85742|4114|05/11/2010|BusnsInk|tax office|10/08/2009",
					OwnerDetails = new Owner
					{
						Address = new Address
						{
							ChangedByLoginName = "marc"
						}
					}
				};
				var userCache = new UserCache(new[] { new User { LoginName = "marc", Key = "marc", FirstName = "Marc", LastName = "Salinas" } }, null);
				var result = historyItem.GetDescription(userCache);
				result.ShouldBeEqualTo(expected);
			}
		}
	}
}