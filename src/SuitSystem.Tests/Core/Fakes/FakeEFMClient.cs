using System;
using System.Collections.Generic;
using System.IO;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

namespace SuitSystem.Tests.Core.Fakes
{
	public class FakeEFMClient : IEFMClient
	{
		public AttachServiceContactResponse AttachServiceContact(AttachServiceContactRequest attachServiceContactRequest)
		{
			throw new NotImplementedException();
		}

		public AuthenticateResponse AuthenticateUser(string userEmail, string userPassword)
		{
			return new AuthenticateResponse();
		}

		public CreateServiceContactResponse CreateServiceContact(CreateServiceContactRequest request)
		{
			throw new NotImplementedException();
		}

		public FileCaseResponse FileCase(FileCaseRequest request)
		{
			throw new NotImplementedException();
		}

		public AttorneyListResponse GetAttorneyList(AttorneyListRequest request)
		{
            var tempDir = IoCUtility.GetInstance<IMediator>().Send(new GetTempPath.Request()).Result;

            var cacheDirectory = IoCUtility.GetInstance<IMediator>().Send(new GetEFileTexasCodeCachePath.Request(tempDir)).Result;
            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            fileSystemService.CreateDirectory(cacheDirectory);
            var path = Path.Combine(cacheDirectory, "Attorneys.json");
            if (fileSystemService.FileExists(path))
            {
                return new AttorneyListResponse
                {
                    Attorneys = JsonReaderWriter.DeserializeFromJsonFile<IList<Attorney>>(path)
                };
            }

            return new AttorneyListResponse();
		}

		public GetCaseResponse GetCase(GetCaseRequest request)
		{
			throw new NotImplementedException();
		}

		public CaseListResponse GetCaseList(CaseListRequest request)
		{
			throw new NotImplementedException();
		}

		public ServiceInformationResponse GetCaseServiceInformation(ServiceInformationRequest request)
		{
			throw new NotImplementedException();
		}

		public FilingDetailResponse GetFilingDetails(FilingDetailRequest request)
		{
			throw new NotImplementedException();
		}

		public ServiceContactListResponse GetFirmServiceContactList(ServiceContactListRequest request)
		{
			throw new NotImplementedException();
		}

		public PaymentAccountListResponse GetPaymentAccountList(PaymentAccountListRequest request)
		{
			return new PaymentAccountListResponse
            {
                PaymentAccounts = new List<PaymentAccount>
                {
                    new PaymentAccount
                    {
                        AccountName = "Del Tax Payment Account (ACW)",
                        Guid = "0a304cd0-4367-43e9-bf42-c43dfa1f8053"
                    },
                    new PaymentAccount
                    {
                        AccountName = "Delinquent Tax Waiver Account",
                        Guid = "4e5406ef-62fa-495f-a40e-f75ef4424fe4"
                    }
                }
            };
		}

		public PolicyResponse GetPolicy(PolicyRequest request)
		{
			throw new NotImplementedException();
		}

		public ServiceContactListResponse LookupServiceContacts(ServiceContactListRequest request)
		{
			throw new NotImplementedException();
		}

        public static void WriteAttorneysJson()
        {
            var tempDir = IoCUtility.GetInstance<IMediator>().Send(new GetTempPath.Request()).Result;

            var cacheDirectory = IoCUtility.GetInstance<IMediator>().Send(new GetEFileTexasCodeCachePath.Request(tempDir)).Result;
            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            fileSystemService.CreateDirectory(cacheDirectory);
            var path = Path.Combine(cacheDirectory, "Attorneys.json");

            try
            {
                using(var writer = fileSystemService.CreateFile(path))
                {
                    writer.Write(AttorneysJson);
                    writer.Flush();
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine("caught exception trying to write Attorneys.json to eFileTexasCodeCache -- " + exception.Message);
            }

            try
            {
                File.Delete(Path.Combine(cacheDirectory, "Attorneys.json_error"));
            }
            catch (Exception exception)
            {
                Console.WriteLine("caught exception trying to delete Attorneys.json_error from eFileTexasCodeCache -- " + exception);
            }
        }

        private const string AttorneysJson = @"{
  ""$type"": ""TexasCourtFiling.Domain.eFileTexas.Attorney[], TexasCourtFiling"",
  ""$values"": [
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.Attorney, TexasCourtFiling"",
      ""BarNumber"": ""20555500"",
      ""FirmID"": ""cfc4dbd2-2c85-4e38-a121-1d2fa04e2b0d"",
      ""FirstName"": ""Shelly"",
      ""Guid"": ""f1cac6a5-f924-42c8-beb0-36f6d5f3a5f8"",
      ""LastName"": ""Veselka"",
      ""MiddleName"": null,
      ""ServiceContactGuid"": null
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.Attorney, TexasCourtFiling"",
      ""BarNumber"": ""2857500"",
      ""FirmID"": ""cfc4dbd2-2c85-4e38-a121-1d2fa04e2b0d"",
      ""FirstName"": ""Gilbert"",
      ""Guid"": ""207729cf-1db1-48ba-9d8c-d1124fc8cd36"",
      ""LastName"": ""Bragg"",
      ""MiddleName"": """",
      ""ServiceContactGuid"": null
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.Attorney, TexasCourtFiling"",
      ""BarNumber"": ""24015067"",
      ""FirmID"": ""cfc4dbd2-2c85-4e38-a121-1d2fa04e2b0d"",
      ""FirstName"": ""Mary"",
      ""Guid"": ""17642fbe-054e-42db-99c0-e04b0c9458c1"",
      ""LastName"": ""Vaughn"",
      ""MiddleName"": ""Elizabeth"",
      ""ServiceContactGuid"": null
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.Attorney, TexasCourtFiling"",
      ""BarNumber"": ""1034500"",
      ""FirmID"": ""cfc4dbd2-2c85-4e38-a121-1d2fa04e2b0d"",
      ""FirstName"": ""Harvey"",
      ""Guid"": ""c2b8e017-9f10-44ca-8d2a-23023ccf4fb9"",
      ""LastName"": ""Allen"",
      ""MiddleName"": null,
      ""ServiceContactGuid"": null
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.Attorney, TexasCourtFiling"",
      ""BarNumber"": ""14003900"",
      ""FirmID"": ""cfc4dbd2-2c85-4e38-a121-1d2fa04e2b0d"",
      ""FirstName"": ""Robert"",
      ""Guid"": ""8d9dbb53-ba04-494c-b590-0e070ee5df46"",
      ""LastName"": ""Meyers"",
      ""MiddleName"": null,
      ""ServiceContactGuid"": null
    }
  ]
}";
    }
}