using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	[UsedImplicitly]
	public class GetDataloadTaxRecordsFromMapoutFileTests
	{
		public class Base
		{
			protected const string DefaultAccountNumber = "ABC123";
			protected const string DefaultId = "987";
			
			protected Tuple<DataloadAccountTaxRecord, Notification> Convert(params Action<MapoutFileRecord>[] actions)
			{
				var input = new MapoutFileRecord
				{
					Id = DefaultId,
					AccountNumber =  DefaultAccountNumber,
					TaxYear = "2018"
				};
				actions.ForEach(x => x(input));
				var dataloadAccount = GetDataloadTaxRecordsFromMapoutFile.Convert(input);
				var notification = new Notification();
				foreach (var errorMessage in dataloadAccount.ErrorMessages)
				{
					NotificationSeverity severity;
					switch (errorMessage.Severity)
					{
						case "Warning":
							severity = NotificationSeverity.Warning;
							break;
						case "Info":
							severity = NotificationSeverity.Info;
							break;
						default:
							//case "Error":
							severity = NotificationSeverity.Error;
							break;
					}
					notification.Add(new NotificationMessage(severity, errorMessage.Description));
				}
				return new Tuple<DataloadAccountTaxRecord, Notification>(dataloadAccount, notification);
			}
		}

		[TestFixture]
		public class When_asked_to_populate_Id : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__Should_give_an_error_message()
			{
				const string value = null;
				var notification = Convert(x => x.Id = value);
				notification.Item2.IsValid.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_null__Should_use_the_value()
			{
				const string value = "13";
				var notification = Convert(x => x.Id = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.FileLineId.ShouldBeEqualTo(value);
			}
			
			[Test][Retry(2)]
			public void Given_value_has_leading_or_trailing_whitespace__should_use_the_trimmed_value()
			{
				const string value = " Abc ";
				var notification = Convert(x => x.Id = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.FileLineId.ShouldBeEqualTo(value.Trim());
			}
		}

		[TestFixture]
		public class When_asked_to_populate_TaxRollKey : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_use_empty_string()
			{
				const string value = null;
				var notification = Convert(x => x.TaxRollKey = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TaxRollKey.ShouldNotBeNull();
				notification.Item1.TaxRollKey.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_not_null__should_use_the_value()
			{
				const string value = "Abc";
				var notification = Convert(x => x.TaxRollKey = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TaxRollKey.ShouldBeEqualTo(value);
			}
			[Test][Retry(2)]
			public void Given_value_has_leading_or_trailing_whitespace__should_use_the_trimmed_value()
			{
				const string value = " Abc ";
				var notification = Convert(x => x.TaxRollKey = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TaxRollKey.ShouldBeEqualTo(value.Trim());
			}
		}

		[TestFixture]
		public class When_asked_to_format_date_if_valid : Base
		{
			[Test][Retry(2)]
			public void Given_null__should_return_null()
			{
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(null);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_empty_string__should_return_null()
			{
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy("");
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_00000000__should_return_null()
			{
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_an_input_with_other_than_8_characters__should_return_null()
			{
				var input = "";
				for (var i = 1; i < 10; i++)
				{
					input += "0";
					if (i == 8)
						continue;

					var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
					result.ShouldBeNull();
				}
			}

			[Test][Retry(2)]
			public void Given_an_input_with_zero_month__should_return_null()
			{
				const string input = "00172018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_an_input_with_month_greater_than_12__should_return_null()
			{
				const string input = "172018";
				for (var month = 13; month < 100; month++)
				{
					var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(month + input);
					result.ShouldBeNull();
				}
			}
			[Test][Retry(2)]
			public void Given_an_input_with_zero_day__should_return_null()
			{
				const string input = "04002018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_an_input_with_day_greater_than_31__should_return_null()
			{
				const string input = "2018";
				for (var day = 31; day < 100; day++)
				{
					var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy("04"+ day + input);
					result.ShouldBeNull();
				}
			}
			[Test][Retry(2)]
			public void Given_an_input_with_zero_year__should_return_null()
			{
				const string input = "04170000";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_an_input_with_year_less_than_min__should_return_null()
			{
				const string input = "0417";
				for (var year = 1; year < GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas; year++)
				{
					var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input+year.ToString().PadLeft(4, '0'));
					result.ShouldBeNull();
				}
			}
			[Test][Retry(2)]
			public void Given_date_with_Feb_having_day_greater_than_29__should_return_null()
			{
				const string input = "02302018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_date_with_April_having_day_31__should_return_null()
			{
				const string input = "04312018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_date_with_June_having_day_31__should_return_null()
			{
				const string input = "06312018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_date_with_Sept_having_day_31__should_return_null()
			{
				const string input = "09312018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_date_with_Nov_having_day_31__should_return_null()
			{
				const string input = "11312018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_valid_date_should_return_the_parsed_date()
			{
				const string input = "04/17/2018";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeEqualTo(new DateTime(2018, 4, 17));
			}

			[Test][Retry(2)]
			public void Given_the_min_valid_date_should_return_the_formatted_date()
			{
				var input = "01/01/"+GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas;
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeEqualTo(new DateTime(GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas, 1, 1));
			}

			[Test][Retry(2)]
			public void Given_the_max_valid_date_should_return_the_formatted_date()
			{
				const string input = "12/31/2099";
				var result = GetDataloadTaxRecordsFromMapoutFile.ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(input);
				result.ShouldBeEqualTo(new DateTime(2099, 12, 31));
			}
		}

		[TestFixture]
		public class When_asked_to_populate_JurisdictionCode : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_use_empty_string()
			{
				const string value = null;
				var notification = Convert(x => x.JurisdictionCode = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JurisdictionCode.ShouldNotBeNull();
				notification.Item1.JurisdictionCode.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_not_null__should_use_the_value()
			{
				const string value = "Abc";
				var notification = Convert(x => x.JurisdictionCode = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JurisdictionCode.ShouldBeEqualTo(value);
			}
			[Test][Retry(2)]
			public void Given_value_has_leading_or_trailing_whitespace__should_use_the_trimmed_value()
			{
				const string value = " Abc ";
				var notification = Convert(x => x.JurisdictionCode = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JurisdictionCode.ShouldBeEqualTo(value.Trim());
			}
		}
		[TestFixture]
		public class When_asked_to_populate_Name1 : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_name_to__BLANK_NAME_FIELD_account_number()
			{
				var notification = Convert(x => x.Name1 = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name1.ShouldBeEqualTo("BLANK NAME FIELD "+DefaultAccountNumber);
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_name_to__BLANK_NAME_FIELD_account_number()
			{
				var notification = Convert(x => x.Name1 = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name1.ShouldBeEqualTo("BLANK NAME FIELD "+DefaultAccountNumber);
			}

			[Test][Retry(2)]
			public void Given_value_is_empty_and_original_account_number_has_punctuation__should_set_name_to__BLANK_NAME_FIELD__converted_account_number()
			{
				var notification = Convert(x => x.Name1 = "", x => x.AccountNumber = "013-3321");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name1.ShouldBeEqualTo("BLANK NAME FIELD "+"0133321");
			}

			[Test][Retry(2)]
			public void Given_value_contains_SPACE_SPACE_STAR__should_replace_the_sequence_with_SPACE()
			{
				var notification = Convert(x => x.Name1 = "Bob  *Jones");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name1.ShouldBeEqualTo("Bob Jones");
			}

			[Test][Retry(2)]
			public void Given_value_contains_embedded_duplicate_spaces__should_reduce_whitespace_to_one_between_words()
			{
				var notification = Convert(x => x.Name1 = "Bob  Jones");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name1.ShouldBeEqualTo("Bob Jones");
			}

			[Test][Retry(2)]
			public void Given_value_contains_only_sequences_of_SPACE_SPACE_STAR__should_set_name_to__BLANK_NAME_FIELD_account_number()
			{
				var notification = Convert(x => x.Name1 = "  *  *  *");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name1.ShouldBeEqualTo("BLANK NAME FIELD "+DefaultAccountNumber);
			}
		}

		[TestFixture]
		public class When_asked_to_populate_Name2 : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_name_to__null()
			{
				var notification = Convert(x => x.Name2 = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_name_to__null()
			{
				var notification = Convert(x => x.Name2 = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_value_contains_SPACE_SPACE_STAR__should_replace_the_sequence_with_SPACE()
			{
				var notification = Convert(x => x.Name2 = "Bob  *Jones");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeEqualTo("Bob Jones");
			}

			[Test][Retry(2)]
			public void Given_value_contains_embedded_duplicate_spaces__should_reduce_whitespace_to_one_between_words()
			{
				var notification = Convert(x => x.Name2 = "Bob  Jones");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeEqualTo("Bob Jones");
			}

			[Test][Retry(2)]
			public void Given_value_contains_only_sequences_of_SPACE_SPACE_STAR__should_set_name_to_null()
			{
				var notification = Convert(x => x.Name2 = "  *  *  *");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Name1_is__SUSPENSE__and_MailingAddress_Street_is_empty_and_Name2_is_empty__should_set_Name2_to_the_account_number()
			{
				var notification = Convert(x => x.Name1 = "SUSPENSE", x => x.Name2 = "  *");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeEqualTo(DefaultAccountNumber);
			}
			[Test][Retry(2)]
			public void Given_Name1_is__SUSPENSE__and_MailingAddress_Street_is_not_empty_and_Name2_is_empty__should_set_Name2_to_null()
			{
				var notification = Convert(x => x.Name1 = "SUSPENSE", x => x.MailingAddress = new Address{Street = "a"}, x => x.Name2 = "  *");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_Name1_is__SUSPENSE__and_MailingAddress_Street_is_empty_and_Name2_is_not_empty__should_set_Name2_to_the_trimmed_value()
			{
				var notification = Convert(x => x.Name1 = "SUSPENSE", x => x.Name2 = " A ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Name2.ShouldBeEqualTo("A");
			}
		}

		[TestFixture]
		public class When_asked_to_populate_MailingStreet : Base
		{
			[Test][Retry(2)]
			public void Given_MailingAddress_Street_is_null_and_MailingAddress_CareOf_is_null__should_set_the_value_to_empty_string()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = null,
					CareOf = null
				});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingStreet.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_MailingAddress_Street_is_not_empty_and_MailingAddress_CareOf_is_null__should_set_the_value_to_trimmed_street()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = " A ",
					CareOf = null
				});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingStreet.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_MailingAddress_Street_is_not_empty_and_MailingAddress_CareOf_is_empty__should_set_the_value_to_trimmed_street()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = " A ",
					CareOf = ""
				});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingStreet.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_MailingAddress_Street_is_null_and_MailingAddress_CareOf_is_not_empty__should_set_the_value_to_trimmed_careOf()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = null,
					CareOf = " B "
				});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingStreet.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_MailingAddress_Street_is_empty_and_MailingAddress_CareOf_is_not_empty__should_set_the_value_to_trimmed_careOf()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = "",
					CareOf = " B "
				});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingStreet.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_MailingAddress_Street_is_not_empty_and_MailingAddress_CareOf_is_not_empty__should_set_the_value_to_trimmed_street_SPACE_trimmed_careOf()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = " A ",
					CareOf = " B "
				});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingStreet.ShouldBeEqualTo("A B");
			}
			[Test][Retry(2)]
			public void Given_result_is_longer_than_MaxMailingStreetLength__should_log_it()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = new string(Enumerable.Repeat('a', GetDataloadTaxRecordsFromMapoutFile.MaxMailingStreetLength + 1).ToArray()),
					CareOf = null
				});
				notification.Item2.IsValid.ShouldBeTrue();
                notification.Item2.Infos.Any().ShouldBeTrue();
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_MailingAddress_Street_is_null_and_MailingAddress_CareOf_starts_with_a_percent__should_log_it()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = null,
					CareOf = "% bob"
				});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item2.Infos.Any().ShouldBeTrue();
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_MailingAddress_Street_is_empty_and_MailingAddress_CareOf_starts_with_a_percent__should_log_it()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = "",
					CareOf = "% bob"
				});
				notification.Item2.IsValid.ShouldBeTrue();
                notification.Item2.Infos.Any().ShouldBeTrue();
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_MailingAddress_Street_starts_with_a_percent_and_MailingAddress_CareOf_is_null__should_log_it()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = "% Bob",
					CareOf = null
				});
				notification.Item2.IsValid.ShouldBeTrue();
                notification.Item2.Infos.Any().ShouldBeTrue();
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_MailingAddress_Street_starts_with_a_percent_and_MailingAddress_CareOf_is_empty__should_log_it()
			{
				var notification = Convert(x => x.MailingAddress = new Address
				{
					Street = "% Bob",
					CareOf = ""
				});
				notification.Item2.IsValid.ShouldBeTrue();
                notification.Item2.Infos.Any().ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_populate_MailingCity : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {City = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingCity.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {City = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingCity.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty_and_contains_no_special_characters__should_set_it_to_the_trimmed_value()
			{
				var notification = Convert(x => x.MailingAddress = new Address {City = " B "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingCity.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_value_contains_special_characters__should_replace_them_with_SPACE()
			{
				var notification = Convert(x => x.MailingAddress = new Address {City = new string(new[]{'B', (char)0x00, (char)0x0a, (char)0x0c, 'C'})});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingCity.ShouldBeEqualTo("B   C");
			}
		}

		[TestFixture]
		public class When_asked_to_populate_MailingState : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {State = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingState.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {State = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingState.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.MailingAddress = new Address {State = " B "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingState.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_value_is_longer_than_2_characters__should_log_it()
			{
				var notification = Convert(x => x.MailingAddress = new Address {State = "Tex"});
				notification.Item2.IsValid.ShouldBeTrue();
                notification.Item2.Infos.Any().ShouldBeTrue();
			}
		}
		[TestFixture]
		public class When_asked_to_populate_MailingZipCode : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipCode.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipCode.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = " 12345 "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipCode.ShouldBeEqualTo("12345");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_longer_than_5_characters__should_log_it()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = "123456"});
				notification.Item2.IsValid.ShouldBeTrue();
                notification.Item2.Infos.Any().ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_value_is_00000__should_set_it_to_null()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = "00000"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipCode.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_has_any_non_zero_digits_and_is_all_digits_but_less_than_5_characters__should_left_pad_it_with_zero_to_5_characters__L019C2()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = "9"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipCode.ShouldBeEqualTo("00009");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_all_digits_like__MR_SPACE_2004__should_set_it_to_null__L019C2()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = "MR 2004"});
				notification.Item2.IsValid.ShouldBeTrue();
                notification.Item2.Infos.ShouldContain("MR 2004");
				notification.Item1.MailingZipCode.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is__7555_DASH__should_set_it_to_null__L019C2()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipCode = "7555-"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipCode.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_populate_MailingZipPlus : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_all_digits_and_less_than_4_characters__should_left_pad_it_with_0_to_4_characters()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = "533"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeEqualTo("0533");
			}
			[Test][Retry(2)]
			public void Given_value_is_all_non_digits__should_return_null()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = "____"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = " 1234 "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeEqualTo("1234");
			}
			[Test][Retry(2)]
			public void Given_value_is_0000__should_set_it_to_null()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = "0000"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_000__should_set_it_to_null()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = "000"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_00__should_set_it_to_null()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = "00"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_0__should_set_it_to_null()
			{
				var notification = Convert(x => x.MailingAddress = new Address {ZipPlus = "0"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MailingZipPlus.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_populate_ReturnIndicator : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_N()
			{
				var notification = Convert(x => x.ReturnIndicator = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.ReturnIndicator.ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_empty__should_set_it_to_N()
			{
				var notification = Convert(x => x.ReturnIndicator = " ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.ReturnIndicator.ShouldBeEqualTo("N");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_Y__should_use_it()
			{
				var notification = Convert(x => x.ReturnIndicator = " Y ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.ReturnIndicator.ShouldBeEqualTo("Y");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_M__should_use_it()
			{
				var notification = Convert(x => x.ReturnIndicator = " M ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.ReturnIndicator.ShouldBeEqualTo("M");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_N__should_use_it()
			{
				var notification = Convert(x => x.ReturnIndicator = " N ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.ReturnIndicator.ShouldBeEqualTo("N");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_not_Y_or_M_or_N__should_set_it_to_N()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if ("YMN".Contains(ch))
					{
						continue;
					}
					var notification = Convert(x => x.ReturnIndicator = new string(new []{' ', ch, ' '}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.ReturnIndicator.ShouldBeEqualTo("N");
				}
			}
		}
		[TestFixture]
		public class When_asked_to_populate_PropertyType : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_U()
			{
				var notification = Convert(x => x.PropertyType = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("U");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_empty__should_set_it_to_U()
			{
				var notification = Convert(x => x.PropertyType = " ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("U");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_R__should_use_it()
			{
				var notification = Convert(x => x.PropertyType = " R ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("R");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_P__should_use_it()
			{
				var notification = Convert(x => x.PropertyType = " P ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("P");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_H__should_use_it()
			{
				var notification = Convert(x => x.PropertyType = " H ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("H");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_X__should_use_it()
			{
				var notification = Convert(x => x.PropertyType = " X ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("X");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_U__should_use_it()
			{
				var notification = Convert(x => x.PropertyType = " U ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("U");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_O__should_use_it()
			{
				var notification = Convert(x => x.PropertyType = " O ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("O");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_M__should_set_it_to_H()
			{
				var notification = Convert(x => x.PropertyType = " M ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyType.ShouldBeEqualTo("H");
			}


			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given_trimmed_value_is_not_in_RPHXUOM__should_set_it_to_U()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					// ReSharper disable once StringLiteralTypo
					if ("RPHXUOM".Contains(ch))
					{
						continue;
					}
					var notification = Convert(x => x.PropertyType = new string(new []{' ', ch, ' '}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.PropertyType.ShouldBeEqualTo("U");
				}
			}
		}

		[TestFixture]
		public class When_asked_to_populate_AccountNumber : Base
		{
			[Test][Retry(2)]
			public void Given_AccountNumber_is_null_and_GeoNumber_is_null__should_set_it_to__UNKNOWN_plus_Id_and_log_it()
			{
				var notification = Convert(x => x.AccountNumber = null, x=> x.GeoNumber = null);
				notification.Item1.AccountNumber.ShouldBeEqualTo("UNKNOWN "+DefaultId);
                notification.Item2.Infos.Contains("No Account or GeoNumber").ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_AccountNumber_is_empty_and_GeoNumber_is_null__should_set_it_to__UNKNOWN_plus_Id_and_log_it()
			{
				var notification = Convert(x => x.AccountNumber = "", x=> x.GeoNumber = null);
				notification.Item1.AccountNumber.ShouldBeEqualTo("UNKNOWN "+DefaultId);
                notification.Item2.Infos.Contains("No Account or GeoNumber").ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_trimmed_AccountNumber_contains_valid_characters__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.AccountNumber = " abc ");
				notification.Item1.AccountNumber.ShouldBeEqualTo("abc");
			}
			[Test][Retry(2)]
			public void Given_trimmed_AccountNumber_contains_invalid_characters__should_remove_them()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if (Regex.IsMatch(new string(new []{ch}), "[A-Za-z0-9\r\n|]"))
					{
						continue;
					}
					var notification = Convert(x => x.AccountNumber = new string(new []{'A', ch, 'B'}));
					notification.Item2.IsValid.ShouldBeTrue((int)ch+"");
					notification.Item1.AccountNumber.ShouldBeEqualTo("AB");
				}
			}
		}
		[TestFixture]
		public class When_asked_to_populate_GeoNumber : Base
		{
			[Test][Retry(2)]
			public void Given_GeoNumber_is_null__should_set_it_to__should_set_it_to_empty_string()
			{
				var notification = Convert(x => x.GeoNumber = null);
				notification.Item1.GeoNumber.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_GeoNumber_is_empty__should_set_it_to__should_set_it_to_empty_string()
			{
				var notification = Convert(x => x.GeoNumber = "");
				notification.Item1.GeoNumber.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_trimmed_GeoNumber_contains_valid_characters__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.GeoNumber = " abc ");
				notification.Item1.GeoNumber.ShouldBeEqualTo("abc");
			}
			
			[Test][Retry(2)]
			public void Given_trimmed_GeoNumber_contains_invalid_characters__should_remove_them()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if (Regex.IsMatch(new string(new []{ch}), "[A-Za-z0-9]"))
					{
						continue;
					}
					var notification = Convert(x => x.GeoNumber = new string(new []{'A', ch, 'B'}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.GeoNumber.ShouldBeEqualTo("AB");
				}
			}
		}
        
		[TestFixture]
		public class When_asked_to_populate_MvbaAccountNumber : Base
		{
			[Test][Retry(2)]
			public void Given_AccountNumber_is_null_and_GeoNumber_is_null__should_set_it_to__UNKNOWN_plus_Id()
			{
				var notification = Convert(x => x.AccountNumber = null, x => x.GeoNumber = null);
				notification.Item1.MvbaAccountNumber.ShouldBeEqualTo("UNKNOWN "+DefaultId);
			}

			[Test][Retry(2)]
			public void Given_AccountNumber_is_empty_and_GeoNumber_is_null__should_set_it_to__UNKNOWN_plus_Id()
			{
				var notification = Convert(x => x.AccountNumber = "", x => x.GeoNumber = null);
				notification.Item1.MvbaAccountNumber.ShouldBeEqualTo("UNKNOWN "+DefaultId);
			}
			[Test][Retry(2)]
			public void Given_AccountNumber_is_null_and_GeoNumber_is_empty__should_set_it_to__UNKNOWN_plus_Id()
			{
				var notification = Convert(x => x.AccountNumber = null, x => x.GeoNumber = "");
				notification.Item1.MvbaAccountNumber.ShouldBeEqualTo("UNKNOWN "+DefaultId);
			}

			[Test][Retry(2)]
			public void Given_AccountNumber_is_empty_and_GeoNumber_is_empty__should_set_it_to__UNKNOWN_plus_Id()
			{
				var notification = Convert(x => x.AccountNumber = "", x => x.GeoNumber = "");
				notification.Item1.MvbaAccountNumber.ShouldBeEqualTo("UNKNOWN "+DefaultId);
			}

			[Test][Retry(2)]
			public void Given_AccountNumber_is_null_and_trimmed_GeoNumber_contains_valid_characters__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.AccountNumber = null, x => x.GeoNumber = " abc ");
				notification.Item1.MvbaAccountNumber.ShouldBeEqualTo("abc");
			}

			[Test][Retry(2)]
			public void Given_trimmed_AccountNumber_contains_valid_characters_and_GeoNumber_is_null__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.AccountNumber = " abc ", x => x.GeoNumber = null);
				notification.Item1.MvbaAccountNumber.ShouldBeEqualTo("abc");
			}
			
			[Test][Retry(2)]
			public void Given_trimmed_AccountNumber_contains_invalid_characters__should_remove_them()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if (Regex.IsMatch(new string(new []{ch}), "[A-Za-z0-9\r\n|]"))
					{
						continue;
					}
					var notification = Convert(x => x.AccountNumber = new string(new []{'A', ch, 'B'}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.MvbaAccountNumber.ShouldBeEqualTo("AB");
				}
			}
			
			[Test][Retry(2)]
			public void Given_trimmed_GeoNumber_contains_invalid_characters__should_remove_them()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if (Regex.IsMatch(new string(new []{ch}), "[A-Za-z0-9]"))
					{
						continue;
					}
					var notification = Convert(x => x.GeoNumber = new string(new []{'A', ch, 'B'}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.MvbaAccountNumber.ShouldBeEqualTo(DefaultAccountNumber+ "AB");
				}
			}
		}

		[TestFixture]
		public class When_asked_to_populate_LegalDescription : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalDescription = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LegalDescription.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalDescription = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LegalDescription.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty_and_contains_no_special_characters__should_set_it_to_the_trimmed_value()
			{
				var notification = Convert(x => x.LegalDescription = " B ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LegalDescription.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_value_contains_newline_or_record_characters__should_replace_them_with_SPACE()
			{
				var notification = Convert(x => x.LegalDescription = new string(new[]{'B', (char)0x00, (char)0x0a, (char)0x0c, 'C'}));
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LegalDescription.ShouldBeEqualTo("B   C");
			}
			[Test][Retry(2)]
			public void Given_value_contains_non_keyboard_special_characters__should_replace_them_with_SPACE()
			{
				var notification = Convert(x => x.LegalDescription = "INVENTORY MACHINERY & EQUIPMENT 3000"+(char)0xd8);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LegalDescription.ShouldBeEqualTo("INVENTORY MACHINERY & EQUIPMENT 3000");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_SelectFlag : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SueIndicator = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SelectFlag.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SueIndicator = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SelectFlag.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_set_it_to_the_trimmed_value()
			{
				var notification = Convert(x => x.SueIndicator = " B ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SelectFlag.ShouldBeEqualTo("B");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_CauseNumber : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Cause = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.CauseNumber.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Cause = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.CauseNumber.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_set_it_to_the_trimmed_value()
			{
				var notification = Convert(x => x.Cause = " B ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.CauseNumber.ShouldBeEqualTo("B");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_JurisCause : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.JurisCause = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JurisCause.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.JurisCause = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JurisCause.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_set_it_to_the_trimmed_value()
			{
				var notification = Convert(x => x.JurisCause = " B ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JurisCause.ShouldBeEqualTo("B");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_JudgmentDate : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentDate = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentDate = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_00000000__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentDate = GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_year_value_is_less_than_min_yyyyMMdd__should_set_it_to_null_and_set_an_error_message()
			{
				// ReSharper disable once ArrangeRedundantParentheses
				var notification = Convert(x => x.JudgmentDate = (GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas -1)+"1231");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.JudgmentDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_year_value_is_greater_than_or_equal_to_min_yyyyMMdd__should_use_the_value()
			{
				var notification = Convert(x => x.JudgmentDate = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas+"0101");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentDate.ShouldBeEqualTo("01/01/"+GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas);
			}
			[Test][Retry(2)]
			public void Given_year_value_is_greater_than_current_year_yyyyMMdd__should_set_it_to_null_and_set_an_error_message()
			{
				// ReSharper disable once ArrangeRedundantParentheses
				var notification = Convert(x => x.JudgmentDate = (DateTime.Now.Year+1)+"1231");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.JudgmentDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_year_value_is_less_than_min_MM_SLASH_dd_SLASH_yyyy__should_set_it_to_null_and_set_an_error_message()
			{
				var notification = Convert(x => x.JudgmentDate = "12/31/"+(GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas -1));
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.JudgmentDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_year_value_is_greater_than_or_equal_to_min_MM_SLASH_dd_SLASH_yyyy__should_use_the_value()
			{
				var notification = Convert(x => x.JudgmentDate = "01/01/"+GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentDate.ShouldBeEqualTo("01/01/"+GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas);
			}
			[Test][Retry(2)]
			public void Given_year_value_is_greater_than_current_year_MM_SLASH_dd_SLASH_yyyy__should_set_it_to_null_and_set_an_error_message()
			{
				var notification = Convert(x => x.JudgmentDate = "12/31/"+(DateTime.Now.Year+1));
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.JudgmentDate.ShouldBeNull();			}
		}

		[TestFixture]
		public class When_asked_to_populate_SitusStreet : Base
		{
			[Test][Retry(2)]
			public void Given_SitusAddress_is_null__should_set_it_to_empty_string()
			{
				var notification = Convert(x => x.SitusAddress = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Street_is_null_and_CareOf_is_null__should_set_it_to_empty_string()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = null, CareOf = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Street_is_empty_and_CareOf_is_null__should_set_it_to_empty_string()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = "", CareOf = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Street_is_null_and_CareOf_is_empty__should_set_it_to_empty_string()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = null, CareOf = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Street_is_empty_and_CareOf_is_empty__should_set_it_to_empty_string()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = "", CareOf = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Street_is_empty_and_CareOf_is_not_empty__should_set_it_to_trimmed_careOf()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = "", CareOf = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_Street_is_null_and_CareOf_is_not_empty__should_set_it_to_trimmed_careOf()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = null, CareOf = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_Street_is_not_empty_and_CareOf_is_null__should_set_it_to_trimmed_street()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = " B ", CareOf = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_Street_is_not_empty_and_CareOf_is_empty__should_set_it_to_trimmed_street()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = " B ", CareOf = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_Street_is_not_empty_and_CareOf_is_not_empty__should_set_it_to_trimmed_street_SPACE_trimmed_careOf()
			{
				var notification = Convert(x => x.SitusAddress = new Address{Street = " A ", CareOf = " B "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusStreet.ShouldBeEqualTo("A B");
			}
		}

		[TestFixture]
		public class When_asked_to_populate_SitusCity : Base
		{
			[Test][Retry(2)]
			public void Given_SitusAddress_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SitusAddress = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusCity.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SitusAddress = new Address{City = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusCity.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SitusAddress = new Address{City = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusCity.ShouldBeEqualTo("");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_SitusState : Base
		{
			[Test][Retry(2)]
			public void Given_SitusAddress_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SitusAddress = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusState.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SitusAddress = new Address{State = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusState.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.SitusAddress = new Address{State = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusState.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_to_populate_SitusZipCode : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipCode = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipCode.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipCode = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipCode.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipCode = " 12345 "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipCode.ShouldBeEqualTo("12345");
			}
			[Test][Retry(2)]
			public void Given_value_is_00000__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipCode = "00000"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipCode.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_populate_SitusZipPlus : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_0000__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = "0000"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_value_is_all_digits_and_less_than_4_characters__should_left_pad_it_with_0_to_4_characters()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = "533"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeEqualTo("0533");
			}
			[Test][Retry(2)]
			public void Given_value_is_all_non_digits__should_return_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = "____"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = " 1234 "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeEqualTo("1234");
			}

			[Test][Retry(2)]
			public void Given_value_is_000__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = "000"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_00__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = "00"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_0__should_set_it_to_null()
			{
				var notification = Convert(x => x.SitusAddress = new Address {ZipPlus = "0"});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.SitusZipPlus.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_populate_Acres : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Acres.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Acres = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Acres.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_0__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Acres = 0});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Acres.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_populate_Tract : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Tract.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Tract = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Tract.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Tract = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Tract.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Tract = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Tract.ShouldBeEqualTo("A");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_Block : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Block.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Block = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Block.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Block = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Block.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Block = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Block.ShouldBeEqualTo("A");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_Lot : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Lot.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Lot = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Lot.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Lot = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Lot.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Lot = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Lot.ShouldBeEqualTo("A");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_Addition : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Addition.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Addition = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Addition.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Addition = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Addition.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Addition = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Addition.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_value_contains_PIPE__should_report_it()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {Addition = " A|B "});
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.Addition.ShouldBeEqualTo("A|B");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_TypeInterest : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TypeInterest.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {TypeInterest = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TypeInterest.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {TypeInterest = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TypeInterest.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {TypeInterest = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TypeInterest.ShouldBeEqualTo("A");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_LeaseType : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LeaseType.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {LeaseType = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LeaseType.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {LeaseType = ""});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LeaseType.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {LeaseType = " A "});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.LeaseType.ShouldBeEqualTo("A");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_MineralLeaseNumber : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MineralLeaseNumber.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {MineralLeaseNumber = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MineralLeaseNumber.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				const string value = "5-19";
				var notification = Convert(x => x.LegalInfo = new LegalInfo {MineralLeaseNumber = value});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MineralLeaseNumber.ShouldBeEqualTo(value);
			}
		}
		[TestFixture]
		public class When_asked_to_populate_MineralInterest : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MineralInterest.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {MineralInterest = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MineralInterest.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				const decimal value = 5.123456m;
				var notification = Convert(x => x.LegalInfo = new LegalInfo {MineralInterest = value});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MineralInterest.ShouldBeEqualTo(value);
			}
		}
		[TestFixture]
		public class When_asked_to_populate_DecimalInterest : Base
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DecimalInterest.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.LegalInfo = new LegalInfo {DecimalInterest = null});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DecimalInterest.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				const decimal value = 5.123456m;
				var notification = Convert(x => x.LegalInfo = new LegalInfo {DecimalInterest = value});
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DecimalInterest.ShouldBeEqualTo(value);
			}
		}
		[TestFixture]
		public class When_asked_to_populate_Receipt : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Receipt = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Receipt.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Receipt = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Receipt.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.Receipt = " A ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Receipt.ShouldBeEqualTo("A");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_Bankruptcy : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.Bankruptcy = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Bankruptcy.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_null()
			{
				var notification = Convert(x => x.Bankruptcy = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Bankruptcy.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.Bankruptcy = " A ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Bankruptcy.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_value_is_DISMISSED__should_set_it_to_null()
			{
				var notification = Convert(x => x.Bankruptcy = " DISMISSED ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.Bankruptcy.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_populate_PropertyLoadComment : Base
		{
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_null_and_Comment_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Bankruptcy = null, x=> x.Comment = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_empty_and_Comment_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Bankruptcy = "", x=> x.Comment = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_null_and_Comment_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Bankruptcy = null, x=> x.Comment = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_empty_and_Comment_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Bankruptcy = "", x=> x.Comment = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_empty_and_Comment_is_not_empty__should_set_it_to_trimmed_comment()
			{
				var notification = Convert(x => x.Bankruptcy = "", x=> x.Comment = " A ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_not_empty_and_Comment_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Bankruptcy = "A", x=> x.Comment = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_not_empty_and_Comment_is_empty__should_set_it_to_empty()
			{
				var notification = Convert(x => x.Bankruptcy = "A", x=> x.Comment = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_not_empty_and_Comment_is_not_empty__should_set_it_to_trimmed_comment()
			{
				var notification = Convert(x => x.Bankruptcy = "A", x=> x.Comment = "B");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("B");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_DISMISSED_and_Comment_is_not_empty_and_does_not_contain_BK_DISMISSED__should_set_it_to_trimmed_comment_SPACE_BK_DISMISSED()
			{
				var notification = Convert(x => x.Bankruptcy = "DISMISSED", x=> x.Comment = "X");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("X BK DISMISSED");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_DISMISSED_and_Comment_is_not_empty_and_contains_BK_DISMISSED__should_set_it_to_trimmed_comment()
			{
				// ReSharper disable once StringLiteralTypo
				var notification = Convert(x => x.Bankruptcy = "DISMISSED", x=> x.Comment = " XBK DISMISSEDY ");
				notification.Item2.IsValid.ShouldBeTrue();
				// ReSharper disable once StringLiteralTypo
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("XBK DISMISSEDY");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_DISMISSED_and_Comment_is_empty__should_set_it_to_BK_DISMISSED()
			{
				var notification = Convert(x => x.Bankruptcy = "DISMISSED", x=> x.Comment = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("BK DISMISSED");
			}
			[Test][Retry(2)]
			public void Given_Bankruptcy_is_DISMISSED_and_Comment_is_null__should_set_it_to_BK_DISMISSED()
			{
				var notification = Convert(x => x.Bankruptcy = "DISMISSED", x => x.Comment = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PropertyLoadComment.ShouldBeEqualTo("BK DISMISSED");
			}

		}

		[TestFixture]
		public class When_asked_to_populate_HoldIndicator : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.HoldIndicator = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_empty__should_set_it_to_null()
			{
				var notification = Convert(x => x.HoldIndicator = " ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_Q__should_set_it_to_null()
			{
				var notification = Convert(x => x.HoldIndicator = " Q ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_D__should_set_it_to_null()
			{
				var notification = Convert(x => x.HoldIndicator = " D ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_S__should_set_it_to_null()
			{
				var notification = Convert(x => x.HoldIndicator = " S ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_Y__should_use_it()
			{
				var notification = Convert(x => x.HoldIndicator = " Y ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeEqualTo("Y");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_R__should_use_it()
			{
				var notification = Convert(x => x.HoldIndicator = " R ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeEqualTo("R");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_A__should_use_it()
			{
				var notification = Convert(x => x.HoldIndicator = " A ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeEqualTo("A");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_E__should_use_it()
			{
				var notification = Convert(x => x.HoldIndicator = " E ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeEqualTo("E");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_H__should_use_it()
			{
				var notification = Convert(x => x.HoldIndicator = " H ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeEqualTo("H");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_O__should_use_it()
			{
				var notification = Convert(x => x.HoldIndicator = " O ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeEqualTo("O");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_P__should_use_it()
			{
				var notification = Convert(x => x.HoldIndicator = " P ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.HoldIndicator.ShouldBeEqualTo("P");
			}
			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given_trimmed_value_is_not_empty_and_not_in_RAEHOPYQDS__should_set_it_to_Y()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					// ReSharper disable once StringLiteralTypo
					if ("RAEHOPYQDS".Contains(ch) || char.IsWhiteSpace(ch))
					{
						continue;
					}
					var notification = Convert(x => x.HoldIndicator = new string(new []{' ', ch, ' '}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.HoldIndicator.ShouldBeEqualTo("Y", "given: (char)"+c);
				}
			}
		}

		[TestFixture]
		public class When_asked_to_populate_TaxYear : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_empty()
			{
				var notification = Convert(x => x.TaxYear = null);
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.TaxYear.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_empty_and_report_an_error()
			{
				var notification = Convert(x => x.TaxYear = "");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.TaxYear.ShouldBeEqualTo("");
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.TaxYear = " 1996 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.TaxYear.ShouldBeEqualTo("1996");
			}
			[Test][Retry(2)]
			public void Given_value_contains_a_year_before_min__should_report_an_error()
			{
				var minYearMinusOne = (GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas -1).ToString();
				var notification = Convert(x => x.TaxYear = minYearMinusOne);
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.TaxYear.ShouldBeEqualTo(minYearMinusOne);
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_contains_more_than_4_digits__should_report_an_error()
			{
				var notification = Convert(x => x.TaxYear = "12899");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.TaxYear.ShouldBeEqualTo("12899");
			}
		}
		[TestFixture]
		public class When_asked_to_populate_DelinquencyDate : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_Feb_1_of_following_tax_year()
			{
				var notification = Convert(x => x.RollbackSupDate = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DelinquencyDate.ShouldBeEqualTo("02/01/2019");
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_Feb_1_of_following_tax_year()
			{
				var notification = Convert(x => x.RollbackSupDate = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DelinquencyDate.ShouldBeEqualTo("02/01/2019");
			}
			[Test][Retry(2)]
			public void Given_value_is_00000000__should_set_it_to_null()
			{
				var notification = Convert(x => x.RollbackSupDate = GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DelinquencyDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_year_value_is_less_than_min__should_set_it_to_null_and_set_an_Error()
			{
				var notification = Convert(x => x.RollbackSupDate = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas -1 + "1231");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.DelinquencyDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_year_value_is_greater_than_or_equal_to_min__should_use_the_value()
			{
				var notification = Convert(x => x.RollbackSupDate = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas+ "0102");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DelinquencyDate.ShouldBeEqualTo("01/02/"+GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas);
			}
			
			[Test][Retry(2)]
			public void Given_year_value_is_greater_than_current_year_plus_5__should_set_it_to_null_and_set_an_Error()
			{
				var notification = Convert(x => x.RollbackSupDate = $"{1 + 5 + DateTime.Now.Year}1231");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.DelinquencyDate.ShouldBeNull();
			}
			
			[Test][Retry(2)]
			public void Given_year_value_is_equal_to_current_year_plus_5__should_use_the_value()
			{
				var year = 5+DateTime.Now.Year;
				var notification = Convert(x => x.RollbackSupDate = $"{year}1231");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.DelinquencyDate.ShouldBeEqualTo("12/31/"+year);
			}
		}
		[TestFixture]
		public class When_asked_to_populate_OriginalTax : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.OriginalTax = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.OriginalTax.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_empty__should_use_it()
			{
				const decimal value = 121.25m;
				var notification = Convert(x => x.OriginalTax = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.OriginalTax.ShouldBeEqualTo(value);
			}
		}
		[TestFixture]
		public class When_asked_to_populate_BaseTax : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_0__should_set_it_to_0()
			{
				var notification = Convert(x => x.BaseTax = 0);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.BaseTax.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_value_is_not_zero__should_use_it()
			{
				const decimal value = 121.25m;
				var notification = Convert(x => x.BaseTax = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.BaseTax.ShouldBeEqualTo(value);
			}
		}
		[TestFixture]
		public class When_asked_to_populate_MaintenanceOperationsTax : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_0__should_set_it_to_0()
			{
				var notification = Convert(x => x.MaintenanceOperationsTax = 0);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MaintenanceOperationsTax.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.MaintenanceOperationsTax = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MaintenanceOperationsTax.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_zero__should_use_it()
			{
				const decimal value = 121.25m;
				var notification = Convert(x => x.MaintenanceOperationsTax = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.MaintenanceOperationsTax.ShouldBeEqualTo(value);
			}
		}
		[TestFixture]
		public class When_asked_to_populate_InterestSinkingTax : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_0__should_set_it_to_0()
			{
				var notification = Convert(x => x.InterestSinkingTax = 0);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.InterestSinkingTax.ShouldBeEqualTo(0);
			}
			
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.InterestSinkingTax = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.InterestSinkingTax.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_not_zero__should_use_it()
			{
				const decimal value = 121.25m;
				var notification = Convert(x => x.InterestSinkingTax = value);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.InterestSinkingTax.ShouldBeEqualTo(value);
			}
		}

		[TestFixture]
		public class When_asked_to_populate_CancelIndicator : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_N()
			{
				var notification = Convert(x => x.CancelIndicator = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.CancelIndicator.ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_empty__should_set_it_to_N()
			{
				var notification = Convert(x => x.CancelIndicator = "  ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.CancelIndicator.ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_Y__should_use_it()
			{
				var notification = Convert(x => x.CancelIndicator = " Y ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.CancelIndicator.ShouldBeEqualTo("Y");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_I__should_use_it()
			{
				var notification = Convert(x => x.CancelIndicator = " I ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.CancelIndicator.ShouldBeEqualTo("I");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_not_in_YI__should_set_it_to_N()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if ("YI".Contains(ch))
					{
						continue;
					}
					var notification = Convert(x => x.CancelIndicator = new string(new []{' ', ch, ' '}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.CancelIndicator.ShouldBeEqualTo("N", "given: (char)"+c);
				}
			}
		}
		[TestFixture]
		public class When_asked_to_populate_PaidIndicator : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_N()
			{
				var notification = Convert(x => x.PaidIndicator = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PaidIndicator.ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_empty__should_set_it_to_N()
			{
				var notification = Convert(x => x.PaidIndicator = "  ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PaidIndicator.ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_Y__should_use_it()
			{
				var notification = Convert(x => x.PaidIndicator = " Y ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PaidIndicator.ShouldBeEqualTo("Y");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_H__should_use_it()
			{
				var notification = Convert(x => x.PaidIndicator = " H ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PaidIndicator.ShouldBeEqualTo("H");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_Q__should_use_it()
			{
				var notification = Convert(x => x.PaidIndicator = " Q ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PaidIndicator.ShouldBeEqualTo("Q");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_N_and_trimmed_HoldIndicator_is_Q__should_set_it_to_Q()
			{
				var notification = Convert(x => x.PaidIndicator = " N ", x=>x.HoldIndicator = " Q ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PaidIndicator.ShouldBeEqualTo("Q");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_N_and_trimmed_HoldIndicator_is_not_Q__should_set_it_to_N()
			{
				var notification = Convert(x => x.PaidIndicator = " N ", x=>x.HoldIndicator = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.PaidIndicator.ShouldBeEqualTo("N");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_not_empty_and_not_in_YHQ__should_set_it_to_N()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if ("YHQ".Contains(ch))
					{
						continue;
					}
					var notification = Convert(x => x.PaidIndicator = new string(new []{' ', ch, ' '}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.PaidIndicator.ShouldBeEqualTo("N", "given: (char)"+c);
				}
			}
		}
		[TestFixture]
		public class When_asked_to_populate_RollbackIndicator : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_N()
			{
				var notification = Convert(x => x.RollbackSupIndicator = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.RollbackIndicator.ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_empty__should_set_it_to_N()
			{
				var notification = Convert(x => x.RollbackSupIndicator = "  ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.RollbackIndicator.ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Given_trimmed_value_is_S__should_use_it()
			{
				var notification = Convert(x => x.RollbackSupIndicator = " S ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.RollbackIndicator.ShouldBeEqualTo("S");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_T__should_use_it()
			{
				var notification = Convert(x => x.RollbackSupIndicator = " T ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.RollbackIndicator.ShouldBeEqualTo("T");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_not_empty_and_not_in_ST__should_set_it_to_N()
			{
				foreach (var c in Enumerable.Range(char.MinValue, char.MaxValue))
				{
					var ch = (char) c;
					if ("ST".Contains(ch))
					{
						continue;
					}
					var notification = Convert(x => x.RollbackSupIndicator = new string(new []{' ', ch, ' '}));
					notification.Item2.IsValid.ShouldBeTrue();
					notification.Item1.RollbackIndicator.ShouldBeEqualTo("N", "given: (char)"+c);
				}
			}
		}
		[TestFixture]
		public class When_asked_to_populate_JudgmentFromYear : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_more_than_4_characters__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = " 12345 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_less_than_4_characters__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = " 123 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_0000__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = " 0000 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_characters_and_is_not_0000__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.JudgmentFromYear = " 1996 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentFromYear.ShouldBeEqualTo("1996");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_characters_and_is_not_0000_and_is_not_all_digits__should_log_it_and_use_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = " 123A ");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid judgment from year");
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_digits_and_year_is_less_than_min__should_log_it_and_use_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = (GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas -1).ToString());
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid judgment from year");
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_digits_and_year_is_greater_than_current_year__should_log_it_and_use_null()
			{
				var notification = Convert(x => x.JudgmentFromYear = (1+DateTime.Now.Year).ToString());
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid judgment from year");
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_populate_JudgmentToYear : Base
		{
			[Test][Retry(2)]
			public void Given_value_is_null__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentToYear = null);
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentToYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_value_is_empty__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentToYear = "");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentToYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_more_than_4_characters__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentToYear = " 12345 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentToYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_less_than_4_characters__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentToYear = " 123 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentToYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_is_0000__should_set_it_to_null()
			{
				var notification = Convert(x => x.JudgmentToYear = " 0000 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentToYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_characters_and_is_not_0000__should_use_the_trimmed_value()
			{
				var notification = Convert(x => x.JudgmentToYear = " 1996 ");
				notification.Item2.IsValid.ShouldBeTrue();
				notification.Item1.JudgmentToYear.ShouldBeEqualTo("1996");
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_characters_and_is_not_0000_and_is_not_all_digits__should_log_it_and_use_null()
			{
				var notification = Convert(x => x.JudgmentToYear = " 123A ");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid judgment to year");
				notification.Item1.JudgmentToYear.ShouldBeNull();
			}
			
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_digits_and_year_is_less_than_min__should_log_it_and_use_null()
			{
				var notification = Convert(x => x.JudgmentToYear = (GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas -1).ToString());
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid judgment to year");
				notification.Item1.JudgmentFromYear.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_trimmed_value_has_exactly_4_digits_and_year_is_greater_than_current_year__should_log_it_and_use_null()
			{
				var notification = Convert(x => x.JudgmentToYear = (1+DateTime.Now.Year).ToString());
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid judgment to year");
				notification.Item1.JudgmentToYear.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_populate_PayoutDate : Base
		{
			[Test][Retry(2)]
			public void Given_PayoutYear_is_null_and_PayOutMonth_is_valid_and_PayoutDay_is_valid__should_set_it_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = null, x => x.PayoutMonth = "2", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.PayoutDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_trimmed_PayoutYear_is_empty_and_PayOutMonth_is_valid_and_PayoutDay_is_valid__should_set_it_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = "", x => x.PayoutMonth = "2", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.PayoutDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PayoutYear_is_not_digits_and_PayOutMonth_is_valid_and_PayoutDay_is_valid__should_set_it_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = "abc", x => x.PayoutMonth = "2", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout year");
				notification.Item1.PayoutDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PayoutYear_is_less_than_min_tax_year_and_PayOutMonth_is_valid_and_PayoutDay_is_valid__should_set_it_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = (GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas-1).ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout year");
				notification.Item1.PayoutDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PayoutYear_is_0_and_PayOutMonth_is_valid_and_PayoutDay_is_valid__should_set_it_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = "0000", x => x.PayoutMonth = "2", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout year");
				notification.Item1.PayoutDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PayoutYear_is_greater_than_current_year_and_PayOutMonth_is_valid_and_PayoutDay_is_valid__should_set_it_to_null_and_report_it()
			{
				var year = DateTime.Now.Year + 1;
				var notification = Convert(x => x.PayoutYear = year.ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Warnings.ShouldContain("Invalid future payout year");
				notification.Item1.PayoutDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_PayOutMonth_is_null_and_PayoutDay_is_valid__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = null, x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_PayOutMonth_is_empty_and_PayoutDay_is_valid__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_PayOutMonth_is_not_digits_and_PayoutDay_is_valid__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "a", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout month");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_less_than_0_and_PayoutDay_is_valid__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "-1", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout month");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_0_and_PayoutDay_is_valid__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "0", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout month = 0");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_greater_than_12_and_PayoutDay_is_valid__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "13", x => x.PayoutDay = "1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout month");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_valid_and_PayoutDay_is_null__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = null);
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_valid_and_PayoutDay_is_empty__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = "");
				notification.Item2.IsValid.ShouldBeFalse();
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_valid_and_PayoutDay_is_not_digits__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = "a");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout day");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_valid_and_PayoutDay_is_less_than_0__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = "-1");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout day");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_valid_and_PayoutDay_is_0__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = "0");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout day");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_PayoutYear_is_valid_and_trimmed_PayOutMonth_is_valid_and_PayoutDay_is_greater_than_31__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "2", x => x.PayoutDay = "32");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout day");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_combined_date_is_invalid_due_to_number_of_days_in_month__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = GetDataloadTaxRecordsFromMapoutFile.YearPropertyTaxIntroducedInTexas.ToString(), x => x.PayoutMonth = "4", x => x.PayoutDay = "31");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout date");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_combined_date_is_invalid_due_to_leap_day_in_non_leap_year__should_set_the_value_to_null_and_report_it()
			{
				var notification = Convert(x => x.PayoutYear = "2017", x => x.PayoutMonth = "2", x => x.PayoutDay = "29");
				notification.Item2.IsValid.ShouldBeFalse();
                notification.Item2.Errors.ShouldContain("Invalid payout date");
				notification.Item1.PayoutDate.ShouldBeNull();
			}
		}
	}
}