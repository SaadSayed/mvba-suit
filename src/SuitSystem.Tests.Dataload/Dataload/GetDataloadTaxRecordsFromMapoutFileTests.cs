using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class GetDataloadTaxRecordsFromMapoutFileTests
	{
		public class Base
		{
			private const string DefaultAccountNumber = "ABC123";
			private const string DefaultId = "987";
			
			protected static Tuple<DataloadAccountTaxRecord, Notification> Convert(params Action<MapoutFileRecord>[] actions)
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
		public class When_asked_to_populate_Id :Base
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
		public class When_asked_to_check_for_multiple_owners
		{
			[Test][Retry(2)]
			public void Given_multiple_owners_that_share_multiple_properties__Should_mention_all_owners_and_accounts()
			{
				const string fileName = "mapout.txt";
				var ms = new MemoryStream(Encoding.ASCII.GetBytes(Data));
				var records = GetDataloadTaxRecordsFromMapoutFile.Convert(ReadFromMapoutFile.ReadFrom(ms), fileName).ToList();

				var accountNumberToOwnerLookup = new Dictionary<string,string>();
				var dataloadAccountTaxRecord = new DataloadAccountTaxRecord();
				foreach (var dataloadAccount in records)
				{
					var csvAccount = new MapoutFileRecord
					{
						AccountNumber = dataloadAccount.AccountNumber
					};
					var ownerKey = $"{(!(dataloadAccount.Name1 is null) ? dataloadAccount.Name1.ToUpper() : "")}\n{(!(dataloadAccount.Name2 is null) ? dataloadAccount.Name2.ToUpper() : "")}\n{(!(dataloadAccount.MailingStreet is null) ? dataloadAccount.MailingStreet.ToUpper() : "")}\n{(!(dataloadAccount.MailingCity is null) ? dataloadAccount.MailingCity.ToUpper() : "")}\n{(!(dataloadAccount.MailingState is null) ? dataloadAccount.MailingState.ToUpper() : "")}\n{(!(dataloadAccount.MailingZipCode is null) ? dataloadAccount.MailingZipCode.ToUpper() : "")}";

					GetDataloadTaxRecordsFromMapoutFile.CheckForMultipleOwners(
						accountNumberToOwnerLookup, 
						dataloadAccount.AccountNumber.ToUpper(),
						dataloadAccountTaxRecord.ErrorMessages,
						csvAccount.AccountNumber,
						ownerKey);
				}

				var errorMessages = dataloadAccountTaxRecord.ErrorMessages.Select(x => x.Description).Distinct().ToList();
				errorMessages.Count.ShouldBeEqualTo(8);
				var accountNumbers = dataloadAccountTaxRecord.ErrorMessages.Select(x => x.AccountNumber).Distinct().ToList();
				accountNumbers.Count.ShouldBeEqualTo(8);
			}

			private const string Data = @"""22118"",""038620"",""L145S4"",""R"",""00504-00007-01000-000000"",""9044136"",""901"",""2017"",""LAND LEROY"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 1.00 AC"","""","""","""","""","""","""","""",""84.63"","""","""",""84.63"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""1.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""22122"",""038630"",""L145S4"",""R"",""00504-00007-01000-000000"",""9044136"",""901"",""2018"",""PARKER JENNIFER KAY"","""",""1001 COUNTY ROAD 961"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 1.00 AC"","""","""","""","""","""","""","""",""14.04"","""","""",""14.04"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""1.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""22124"",""038640"",""L145S4"",""R"",""00504-00007-01000-000000"",""9044136"",""901"",""2018"",""LAND TONI CRISTINA"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 1.00 AC"","""","""","""","""","""","""","""",""14.92"","""","""",""14.92"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""1.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""22126"",""038650"",""L145S4"",""R"",""00504-00007-01000-000000"",""9044136"",""901"",""2018"",""LAND SAMUEL MATTHEW"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 1.00 AC"","""","""","""","""","""","""","""",""14.92"","""","""",""14.92"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""1.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21217"",""036890"",""L145S4"",""R"",""00504-00007-00000-000000"",""9014980"",""901"",""2017"",""LAND LEROY"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 2.00 AC"","""","""","""","""","""","""","""",""110.76"","""","""",""110.76"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21221"",""036900"",""L145S4"",""R"",""00504-00007-00000-000000"",""9014980"",""901"",""2018"",""PARKER JENNIFER KAY"","""",""1001 COUNTY ROAD 961"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 2.00 AC"","""","""","""","""","""","""","""",""19.89"","""","""",""19.89"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21223"",""036910"",""L145S4"",""R"",""00504-00007-00000-000000"",""9014980"",""901"",""2018"",""LAND TONI CRISTINA"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 2.00 AC"","""","""","""","""","""","""","""",""19.89"","""","""",""19.89"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21225"",""036920"",""L145S4"",""R"",""00504-00007-00000-000000"",""9014980"",""901"",""2018"",""LAND SAMUEL MATTHEW"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 2.00 AC"","""","""","""","""","""","""","""",""18.72"","""","""",""18.72"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.0000"","""",""1888"","""",""PL"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21227"",""036940"",""L145S4"",""R"",""00504-00011-00000-000000"",""9014985"",""901"",""2017"",""LAND LEROY"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 3.56 AC"","""","""","""","""","""","""","""",""192.10"","""","""",""192.10"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""3.5600"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21231"",""036950"",""L145S4"",""R"",""00504-00011-00000-000000"",""9014985"",""901"",""2018"",""PARKER JENNIFER KAY"","""",""1001 COUNTY ROAD 961"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 3.56 AC"","""","""","""","""","""","""","""",""24.94"","""","""",""24.94"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""3.5600"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21233"",""036960"",""L145S4"",""R"",""00504-00011-00000-000000"",""9014985"",""901"",""2018"",""LAND TONI CRISTINA"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 3.56 AC"","""","""","""","""","""","""","""",""24.99"","""","""",""24.99"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""3.5600"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21235"",""036970"",""L145S4"",""R"",""00504-00011-00000-000000"",""9014985"",""901"",""2018"",""LAND SAMUEL MATTHEW"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 3.56 AC"","""","""","""","""","""","""","""",""24.94"","""","""",""24.94"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""3.5600"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21237"",""036990"",""L145S4"",""R"",""00504-00011-01000-000000"",""9014986"",""901"",""2017"",""PARKER JENNIFER KAY"","""",""1001 COUNTY ROAD 961"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 2.50 AC"","""","""","""","""","""","""","""",""170.87"","""","""",""170.87"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.5000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21241"",""037000"",""L145S4"",""R"",""00504-00011-01000-000000"",""9014986"",""901"",""2018"",""LAND TONI CRISTINA"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 2.50 AC"","""","""","""","""","""","""","""",""57.92"","""","""",""57.92"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.5000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21243"",""037010"",""L145S4"",""R"",""00504-00011-01000-000000"",""9014986"",""901"",""2018"",""LAND SAMUEL MATTHEW"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""I D PARKER A-504 2.50 AC"","""","""","""","""","""","""","""",""59.67"","""","""",""59.67"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.5000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21245"",""037030"",""L145S4"",""P"",""00504-00011-02160-000000"",""9014988"",""901"",""2018"",""PARKER JENNIFER KAY"","""",""1001 COUNTY ROAD 961"","""",""BUFFALO"",""TX"",""75831"","""","""",""MOBILE HOME ONLY"","""","""","""","""","""","""","""",""28.85"","""","""",""28.85"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""0.0000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21247"",""037040"",""L145S4"",""P"",""00504-00011-02160-000000"",""9014988"",""901"",""2018"",""LAND TONI CRISTINA"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""MOBILE HOME ONLY"","""","""","""","""","""","""","""",""29.72"","""","""",""29.72"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""0.0000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21249"",""037050"",""L145S4"",""P"",""00504-00011-02160-000000"",""9014988"",""901"",""2018"",""LAND SAMUEL MATTHEW"","""",""1001 COUNTY ROAD 691"","""",""BUFFALO"",""TX"",""75831"","""","""",""MOBILE HOME ONLY"","""","""","""","""","""","""","""",""28.85"","""","""",""28.85"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""0.0000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21509"",""037500"",""L145S4"",""R"",""00591-00008-02000-000000"",""9016279"",""901"",""2018"",""BAILEY WANDA ETAL"","""",""1201 N BLUEGROVE RD"","""",""LANCASTER"",""TX"",""75146"","""","""",""H C STAGNER A-591 TRACT 6 2.00 AC"","""","""","""","""","""","""","""",""500.82"","""","""",""500.82"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.0000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21511"",""037510"",""L145S4"",""R"",""00591-00008-02000-000000"",""9016279"",""901"",""2018"",""JONES LARRY"","""",""726 FCR 381"","""",""OAKWOOD"",""TX"",""75855"","""","""",""H C STAGNER A-591 TRACT 6 2.00 AC"","""","""","""","""","""","""","""",""20.55"","""","""",""20.55"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""2.0000"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21792"",""038290"",""L145S4"",""R"",""00874-00016-01000-000000"",""9018097"",""901"",""2018"",""WRIGHT LINDA"","""",""1310 US HIGHWAY 75"","""",""BUFFALO"",""TX"",""75831"","""","""",""G W FRYER A-874 15.02 AC"","""","""","""","""","""","""","""",""69.47"","""","""",""69.47"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""15.0200"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""21794"",""038300"",""L145S4"",""R"",""00874-00016-01000-000000"",""9018097"",""901"",""2018"",""WRIGHT CHERYL ETAL"",""% LINDA WRIGHT"",""1310 US HWY 75"","""",""BUFFALO"",""TX"",""75831"","""","""",""G W FRYER A-874 15.02 AC"","""","""","""","""","""","""","""",""654.77"","""","""",""654.77"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""15.0200"","""","""","""","""","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""6781"",""010550"",""L145S4"",""R"",""03400-00116-00000-000000"",""704575"",""901"",""2016"",""COMPEAN RAMON S"","""",""1030 CANDY LANE"","""",""BUFFALO"",""TX"",""75831"","""","""",""BUFFALO CITY / JENNIFER LAND C TRACT 16 5.0500 AB 999 ROBERT WHITE / AB 479 N 5.05 AC"","""","""","""","""","""","""","""",""699.54"","""","""",""699.54"","""","""","""","""",""16-0185CV"","""","""","""","""","""",""B20"",""2/13/2019"",""5.0500"","""","""",""16"",""JENNIFER LAND CO TR"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
""6787"",""010560"",""L145S4"",""R"",""03400-00116-00000-000000"",""704575"",""901"",""2018"",""CRUZ ANAYELI"","""",""1030 CANDY LANE"","""",""BUFFALO"",""TX"",""75831"","""","""",""BUFFALO CITY / JENNIFER LAND C TRACT 16 5.0500 AB 999 ROBERT WHITE / AB 479 N 5.05 AC"","""","""","""","""","""","""","""",""401.43"","""","""",""401.43"","""","""","""","""","""","""","""","""","""","""",""B20"",""2/13/2019"",""5.0500"","""","""",""16"",""JENNIFER LAND CO TR"","""","""",""0.000000"","""","""","""","""","""","""","""","""",""""
";

		}

	}
}