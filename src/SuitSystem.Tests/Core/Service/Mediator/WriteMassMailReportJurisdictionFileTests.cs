using System;
using System.Diagnostics;
using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[UsedImplicitly]
	public class WriteMassMailReportJurisdictionFileTests
	{
		[TestFixture]
		public class File_creation_tests : IntegrationTestBase
		{
            [CanBeNull]
			private Tuple<string, Notification> _result;

			protected override void After_each_test()
			{
				if (!(_result?.Item1 is null))
				{
					File.Delete(_result.Item1);
				}
				base.After_each_test();
			}

			[Test][Retry(2)]
			public void Should_create_the_file_in_the_given_output_directory()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var fileNameDateTime = new DateTime(2017, 11, 21);
				var outputDirectory = mediator.Send(new GetTempPath.Request()).Result;
				_result = mediator.Send(new WriteMassMailReportCsgJurisdictionFile.Request(
					fileNameDateTime,
					jurisdiction,
					outputDirectory,
					workOrder)).Result;
                Debug.Assert(_result != null, nameof(_result) + " != null");
                _result.Item1.ShouldStartWith(outputDirectory);
			}

			[Test][Retry(2)]
			public void Should_return_the_path_of_the_file_that_was_created()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var fileNameDateTime = new DateTime(2017, 11, 21);
				var outputDirectory = mediator.Send(new GetTempPath.Request()).Result;
				_result = mediator.Send(new WriteMassMailReportCsgJurisdictionFile.Request(
					fileNameDateTime,
					jurisdiction,
					outputDirectory,
					workOrder)).Result;
				_result.ShouldNotBeNull();
			}
		}

		[TestFixture]
		public class MassMailReportJurisdictionFileColumnTests
		{
			[Test][Retry(2)]
			public void Given_AddressInfo_is_requested_and_MailingAddress_CareOf_is_non_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction
				{
					MailingAddress = new Address
					{
						CareOf = "Bob"
					}
				};
				var workOrder = new RavenWorkOrder();
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.AddressInfo.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(jurisdiction.MailingAddress.CareOf);
			}

			[Test][Retry(2)]
			public void Given_AddressInfo_is_requested_and_MailingAddress_CareOf_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction
				{
					MailingAddress = new Address
					{
						CareOf = null
					}
				};
				var workOrder = new RavenWorkOrder();
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.AddressInfo.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_AddressInfo_is_requested_and_MailingAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction
				{
					MailingAddress = null
				};
				var workOrder = new RavenWorkOrder();
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.AddressInfo.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_BranchCity_is_requested_and_LetterHeadAddress_City_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = new RavenUsAddress
					{
						City = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchCity.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.LetterHeadAddress.City);
			}

			[Test][Retry(2)]
			public void Given_BranchCity_is_requested_and_LetterHeadAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchCity.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_BranchState_is_requested_and_LetterHeadAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchState.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_BranchState_is_requested_and_LetterHeadAddress_State_is_not_null__should_return_the_value_uppercased()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = new RavenUsAddress
                    {
						State = State.Alabama
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchState.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.LetterHeadAddress.State.StateCode.ToUpper());
			}

			[Test][Retry(2)]
			public void Given_BranchState_is_requested_and_LetterHeadAddress_State_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = new RavenUsAddress
                    {
						State = null
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchState.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_BranchStreet_is_requested_and_LetterHeadAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchStreet.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_BranchStreet_is_requested_and_LetterHeadAddress_Street_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = new RavenUsAddress
                    {
						Street = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchStreet.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.LetterHeadAddress.Street);
			}

			[Test][Retry(2)]
			public void Given_BranchZipCode_is_requested_and_LetterHeadAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchZipCode.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_BranchZipCode_is_requested_and_LetterHeadAddress_ZipCode_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = new RavenUsAddress
                    {
						ZipCode = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchZipCode.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.LetterHeadAddress.ZipCode);
			}

			[Test][Retry(2)]
			public void Given_BranchZipPlus_is_requested_and_LetterHeadAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchZipPlus.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_BranchZipPlus_is_requested_and_LetterHeadAddress_ZipPlus_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterHeadAddress = new RavenUsAddress
                    {
						ZipPlus = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.BranchZipPlus.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.LetterHeadAddress.ZipPlus);
			}

			[Test][Retry(2)]
			public void Given_CheckDigit_is_requested_and_CheckDigit_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					CheckDigit = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.CheckDigit.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.CheckDigit);
			}

			[Test][Retry(2)]
			public void Given_CheckDigit_is_requested_and_CheckDigit_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					CheckDigit = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.CheckDigit.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_City_is_requested_and_ReturnAddress_City_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						City = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.City.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.ReturnAddress.City);
			}

			[Test][Retry(2)]
			public void Given_City_is_requested_and_ReturnAddress_City_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						City = null
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.City.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_City_is_requested_and_ReturnAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.City.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_CreditCardStatement_is_requested_and_CreditCardStatement_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					CreditCardStatement = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.CreditCardStatement.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.CreditCardStatement);
			}

			[Test][Retry(2)]
			public void Given_CreditCardStatement_is_requested_and_CreditCardStatement_contains_one_or_more_newlines__should_replace_the_newlines_with_one_space()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					CreditCardStatement = "\ra\r\nb\n"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.CreditCardStatement.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("a b");
            }

            [Test][Retry(2)]
            public void Given_CreditCardStatement_is_requested_and_CreditCardStatement_is_null__should_return_null()
            {
                var jurisdiction = new Jurisdiction();
                var workOrder = new RavenWorkOrder
                {
                    CreditCardStatement = null
                };
                var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.CreditCardStatement.GetValue(jurisdiction, workOrder);
                result.ShouldBeNull();
            }

            [Test][Retry(2)]
			public void Given_DeliveryPoint_is_requested_and_DeliveryPoint_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					DeliveryPoint = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.DeliveryPoint.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.DeliveryPoint);
			}

			[Test][Retry(2)]
			public void Given_DeliveryPoint_is_requested_and_DeliveryPoint_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					DeliveryPoint = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.DeliveryPoint.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_JurisdictionCode_is_requested__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction
				{
					JurisdictionCode = "ABC"
				};
				var workOrder = new RavenWorkOrder();
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.JurisdictionCode.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(jurisdiction.JurisdictionCode);
			}

			[Test][Retry(2)]
			public void Given_LetterName_is_requested_and_LetterName_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterName = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.LetterName.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.LetterName);
			}

			[Test][Retry(2)]
			public void Given_LetterName_is_requested_and_LetterName_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterName = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.LetterName.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Name_is_requested__should_return_the_Jurisdiction_contract_long_name()
			{
				var jurisdiction = new Jurisdiction
				{
					ContractLongName = "ABC"
				};
				var workOrder = new RavenWorkOrder();
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.Name.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(jurisdiction.ContractLongName);
			}

			[Test][Retry(2)]
			public void Given_PayInPersonStatement_is_requested_and_PayInPersonStatement_contains_one_or_more_newlines__should_replace_the_newlines_with_one_space()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					PayInPersonStatement = "\ra\r\nb\n"
                };
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.PayInPersonStatement.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("a b");
			}

			[Test][Retry(2)]
			public void Given_PayInPersonStatement_is_requested_and_PayInPersonStatement_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					PayInPersonStatement = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.PayInPersonStatement.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.PayInPersonStatement);
			}

			[Test][Retry(2)]
			public void Given_PayInPersonStatement_is_requested_and_PayInPersonStatement_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					PayInPersonStatement = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.PayInPersonStatement.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PayName_is_requested_and_PayName_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					PayName = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.PayName.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.PayName);
			}

			[Test][Retry(2)]
			public void Given_PayName_is_requested_and_PayName_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					PayName = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.PayName.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Phone_is_requested_and_LetterPhone_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterPhone = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.Phone.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.LetterPhone);
			}

			[Test][Retry(2)]
			public void Given_Phone_is_requested_and_LetterPhone_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					LetterPhone = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.Phone.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_SpecialStatement1_is_requested_and_SpecialParagraph1_contains_one_or_more_newlines__should_replace_the_newlines_with_one_space()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					SpecialParagraph1 = "\ra\r\nb\n"
                };
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.SpecialParagraph1.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("a b");
			}

			[Test][Retry(2)]
			public void Given_SpecialStatement1_is_requested_and_SpecialParagraph1_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					SpecialParagraph1 = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.SpecialParagraph1.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.SpecialParagraph1);
			}

			[Test][Retry(2)]
			public void Given_SpecialStatement1_is_requested_and_SpecialParagraph1_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					SpecialParagraph1 = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.SpecialParagraph1.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_SpecialStatement2_is_requested_and_SpecialParagraph2_contains_one_or_more_newlines__should_replace_the_newlines_with_one_space()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					SpecialParagraph2 = "\ra\r\nb\n"
                };
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.SpecialParagraph2.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("a b");
			}

			[Test][Retry(2)]
			public void Given_SpecialStatement2_is_requested_and_SpecialParagraph2_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					SpecialParagraph2 = "Bob"
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.SpecialParagraph2.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo(workOrder.SpecialParagraph2);
			}

			[Test][Retry(2)]
			public void Given_SpecialStatement2_is_requested_and_SpecialParagraph2_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					SpecialParagraph2 = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.SpecialParagraph2.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_State_is_requested_and_ReturnAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.State.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_State_is_requested_and_ReturnAddress_State_is_not_null__should_return_the_value_uppercased()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						State = State.Georgia
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.State.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.ReturnAddress.State.StateCode.ToUpper());
			}

			[Test][Retry(2)]
			public void Given_State_is_requested_and_ReturnAddress_State_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						State = null
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.State.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_Street_is_requested_and_ReturnAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.Street.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_Street_is_requested_and_ReturnAddress_Street_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						Street = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.Street.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.ReturnAddress.Street);
			}

			[Test][Retry(2)]
			public void Given_Street_is_requested_and_ReturnAddress_Street_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						Street = null
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.Street.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_ZipCode_is_requested_and_ReturnAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.ZipCode.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_ZipCode_is_requested_and_ReturnAddress_ZipCode_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						ZipCode = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.ZipCode.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.ReturnAddress.ZipCode);
			}

			[Test][Retry(2)]
			public void Given_ZipCode_is_requested_and_ReturnAddress_ZipCode_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						ZipCode = null
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.ZipCode.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_ZipPlus_is_requested_and_ReturnAddress_is_null__should_return_empty_string()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = null
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.ZipPlus.GetValue(jurisdiction, workOrder);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_ZipPlus_is_requested_and_ReturnAddress_ZipPlus_is_not_null__should_return_the_value()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						ZipPlus = "Bob"
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.ZipPlus.GetValue(jurisdiction, workOrder);
				// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(workOrder.ReturnAddress.ZipPlus);
			}

			[Test][Retry(2)]
			public void Given_ZipPlus_is_requested_and_ReturnAddress_ZipPlus_is_null__should_return_null()
			{
				var jurisdiction = new Jurisdiction();
				var workOrder = new RavenWorkOrder
				{
					ReturnAddress = new RavenUsAddress
                    {
						ZipPlus = null
					}
				};
				var result = WriteMassMailReportCsgJurisdictionFile.MassMailReportJurisdictionFileColumn.ZipPlus.GetValue(jurisdiction, workOrder);
				result.ShouldBeNull();
			}
		}
	}
}