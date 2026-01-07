using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.MassMail
{
    [TestFixture]
    public class When_asked_to_Generate : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
            var messages = ravenDbMessageRepository.GetNext().ToList();
            foreach (var item in messages)
            {
                ravenDbMessageRepository.Delete(item);
            }
        }

        [Test][Retry(2)]
        public void Given_invalid_work_order_id__Should_return_an_error()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.WorkOrderNumber = "x";

            SubcutaneousMassMailControllerWrapper.Generate(request, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_run_type__Should_return_an_error()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.RunType = "x";

            SubcutaneousMassMailControllerWrapper.Generate(request, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_file_format__Should_return_an_error()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.FileFormat = "x";

            SubcutaneousMassMailControllerWrapper.Generate(request, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_tax_min__Should_return_an_error()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.TaxMin = "x";

            SubcutaneousMassMailControllerWrapper.Generate(request, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_tax_max__Should_return_an_error()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.TaxMax = "x";

            SubcutaneousMassMailControllerWrapper.Generate(request, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_BatchId__Should_return_an_error()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.BatchId = "x";

            SubcutaneousMassMailControllerWrapper.Generate(request, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_valid_work_order_id__Should_return_success()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit
        }

        [Test][Retry(2)]
        public void Given_success__Should_enqueue_mass_mail_generation_request()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit

            var messages = IoCUtility.GetInstance<IRavenDbMessageRepository>().GetNext().ToList();
            var messageRequests = messages.Where(x=> x.TypeOfData.Contains(nameof(GenerateMassMailReportAsync))).ToList();
            messageRequests.Any().ShouldBeTrue();
            var messageRequest = messageRequests.First();
            var generationRequest = JsonReaderWriter.DeserializeFromJsonFile<GenerateMassMailReportAsync>(messageRequest.Data);
            generationRequest.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__Should_have_correct_work_order_number_on_generation_request()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit

            var messages = IoCUtility.GetInstance<IRavenDbMessageRepository>().GetNext().ToList();
            var messageRequests = messages.Where(x=> x.TypeOfData.Contains(nameof(GenerateMassMailReportAsync))).ToList();
            messageRequests.Any().ShouldBeTrue();
            var messageRequest = messageRequests.First();
            var generationRequest = JsonReaderWriter.DeserializeFromJsonFile<GenerateMassMailReportAsync.Request>(messageRequest.Data);
            generationRequest.ShouldNotBeNull();
            generationRequest.WorkOrderNumber.ShouldBeEqualTo(request.WorkOrderNumber);
        }

        [Test][Retry(2)]
        public void Given_success_and_valid_FileFormat___Should_have_correct_value_on_generation_request()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.FileFormat = MassMailFileFormat.Csg.Key;

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit

            var messages = IoCUtility.GetInstance<IRavenDbMessageRepository>().GetNext().ToList();
            var messageRequests = messages.Where(x=> x.TypeOfData.Contains(nameof(GenerateMassMailReportAsync))).ToList();
            messageRequests.Any().ShouldBeTrue();
            var messageRequest = messageRequests.First();
            var generationRequest = JsonReaderWriter.DeserializeFromJsonFile<GenerateMassMailReportAsync.Request>(messageRequest.Data);
            generationRequest.ShouldNotBeNull();
            generationRequest.Options.ShouldNotBeNull();
            generationRequest.Options.FileFormat.ShouldBeEqualTo(request.FileFormat);
        }

        [Test][Retry(2)]
        public void Given_success_and_valid_RunType___Should_have_correct_value_on_generation_request()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            request.RunType = MassMailRunType.Run.Key;

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit

            var messages = IoCUtility.GetInstance<IRavenDbMessageRepository>().GetNext().ToList();
            var messageRequests = messages.Where(x=> x.TypeOfData.Contains(nameof(GenerateMassMailReportAsync))).ToList();
            messageRequests.Any().ShouldBeTrue();
            var messageRequest = messageRequests.First();
            var generationRequest = JsonReaderWriter.DeserializeFromJsonFile<GenerateMassMailReportAsync.Request>(messageRequest.Data);
            generationRequest.ShouldNotBeNull();
            generationRequest.Options.ShouldNotBeNull();
            generationRequest.Options.RunType.ShouldBeEqualTo(request.RunType);
        }

        [Test][Retry(2)]
        public void Given_success_and_valid_BatchId___Should_have_correct_value_on_generation_request()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);

            var batchRequest = new CreateBatchAngular.Request
            {
                Name = ("Batch "+Guid.NewGuid()).Substring(0, RavenBatch.MaxNameLength)
            };

            var batchSaveResult = SubcutaneousBatchesControllerWrapper.Create(batchRequest);

            request.BatchId = batchSaveResult.Id;

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit

            var messages = IoCUtility.GetInstance<IRavenDbMessageRepository>().GetNext().ToList();
            var messageRequests = messages.Where(x=> x.TypeOfData.Contains(nameof(GenerateMassMailReportAsync))).ToList();
            messageRequests.Any().ShouldBeTrue();
            var messageRequest = messageRequests.First();
            var generationRequest = JsonReaderWriter.DeserializeFromJsonFile<GenerateMassMailReportAsync.Request>(messageRequest.Data);
            generationRequest.ShouldNotBeNull();
            generationRequest.Options.ShouldNotBeNull();
            generationRequest.Options.BatchKey.ShouldBeEqualTo(batchSaveResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success_and_valid_TaxMin___Should_have_correct_value_on_generation_request()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            decimal? taxMin = 5.12m;
            request.TaxMin = taxMin.ToString();

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit

            var messages = IoCUtility.GetInstance<IRavenDbMessageRepository>().GetNext().ToList();
            var messageRequests = messages.Where(x=> x.TypeOfData.Contains(nameof(GenerateMassMailReportAsync))).ToList();
            messageRequests.Any().ShouldBeTrue();
            var messageRequest = messageRequests.First();
            var generationRequest = JsonReaderWriter.DeserializeFromJsonFile<GenerateMassMailReportAsync.Request>(messageRequest.Data);
            generationRequest.ShouldNotBeNull();
            generationRequest.Options.ShouldNotBeNull();
            generationRequest.Options.AmountDueRangeFrom.ShouldBeEqualTo(taxMin);
        }

        [Test][Retry(2)]
        public void Given_success_and_valid_TaxMax___Should_have_correct_value_on_generation_request()
        {
            var request = new GenerateMassMail.Request();
            Common.FillRequiredFields(request);
            decimal? taxMax = 15.12m;
            request.TaxMax = taxMax.ToString();

            SubcutaneousMassMailControllerWrapper.Generate(request); // implicit

            var messages = IoCUtility.GetInstance<IRavenDbMessageRepository>().GetNext().ToList();
            var messageRequests = messages.Where(x=> x.TypeOfData.Contains(nameof(GenerateMassMailReportAsync))).ToList();
            messageRequests.Any().ShouldBeTrue();
            var messageRequest = messageRequests.First();
            var generationRequest = JsonReaderWriter.DeserializeFromJsonFile<GenerateMassMailReportAsync.Request>(messageRequest.Data);
            generationRequest.ShouldNotBeNull();
            generationRequest.Options.ShouldNotBeNull();
            generationRequest.Options.AmountDueRangeTo.ShouldBeEqualTo(taxMax);
        }
    }
}
