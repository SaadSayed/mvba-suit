using System;
using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Tests.Core.Common
{
	[Category("InMemory")]
	public class UtilityTests
	{
		[TestFixture]
		public class When_asked_to_AddFormatting
		{
			[Test][Retry(2)]
			public void AddFormattingAtTheEnd()
			{
				var accountNumber = "289000086001402M355466";
				var mask = "99-999-9999";
				var expectedString = "289000086001402-M35-5466";
                Assert.That(Utility.AddFormatting(accountNumber, mask, true), Is.EqualTo(expectedString));

				accountNumber = "289000086";
				mask = "99-999-9999";
				expectedString = "28-900-0086";
                Assert.That(Utility.AddFormatting(accountNumber, mask, true), Is.EqualTo(expectedString));

				accountNumber = "28986";
				mask = "99-999-9999";
				expectedString = "28-986";
                Assert.That(Utility.AddFormatting(accountNumber, mask, true), Is.EqualTo(expectedString));
			}

			[Test][Retry(2)]
			public void TestAddFormatting()
			{
				const string accountNumber = "289000086001402M355466";
				const string mask = "99999-99-999-999999";
				const string expectedString = "28900-00-860-01402M355466";

                Assert.That(Utility.AddFormatting(accountNumber, mask), Is.EqualTo(expectedString));
			}

			[Test][Retry(2)]
			public void TestAddFormattingFirstIndexAsMask()
			{
				const string accountNumber = "289000086001402M355466";
				const string mask = "-99999-99-999-999999";
				const string expectedString = "-28900-00-860-01402M355466";

                Assert.That(Utility.AddFormatting(accountNumber, mask), Is.EqualTo(expectedString));
			}

			[Test][Retry(2)]
			public void TestAddFormattingForInvalidMask()
			{
				const string accountNumber = "289000086001402M355466";
				const string mask = "YYY-ZZZ-XXX";
                Assert.That(Utility.AddFormatting(accountNumber, mask), Is.EqualTo(accountNumber));
			}

			[Test][Retry(2)]
			public void TestAddFormattingForNullInput()
			{
				const string accountNumber = null;
				const string mask = "99999-99-999-999999";
                // ReSharper disable once ExpressionIsAlwaysNull
                Assert.That(Utility.AddFormatting(accountNumber, mask), Is.Null);
            }

			[Test][Retry(2)]
			public void TestAddFormattingForNullMask()
			{
				const string accountNumber = "289000086001402M355466";
				const string mask = null;
                Assert.That(Utility.AddFormatting(accountNumber, mask), Is.EqualTo(accountNumber));
			}
		}

		[TestFixture]
		public class When_asked_to_AddToLegalDescription
		{
			[Test][Retry(2)]
			public void Given_acres_end_with__DOT__followed_by_value_other_than_0__should_preserve_the_fractional_amount()
			{
				const string value = "1.250";
				var result = Utility.AddToLegalDescription("Bob", value, null, null, null, null, null, null, null, null, null);
				result.ShouldBeEqualTo("Bob, 1.250 AC");
			}

			[Test][Retry(2)]
			public void Given_acres_end_with__DOT_0__should_remove_the_DOT_0()
			{
				const string value = "1.0";
				var result = Utility.AddToLegalDescription("Bob", value, null, null, null, null, null, null, null, null, null);
				result.ShouldBeEqualTo("Bob, 1 AC");
			}

			[Test][Retry(2)]
			public void Given_decimal_interest__0__should_ignore_it()
			{
				const string value = "0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, null, value, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_decimal_interest__0_DOT_0__should_ignore_it()
			{
				const string value = "0.0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, null, value, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_decimal_interest__0_DOT_00__should_ignore_it()
			{
				const string value = "0.00";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, null, value, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_decimal_interest__1_DOT_0__should_use_it()
			{
				const string value = "1.0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, null, value, null, null);
				result.ShouldBeEqualTo("1.0, Bob");
			}

			[Test][Retry(2)]
			public void Given_mineral_interest__0__should_ignore_it()
			{
				const string value = "0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, value, null, null, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_mineral_interest__0_DOT_0__should_ignore_it()
			{
				const string value = "0.0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, value, null, null, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_mineral_interest__0_DOT_00__should_ignore_it()
			{
				const string value = "0.00";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, value, null, null, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_mineral_interest__1_DOT_0__should_use_it()
			{
				const string value = "1.0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, value, null, null, null, null);
				result.ShouldBeEqualTo("1.0, Bob");
			}

			[Test][Retry(2)]
			public void Given_type_interest__0__should_ignore_it()
			{
				const string value = "0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, value, null, null, null);
				result.ShouldBeEqualTo("Bob");
			}


			[Test][Retry(2)]
			public void Given_type_interest__0_DOT_0__should_ignore_it()
			{
				const string value = "0.0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, value, null, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_type_interest__0_DOT_00__should_ignore_it()
			{
				const string value = "0.00";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, value, null, null, null);
				result.ShouldBeEqualTo("Bob");
			}

			[Test][Retry(2)]
			public void Given_type_interest__1_DOT_0__should_use_it()
			{
				const string value = "1.0";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, value, null, null, null);
				result.ShouldBeEqualTo("1.0, Bob");
			}

			[Test][Retry(2)]
			public void Given_type_interest__WI__should_use_it()
			{
				const string value = "WI";
				var result = Utility.AddToLegalDescription("Bob", null, null, null, null, null, null, value, null, null, null);
				result.ShouldBeEqualTo("WI, Bob");
			}
		}


		[TestFixture]
		public class When_asked_to_BuildStringFromList
		{
			[Test][Retry(2)]
			public void BuildStringFromListWithNoItems()
			{
				List<string> list = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				Assert.That(Utility.BuildStringFromList(list, ", ", " and "), Is.Null);
				list = new List<string>();
				Assert.That(Utility.BuildStringFromList(list, ", ", " and "), Is.Null);
			}

			[Test][Retry(2)]
			public void BuildStringFromListWithOneItem()
			{
				var list = new List<string>
				{
					"one"
				};
				var actual = Utility.BuildStringFromList(list, ", ", " and ");
                Assert.That(actual, Is.EqualTo("one"));
            }

			[Test][Retry(2)]
			public void BuildStringFromListWithThreeItems()
			{
				var list = new List<string>
				{
					"one",
					"two",
					"three"
				};
				var actual = Utility.BuildStringFromList(list, ", ", " and ");
                Assert.That(actual, Is.EqualTo("one, two and three"));
            }

			[Test][Retry(2)]
			public void BuildStringFromListWithTwoItems()
			{
				var list = new List<string>
				{
					"one",
					"two"
				};
				var actual = Utility.BuildStringFromList(list, ", ", " and ");
                Assert.That(actual, Is.EqualTo("one and two"));
            }
		}


		[TestFixture]
		public class When_asked_to_FormatCityStateZip
		{
			[Test][Retry(2)]
			public void FormatCityStateZipTest()
			{
				const string city = "Round Rock";
				var state = SystemDefaults.DefaultStateCode;
				const string zipCode = "78664";
				const string zipPlus = "1234";

				var actualString = Utility.FormatCityStateZip(city, state, zipCode, zipPlus);
                Assert.That(actualString, Is.EqualTo("Round Rock, TX 78664-1234"));
            }
		}

		[TestFixture]
		public class When_asked_to_FormatLegalDescription
		{
			[Test][Retry(2)]
			public void TestFormatLegalDescription()
			{
				const string legalDescription = "LEASE EQUIPMENT IN WILLIAMSON CO & RFM";
				var legalDescriptionArray =
					Utility.FormatLegalDescription(legalDescription, "", "", "", "", "", "", "", "", "", "");
				var expectedString = "LEASE EQUIPMENT IN WILLIAMSON CO &";
                Assert.That(legalDescriptionArray[0], Is.EqualTo(expectedString));
				expectedString = " RFM";
                Assert.That(legalDescriptionArray[1], Is.EqualTo(expectedString));
                Assert.That(legalDescriptionArray[2], Is.EqualTo(""));
                Assert.That(legalDescriptionArray[3], Is.EqualTo(""));
			}

			[Test][Retry(2)]
			public void TestFormatLegalDescriptionWithNull()
			{
				var expectedLegalDescriptionArray = new[] {"", "", "", ""};
				string legalDescription = null;
				var actualLegalDescriptionArray =
					// ReSharper disable once ExpressionIsAlwaysNull
					Utility.FormatLegalDescription(legalDescription, "", "", "", "", "", "", "", "", "", "");
				Assert.That(actualLegalDescriptionArray, Is.EqualTo(expectedLegalDescriptionArray), "Testing With Null Description");
				legalDescription = "";
				actualLegalDescriptionArray =
					Utility.FormatLegalDescription(legalDescription, "", "", "", "", "", "", "", "", "", "");
                Assert.That(actualLegalDescriptionArray, Is.EqualTo(expectedLegalDescriptionArray), "Testing With Empty Description");
			}

			[Test][Retry(2)]
			public void TestFormatLegalDescriptionWithRandomValues()
			{
				var acres = Utility.GetRandomString(10);
				var lot = Utility.GetRandomString(10);
				var block = Utility.GetRandomString(10);
				var tract = Utility.GetRandomString(10);
				var addition = Utility.GetRandomString(10);
				var mineralInterest = Utility.GetRandomString(10);
				var typeInterest = Utility.GetRandomString(10);
				var decimalInterest = Utility.GetRandomString(10);
				var leaseType = Utility.GetRandomString(10);
				var mineralLeaseNumber = Utility.GetRandomString(10);

				var legalDescription = Utility.GetRandomString(50);
				var legalDescriptionArray = Utility.FormatLegalDescription(
					legalDescription, acres, lot, block, tract,
					addition, mineralInterest, typeInterest, decimalInterest, leaseType, mineralLeaseNumber);
				Assert.That(legalDescriptionArray[0], Is.Not.Null);
				Assert.That(legalDescriptionArray[1], Is.Not.Null);
				Assert.That(legalDescriptionArray[2], Is.Not.Null);
				Assert.That(legalDescriptionArray[3], Is.Not.Null);
			}
		}

		[TestFixture]
		public class When_asked_to_GetClientCode
		{
			[Test][Retry(2)]
			public void TestGetClientCodeExpectingArgumentNullExceptionForNullClientName()
			{
// ReSharper disable AssignNullToNotNullAttribute
				Assert.Throws<ArgumentNullException>(() => Utility.GetClientCode(null));
// ReSharper restore AssignNullToNotNullAttribute
			}
		}

		[TestFixture]
		public class When_asked_to_GetDaySuffix
		{
			[Test][Retry(2)]
			public void TestGetDaySuffixExpectingArgumentOutOfRangeExceptionGreaterRange()
			{
				const int testDay = 32;
				Assert.Throws<ArgumentOutOfRangeException>(() => Utility.GetDaySuffix(testDay));
			}


			[Test][Retry(2)]
			public void TestGetDaySuffixExpectingArgumentOutOfRangeExceptionLessRange()
			{
				const int testDay = 0;
				Assert.Throws<ArgumentOutOfRangeException>(() => Utility.GetDaySuffix(testDay));
			}

			[Test][Retry(2)]
			public void TestGetDaySuffixExpectingND()
			{
				var testDay = 2;
				Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("nd"), "Expecting nd suffix for day = 2");
				testDay = 22;
				Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("nd"), "Expecting nd suffix for day = 22");
			}

			[Test][Retry(2)]
			public void TestGetDaySuffixExpectingRD()
			{
				var testDay = 3;
                Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("rd"), "Expecting rd suffix for day = 3");
				testDay = 23;
                Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("rd"), "Expecting rd suffix for day = 23");
			}

			[Test][Retry(2)]
			public void TestGetDaySuffixExpectingST()
			{
				var testDay = 1;
                Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("st"), "Expecting st suffix for day = 1");
				testDay = 21;
                Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("st"), "Expecting st suffix for day = 21");
				testDay = 31;
                Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("st"), "Expecting st suffix for day = 31");
			}

			[Test][Retry(2)]
			public void TestGetDaySuffixExpectingTH()
			{
				const int testDay = 4;
                Assert.That(Utility.GetDaySuffix(testDay), Is.EqualTo("th"), "Expecting th suffix for day = 4");
			}
		}


		[TestFixture]
		public class When_asked_to_GetDisplayText
		{
			[Test][Retry(2)]
			public void GetDisplayTextWithEmptyList()
			{
				const List<string> list = null;
				var actual = Utility.GetDisplayText(list, "<br />");
				Assert.That(actual, Is.Null);
			}

			[Test][Retry(2)]
			public void GetDisplayTextWithListOfThreeItems()
			{
				var list = new List<string>
				{
					"one",
					"two",
					"three"
				};
				var actual = Utility.GetDisplayText(list, "<br />");
				actual.ShouldNotBeNull();
//// ReSharper disable PossibleNullReferenceException
				Assert.That(actual.Contains("<br />"), Is.True);
//// ReSharper restore PossibleNullReferenceException
				Assert.That(actual, Is.EqualTo("one<br />two<br />three<br />"));

				actual = Utility.GetDisplayText(list, System.Environment.NewLine);
//// ReSharper disable PossibleNullReferenceException
				Assert.That(actual.Contains(System.Environment.NewLine), Is.True);
//// ReSharper restore PossibleNullReferenceException
			}

			[Test][Retry(2)]
			public void GetDisplayTextWithNullList()
			{
				var list = new List<string>();
				var actual = Utility.GetDisplayText(list, "<br />");
				Assert.That(actual, Is.Empty);
			}
		}

		[TestFixture]
		public class When_asked_to_GetFormattedComments
		{
			[Test][Retry(2)]
			public void TestGetFormattedComments()
			{
				var newLine = System.Environment.NewLine;
				const string nbsp = "<br>";
				var comments = "This is comments " + newLine + " Text";
				Assert.That(comments.IndexOf(newLine, StringComparison.CurrentCulture) > 0, Is.True);
				Assert.That(comments.IndexOf(nbsp, StringComparison.CurrentCulture) < 0, Is.True);
				comments = Utility.GetFormattedComments(comments);
				// ReSharper disable once PossibleNullReferenceException
				Assert.That(comments.IndexOf(newLine, StringComparison.CurrentCulture) < 0, Is.True);
				Assert.That(comments.IndexOf(nbsp, StringComparison.CurrentCulture) > 0, Is.True);
			}

			[Test][Retry(2)]
			public void TestGetFormattedCommentsExpectNull()
			{
				Assert.That(Utility.GetFormattedComments(null), Is.Null);
			}
		}

		[TestFixture]
		public class When_asked_to_GetFormattedName
		{
			[Test][Retry(2)]
			public void TestGetFormattedName()
			{
				const string courtesyTitle = "Dr.";
				const string firstName = "Phil";
				const string middleName = "M.";
				const string lastName = "Jackson";
				const string nameSuffix = "III";

				const string expectedValue = "Dr. Phil M. Jackson III";
				Assert.That(Utility.GetFormattedName(courtesyTitle, firstName, middleName, lastName, nameSuffix), Is.EqualTo(expectedValue));
			}
		}

		[TestFixture]
		public class When_asked_to_GetFormattedPhone
		{
			[Test][Retry(2)]
			public void TestGetFormattedPhone()
			{
				var areaCode = "512";
				var number = "5555555";
				const string extension = "123";
				var expectedValue = "(512) 555-5555 Ext:123";
				Assert.That(Utility.GetFormattedPhone(areaCode, number, extension), Is.EqualTo(expectedValue));

				areaCode = "512";
				number = "5555555";
				expectedValue = "(512) 555-5555";
				Assert.That(Utility.GetFormattedPhone(areaCode, number, null), Is.EqualTo(expectedValue), "Testing with Null Extension");

				areaCode = null;
				number = "5555555";
				// ReSharper disable once ExpressionIsAlwaysNull
				Assert.That(Utility.GetFormattedPhone(areaCode, number, null), Is.Empty, "Testing with Null AreaCode");

				areaCode = "  ";
				number = "5555555";
				Assert.That(Utility.GetFormattedPhone(areaCode, number, null), Is.Empty, "Testing with Empty AreaCode");

				areaCode = "512";
				number = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				Assert.That(Utility.GetFormattedPhone(areaCode, number, null), Is.EqualTo(areaCode), "Testing with Null Number");
				areaCode = "512";
				number = "";
				Assert.That(Utility.GetFormattedPhone(areaCode, number, null), Is.EqualTo(areaCode), "Testing with Empty Number");
			}
		}

		[TestFixture]
		public class When_asked_to_GetFormattedSignDate
		{
			[Test][Retry(2)]
			public void TestGetFormattedSignDateGreater()
			{
				var signDate = new DateTime(2006, 3, 23);
				var actualString = Utility.GetFormattedSignDate(signDate);
				const string expectedString = "23rd day of March, 2006";
				Assert.That(actualString, Is.EqualTo(expectedString));
			}

			[Test][Retry(2)]
			public void TestGetFormattedSignDateLessThanDefault()
			{
				var signDate = new DateTime(1901, 1, 1);
				var actualString = Utility.GetFormattedSignDate(signDate);
				var currentYear = DateTime.Now.Year;
				var expectedString = "________ day of __________________ " + currentYear;
                Assert.That(actualString, Is.EqualTo(expectedString));
            }
		}

		[TestFixture]
		public class When_asked_to_GetOutputFileName
		{
			[Test][Retry(2)]
			public void TestGetOutputFileName()
			{
				var clientName = "L246 Williamson County";
				const string fileName = "Stat.doc";
				Assert.That(Utility.GetOutputFileName(clientName, fileName), Is.Not.Null);

				clientName = "L246";
				Assert.That(Utility.GetOutputFileName(clientName, fileName), Is.Not.Null);

				Assert.That(Utility.GetOutputFileName(clientName, fileName, false), Is.Not.Null);

				Assert.That(Utility.GetOutputFileName("TestDir", clientName, fileName), Is.Not.Null);
			}

			[Test][Retry(2)]
			public void TestGetOutputFileNameExpectingArgumentNullExceptionForEmptyClientName()
			{
				Assert.Throws<ArgumentNullException>(() => Utility.GetOutputFileName("", "Stat.doc"));
			}

			[Test][Retry(2)]
			public void TestGetOutputFileNameExpectingArgumentNullExceptionForEmptyFileName()
			{
				Assert.Throws<ArgumentNullException>(() => Utility.GetOutputFileName("L246", ""));
			}

			[Test][Retry(2)]
			public void TestGetOutputFileNameExpectingArgumentNullExceptionForNullFileName()
			{
				Assert.Throws<ArgumentNullException>(() => Utility.GetOutputFileName("L246", ""));
			}
		}

		[TestFixture]
		public class When_asked_to_GetRandomString
		{
			[Test][Retry(2)]
			public void TestGetRandomString()
			{
				var randomString = Utility.GetRandomString(10);
				Assert.That(randomString, Is.Not.Null);
				Assert.That(randomString.Length, Is.EqualTo(10));
			}

			[Test][Retry(2)]
			public void TestGetRandomStringWithCase()
			{
				var randomString = Utility.GetRandomString(10, true);
				Assert.That(randomString, Is.Not.Null);
				Assert.That(randomString.Length, Is.EqualTo(10));

				randomString = Utility.GetRandomString(10, false);
				Assert.That(randomString, Is.Not.Null);
				Assert.That(randomString.Length, Is.EqualTo(10));
			}
		}

		[TestFixture]
		public class When_asked_to_StripFormatting
		{
			[Test][Retry(2)]
			public void StripFormattingTest()
			{
				const string accountNumber = "2-89-0000-2501-10-02M408383";
				const string expectedValue = "289000025011002M408383";
				Assert.That(Utility.StripFormatting(accountNumber), Is.EqualTo(expectedValue));
			}

			[Test][Retry(2)]
			public void TestStripFormatting()
			{
				const string accountNumber = "28900-00-860-01402M355466";
				const string expectedString = "289000086001402M355466";
				Assert.That(Utility.StripFormatting(accountNumber), Is.EqualTo(expectedString));
			}

			[Test][Retry(2)]
			public void TestStripFormattingForNullInput()
			{
				Assert.That(Utility.StripFormatting(null), Is.Null);
			}
		}

		[TestFixture]
		public class When_asked_to_ValidateFormatting
		{
			[Test][Retry(2)]
			public void TestValidateFormatting()
			{
				const string mask = "X9999-99-999-999999";
				var input = "M000123387221284";
				input = Utility.AddFormatting(input, mask);
				Assert.That(Utility.ValidateFormatting(input, mask), Is.True);
			}

			[Test][Retry(2)]
			public void TestValidateFormattingExpectingArgumentNullExceptionForEmptyInput()
			{
				Assert.Throws<ArgumentNullException>(() => Utility.ValidateFormatting("", "99999-99-999-999999"));
			}

			[Test][Retry(2)]
			public void TestValidateFormattingExpectingArgumentNullExceptionForEmptyMask()
			{
				Assert.Throws<ArgumentNullException>(() => Utility.ValidateFormatting("289000086001402M355466", ""));
			}

			[Test][Retry(2)]
			public void TestValidateFormattingExpectingArgumentNullExceptionForNullInput()
			{
// ReSharper disable AssignNullToNotNullAttribute
				Assert.Throws<ArgumentNullException>(() => Utility.ValidateFormatting(null, "99999-99-999-999999"));
// ReSharper restore AssignNullToNotNullAttribute
			}

			[Test][Retry(2)]
			public void TestValidateFormattingExpectingArgumentNullExceptionForNullMask()
			{
// ReSharper disable AssignNullToNotNullAttribute
				Assert.Throws<ArgumentNullException>(() => Utility.ValidateFormatting("289000086001402M355466", null));
// ReSharper restore AssignNullToNotNullAttribute
			}

			[Test][Retry(2)]
			public void TestValidateFormattingExpectingArgumentOutOfRangeExceptionForInvalidMask()
			{
				Assert.Throws<ArgumentOutOfRangeException>(
					() => Utility.ValidateFormatting("289000086001402M355466", "YYY-ZZZ-XXX"));
			}
		}

		[TestFixture]
		public class When_asked_to_ValidateMask
		{
			[Test][Retry(2)]
			public void TestValidateMask()
			{
				Assert.That(Utility.ValidateMask(null), Is.True);
				Assert.That(Utility.ValidateMask(""), Is.True);
				Assert.That(Utility.ValidateMask("999-99-999-999999"), Is.True, "Expecting true for 999-99-999-999999");
				Assert.That(Utility.ValidateMask("XXX-XXX-XXXXX"), Is.True, "Expecting true for XXX-XXX-XXXXX");
				Assert.That(Utility.ValidateMask("AAAAA-AAAAA-AAA-AAAAAA9"), Is.True, "Expecting true for AAAAA-AAAAA-AAA-AAAAAA9");
				Assert.That(Utility.ValidateMask("X9999-A99-999999"), Is.True, "Expecting true for X9999-A99-999999");
				Assert.That(Utility.ValidateMask("###-###-#####"), Is.True, "Expecting true for ###-###-#####");
				Assert.That(Utility.ValidateMask("aaa-aaa-aaaa"), Is.True, "Expecting true for aaa-aaa-aaaa");
				Assert.That(Utility.ValidateMask("0000-0000-000000"), Is.False, "Expecting false for 0000-0000-000000");
			}
		}
	}
}