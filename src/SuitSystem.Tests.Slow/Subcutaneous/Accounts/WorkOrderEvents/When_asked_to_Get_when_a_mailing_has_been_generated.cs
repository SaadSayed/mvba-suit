using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderEvents
{
    [TestFixture]
    public class When_asked_to_Get_when_a_mailing_has_been_generated : SubcutaneousIntegrationTestBase
    {
        public static WorkOrderEvent AddWorkOrderEvent(WorkOrderModel createWorkOrderResult)
        {
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            workOrder.ShouldNotBeNull();

            // add lookup objects items to match JSON data
            var jurisdictionCode = WorkOrderJson.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(x => x.Contains("JurisdictionCode"))
                .Select(x => x.Trim()) // "JurisdictionCode": "L221AD",
                .Select(x => x.Split('"')[3])
                .Single();
            var jurisdiction = TestObjects.GetOrCreateJurisdiction(jurisdictionCode);
            var subjurisdictionCodes = WorkOrderJson.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(x => x.Contains("SubjurisdictionCode"))
                .Select(x=>x.Trim())  // "SubjurisdictionCode": "105",
                .Select(x => x.Split('"')[3])
                .ToList();
            workOrder.SelectedSubjurisdictionKeys = new List<string>();
            foreach (var subjurisdictionCode in subjurisdictionCodes)
            {
                if (jurisdiction.Subjurisdictions.Any(x => x.SubjurisdictionCode == subjurisdictionCode))
                {
                    continue;
                }
                TestObjects.GetNewSubjurisdiction(subjurisdictionCode, jurisdiction);
            }

            var workOrderFromJson = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(WorkOrderJson);

            workOrder.SelectedSubjurisdictionKeys = workOrderFromJson.SelectedSubjurisdictionKeys;

            // ReSharper disable once AssignNullToNotNullAttribute
            var missingSubjurisdictionCodes = workOrder.SelectedSubjurisdictionKeys
                .Where(x => jurisdiction.Subjurisdictions.All(y => y.Key != x))
                .Select(x => x.Split('_')[1])
                .ToList();
            foreach (var subjurisdictionCode in missingSubjurisdictionCodes)
            {
                if (jurisdiction.Subjurisdictions.Any(x => x.SubjurisdictionCode == subjurisdictionCode))
                {
                    continue;
                }
                TestObjects.GetNewSubjurisdiction(subjurisdictionCode, jurisdiction);
            }

            workOrder.Events = workOrderFromJson.Events;
            workOrder.ReportComments = workOrderFromJson.ReportComments;
            IoCUtility.GetInstance<IRavenDbSaveService>().Save(workOrder);
            // ReSharper disable once AssignNullToNotNullAttribute
            return workOrder.Events.First();
        }

        private static RavenWorkOrder GetWorkOrder(string id)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var workOrder = mediator.GetWorkOrderByWorkOrderNumber(id);
            return workOrder;
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_ContractSortName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.JurisdictionName.ShouldNotBeEmpty();
            getResult.JurisdictionName.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_Code__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.JurisdictionCode.ShouldNotBeEmpty();
            getResult.JurisdictionCode.ShouldBeEqualTo(jurisdiction.JurisdictionCode);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_ReturnAddress__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            var address = workOrder.ReturnAddress;
            // ReSharper disable once AssignNullToNotNullAttribute
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(address)).Result;
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.ReturnAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_LetterheadAddress__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            var address = workOrder.LetterHeadAddress;
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(address)).Result;
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.LetterheadAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_LetterPhone__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.LetterPhone.ShouldNotBeNull();
            getResult.LetterPhone.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.LetterPhone.ShouldBeEqualTo(workOrder.LetterPhone);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_selected_Subjurisdictions__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);

            getResult.Subjurisdictions.ShouldNotBeNull();
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.Subjurisdictions.ShouldContainAll(workOrder.SelectedSubjurisdictionKeys);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_LetterName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.LetterName.ShouldBeEqualTo(workOrder.LetterName);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_PayName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.PayName.ShouldBeEqualTo(workOrder.PayName);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_PaymentInfo__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.PaymentInformation.ShouldBeEqualTo(workOrder.PaymentInfo);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_ElectronicPayment__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.ElectronicPayment.ShouldBeEqualTo(workOrder.CreditCardStatement);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_PayInPerson__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.PayInPerson.ShouldBeEqualTo(workOrder.PayInPersonStatement);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_SpecialParagraph1__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.SpecialParagraph1.ShouldBeEqualTo(workOrder.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_SpecialParagraph2__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.SpecialParagraph2.ShouldBeEqualTo(workOrder.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactName.ShouldBeEqualTo(jurisdictionDefault.MassMailContactName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactType.ShouldBeEqualTo(jurisdictionDefault.MassMailContactType);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactEmail__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactEmail.ShouldBeEqualTo(jurisdictionDefault.MassMailEmail);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactPhone__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactPhone.ShouldBeEqualTo(jurisdictionDefault.MassMailPhoneInfo);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactFax__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactFax.ShouldBeEqualTo(jurisdictionDefault.MassMailFaxInfo);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_TaxRecordFilterType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.TaxYearFilterType.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.TaxRecordFilterType);
            var taxRecordFilterType = TaxYearFilterType.GetFor(workOrderEvent.MassMailReportOptions.TaxRecordFilterType);
            getResult.TaxYearFilterType.Description.ShouldBeEqualTo(taxRecordFilterType.Description);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_YearRangeFrom__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TaxYearBegin.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.YearRangeFrom.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_YearRangeTo__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TaxYearEnd.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.YearRangeTo.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_SpecificYearSelection__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.SpecificYearSelection.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.SpecificYearSelection);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_PriorYearRequirement__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.PriorYearRequirement.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.PriorYearRequirement);
            var priorYearRequirement = MustMustNotMay.GetFor(workOrderEvent.MassMailReportOptions.PriorYearRequirement);
            getResult.PriorYearRequirement.Description.ShouldBeEqualTo(priorYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_CurrentYearRequirement__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.CurrentYearRequirement.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.CurrentYearRequirement);
            var currentYearRequirement = MustMustNotMay.GetFor(workOrderEvent.MassMailReportOptions.CurrentYearRequirement);
            getResult.CurrentYearRequirement.Description.ShouldBeEqualTo(currentYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_CannotOweAnyTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CannotHaveTaxesBefore.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.CannotOweAnyTaxesBefore.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_CannotOweAnyTaxesAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CannotHaveTaxesAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.CannotOweAnyTaxesAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_MostRecentTaxesMustBeAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.MostRecentTaxesAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.MostRecentTaxesMustBeAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_PropertyTypes__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PropertyTypes.ShouldNotBeNull();
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.PropertyTypes.Any().ShouldBeTrue();
            getResult.PropertyTypes.Select(x=>x.Key).ToList().ShouldContainAll(workOrderEvent.MassMailReportOptions.PropertyTypes);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_RealPropertyTypeCannotOweAnyTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.RealTaxBefore.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.RealPropertyTypeCannotOweAnyTaxesBefore.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_RealPropertyTypeMostRecentTaxesMustBeAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.RealTaxAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.RealPropertyTypeMostRecentTaxesMustBeAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_PersonalPropertyTypeCannotOweAnyTaxesBefore_should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PersonalTaxBefore.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.PersonalPropertyTypeCannotOweAnyTaxesBefore.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_PersonalPropertyTypeMostRecentTaxesMustBeAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PersonalTaxAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.PersonalPropertyTypeMostRecentTaxesMustBeAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_OilPropertyTypeCannotOweAnyTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.OilTaxBefore.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.OilPropertyTypeCannotOweAnyTaxesBefore.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_OilPropertyTypeMostRecentTaxesMustBeAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.OilTaxAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.OilPropertyTypeMostRecentTaxesMustBeAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_MobileHomePropertyTypeCannotOweAnyTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.MobileHomeTaxBefore.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.MobileHomePropertyTypeCannotOweAnyTaxesBefore.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_MobileHomePropertyTypeMostRecentTaxesMustBeAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.MobileHomeTaxAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_OtherPropertyTypeCannotOweAnyTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.OtherTaxBefore.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.OtherPropertyTypeCannotOweAnyTaxesBefore.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_OtherPropertyTypeMostRecentTaxesMustBeAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.OtherTaxAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.OtherPropertyTypeMostRecentTaxesMustBeAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_UnknownPropertyTypeCannotOweAnyTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.UnknownTaxBefore.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.UnknownPropertyTypeCannotOweAnyTaxesBefore.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_UnknownPropertyTypeMostRecentTaxesMustBeAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.UnknownTaxAfter.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.UnknownPropertyTypeMostRecentTaxesMustBeAfter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_HalfPayType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.HalfPayType.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.HalfPayType);
            var halfPayType = AccountsOrTaxRecords.GetFor(workOrderEvent.MassMailReportOptions.HalfPayType);
            getResult.HalfPayType.Description.ShouldBeEqualTo(halfPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_HalfPays__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.HalfPayInclude.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.HalfPays);
            var halfPays = IncludeExcludeOnly.GetFor(workOrderEvent.MassMailReportOptions.HalfPays);
            getResult.HalfPayInclude.Description.ShouldBeEqualTo(halfPays.Description);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_QuarterPayType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.QuarterPayType.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.QuarterPayType);
            var quarterPayType = AccountsOrTaxRecords.GetFor(workOrderEvent.MassMailReportOptions.QuarterPayType);
            getResult.QuarterPayType.Description.ShouldBeEqualTo(quarterPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_QuarterPays__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.QuarterPayInclude.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.QuarterPays);
            var quarterPays = IncludeExcludeOnly.GetFor(workOrderEvent.MassMailReportOptions.QuarterPays);
            getResult.QuarterPayInclude.Description.ShouldBeEqualTo(quarterPays.Description);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_NonDelinquent__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.NonDelinquentTaxRecords.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.NonDelinquent == "include");
        }

        [Test][Retry(2)]
        public void Given_mailing_has_AccountsWithNoAttorneyFees__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.NotSubjectToAttorneyFees.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.AccountsWithNoAttorneyFees == "include");
        }

        [Test][Retry(2)]
        public void Given_mailing_has_HoldKeys__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Holds.ShouldNotBeNull();
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.Holds.Any().ShouldBeTrue();

            getResult.Holds.ShouldContainAll(workOrderEvent.MassMailReportOptions.HoldKeys);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_JurisdictionLetterDefaultId__should_populate_JurisdictionLetterDefaultId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.JurisdictionLetterDefaultId.ShouldBeEqualTo(workOrder.JurisdictionLetterDefaultId);
        }


        [Test][Retry(2)]
        public void Given_WorkOrder_has_NumberOfAccountsPerLetter__should_populate_MaxAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.MaxAccounts.ShouldBeEqualTo(workOrder.NumberOfAccountsPerLetter.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_Judgments__should_populate_Judgments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Judgments.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.Judgments);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_Bankruptcies__should_populate_IncludeBankruptcyAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.IncludeBankruptcyAccounts.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.Bankruptcies == "include");
        }

        [Test][Retry(2)]
        public void Given_mailing_has_Suits__should_populate_ActiveSuits()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.ActiveSuits.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.Suits);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_IncludeCorrectionNotice__should_populate_CorrectionNotice()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.CorrectionNotice.ShouldBeEqualTo(workOrder.IncludeCorrectionNotice);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_CalculationMonth__should_populate_CalculationMonth()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CalculationMonth.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.CalculationMonth.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_CalculationYear__should_populate_CalculationYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CalculationYear.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.CalculationYear.ToString());
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_NumberOfMonths__should_populate_NumberOfMonths()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.NumberOfMonths.ShouldBeEqualTo(workOrder.NumberOfMonths.ToString());
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_LetterDate__should_populate_LetterDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.LetterDate.ShouldBeEqualTo(workOrder.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_TaxCodeDate__should_populate_TaxCodeDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.TaxCodeDate.ShouldBeEqualTo(workOrder.TaxCodeDate.ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_TaxCodeYear__should_populate_TaxCodeYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.TaxCodeYear.ShouldBeEqualTo(workOrder.TaxCodeYear.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_Returns__should_populate_Returns()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Returns.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.Returns??"");
        }

        [Test][Retry(2)]
        public void Given_mailing_has_InvalidNames__should_populate_IncludeInvalidNames()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.IncludeInvalidNames.ShouldBeEqualTo(IncludeExcludeOptions.GetFor(workOrderEvent.MassMailReportOptions.InvalidNames) == IncludeExcludeOptions.Include);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_RequireExcludeAccountsWithSelectedSubjurisdictions__should_populate_FilterBySubjurisdiction()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.FilterBySubjurisdiction.Key.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.RequireExcludeAccountsWithSelectedSubjurisdictions??"");
        }

        [Test][Retry(2)]
        public void Given_mailing_has_RequireExcludeAccountsSubjurisdictionKeys__should_populate_RequireExcludeAccountsSubjurisdictions()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.RequireExcludeAccountsSubjurisdictions.ShouldNotBeNull();
            getResult.RequireExcludeAccountsSubjurisdictions.Select(x=>x.Key).ToList().ShouldContainAll(workOrderEvent.MassMailReportOptions.RequireExcludeAccountsSubjurisdictionKeys);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_Comments__should_populate_Comments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.Comments = "foo";
            SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);

            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(updateWorkOrderRequest.Id);
            getResult.Comments.ShouldBeEqualTo(updateWorkOrderRequest.Comments);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_AmountDueRangeFrom___should_populate_TaxAmountGreaterThan()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TaxAmountGreaterThan.TryGetDollarAmount().ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.AmountDueRangeFrom);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_LetterTemplate__should_populate_LetterTemplate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = GetWorkOrder(createWorkOrderResult.Id);
            getResult.LetterTemplate.ShouldBeEqualTo(workOrder.LetterTemplate);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_InsolventTaxRecords__should_populate_Insolvent()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Insolvent.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.InsolventTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_CanceledTaxRecords__should_populate_Canceled()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Canceled.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.CanceledTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_PaidTaxRecords__should_populate_Paid()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Paid.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.PaidTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_RunType__should_populate_RunType()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            MassMailRunType.GetFor(getResult.RunType).ShouldBeEqualTo(MassMailRunType.GetFor(workOrderEvent.RunType));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_WorkOrderNumber()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.WorkOrderNumber.ShouldBeEqualTo(createWorkOrderResult.Id);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_AlteringUserLoginName__should_populate_Operator()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Operator.ShouldBeEqualTo(workOrderEvent.AlteringUserLoginName);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_TransactionDate__should_populate_TransactionDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 25));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var eventTransactionDate = workOrderEvent.TransactionDate;

            getResult.TransactionDate.ShouldBeEqualTo(eventTransactionDate.ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_EventTotals__should_populate_EventTotals()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.EventTotals.ShouldNotBeNull();
            var mailedSubjurisdictions = workOrderEvent.EventTotals.Select(x => x.SubjurisdictionCode).Distinct().ToList();
            var missingSubjurisdictions = (createWorkOrderResult.Subjurisdictions.Any() 
                    ? createWorkOrderResult.Subjurisdictions.Select(x=>x.Key)
                    : jurisdiction.Subjurisdictions.Select(x=>x.SubjurisdictionCode))
                .Select(x => x.Split('_')[1])
                .Except(mailedSubjurisdictions)
                .ToList(); // returns empties

            getResult.EventTotals.Count.ShouldBeEqualTo(workOrderEvent.EventTotals.Count + missingSubjurisdictions.Count);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_PropertyCount__should_populate_PropertyCount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PropertyCount.ShouldBeEqualTo(workOrderEvent.PropertyCount.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_LetterCount__should_populate_LetterCount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.LetterCount.ShouldBeEqualTo(workOrderEvent.LetterCount.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_TotalBaseTax__should_populate_TotalBaseTax()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TotalBaseTax.ShouldBeEqualTo(workOrderEvent.TotalBaseTax.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_TotalCalculatedTax__should_populate_TotalCalculatedTax()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TotalCalculatedTax.ShouldBeEqualTo(workOrderEvent.TotalCalculatedTax.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_DataLoadEvent__should_populate_DataloadEventName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.DataloadEventName.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.DataLoadEvent.DisplayName);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_EnvelopeCount__should_populate_EnvelopeCount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.EnvelopeCount.ShouldBeEqualTo(workOrderEvent.EnvelopeCount.ToString());
        }

        [Test][Retry(2)]
        public void Given_mailing_has_BatchKey__should_populate_BatchKey()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.BatchKey.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.BatchKey);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_PropertyAccounts__should_populate_PropertyAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PropertyAccounts.ShouldNotBeNull();
            getResult.PropertyAccounts.Count.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.PropertyAccounts.Count);
        }

        [Test][Retry(2)]
        public void Given_mailing_has_CurrentYear__should_populate_CurrentYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CurrentYear.ShouldBeEqualTo(workOrderEvent.MassMailReportOptions.CurrentYear.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Id.ShouldBeEqualTo(workOrderEventId);
        }

        private const string WorkOrderJson = @"{
    ""AlteringUserLoginName"": ""sragsdale"",
    ""CalculationMonth"": 5,
    ""CalculationYear"": 2024,
    ""Comments"": null,
    ""CutOffDate"": ""2024-04-05T00:00:00.0000000"",
    ""DeadlineDate"": ""2024-05-31T00:00:00.0000000"",
    ""Events"": [
        {
            ""AlteringUserLoginName"": ""sragsdale"",
            ""Comments"": null,
            ""PropertyCount"": 155,
            ""EnvelopeCount"": 126,
            ""LetterCount"": 126,
            ""RunType"": ""First Run"",
            ""BatchLabel"": null,
            ""TotalBaseTax"": 401878.46,
            ""TotalCalculatedTax"": 534797.07,
            ""TransactionDate"": ""2024-05-23T14:26:56.0202818Z"",
            ""ReportType"": ""massmail"",
            ""OutputFilePath"": ""C:\\WebSites\\SuitSystem.Web\\Files\\MassMail\\L221AD\\MassMail_L221AD_20240523_092656__ReportOptions.docx"",
            ""AccountsFilePath"": ""C:\\WebSites\\SuitSystem.Web\\Files\\MassMail\\L221AD\\MassMail_L221AD_20240523_092656__Accounts.CSG.txt"",
            ""JurisdictionFilePath"": null,
            ""Status"": ""processed"",
            ""ErrorMessage"": null,
            ""EventTotals"": [
                {
                    ""PropertyCount"": 143,
                    ""LetterCount"": 119,
                    ""EnvelopeCount"": 119,
                    ""SubjurisdictionCode"": ""000"",
                    ""TotalBaseTax"": 106935.85,
                    ""TotalCalculatedTax"": 247888.27,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 119,
                    ""LetterCount"": 101,
                    ""EnvelopeCount"": 101,
                    ""SubjurisdictionCode"": ""105"",
                    ""TotalBaseTax"": 111898.09,
                    ""TotalCalculatedTax"": 259455.12,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 99,
                    ""LetterCount"": 86,
                    ""EnvelopeCount"": 86,
                    ""SubjurisdictionCode"": ""901"",
                    ""TotalBaseTax"": 111388.24,
                    ""TotalCalculatedTax"": 260396.22,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 16,
                    ""LetterCount"": 12,
                    ""EnvelopeCount"": 12,
                    ""SubjurisdictionCode"": ""912"",
                    ""TotalBaseTax"": 48754.88,
                    ""TotalCalculatedTax"": 113194.06,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 4,
                    ""LetterCount"": 4,
                    ""EnvelopeCount"": 4,
                    ""SubjurisdictionCode"": ""911"",
                    ""TotalBaseTax"": 2574.15,
                    ""TotalCalculatedTax"": 6494.81,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 5,
                    ""LetterCount"": 4,
                    ""EnvelopeCount"": 4,
                    ""SubjurisdictionCode"": ""906"",
                    ""TotalBaseTax"": 3257.04,
                    ""TotalCalculatedTax"": 8065.97,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 2,
                    ""LetterCount"": 2,
                    ""EnvelopeCount"": 2,
                    ""SubjurisdictionCode"": ""102"",
                    ""TotalBaseTax"": 353.77,
                    ""TotalCalculatedTax"": 800.11,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 4,
                    ""LetterCount"": 3,
                    ""EnvelopeCount"": 3,
                    ""SubjurisdictionCode"": ""103"",
                    ""TotalBaseTax"": 1209.45,
                    ""TotalCalculatedTax"": 2763.04,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 12,
                    ""LetterCount"": 9,
                    ""EnvelopeCount"": 9,
                    ""SubjurisdictionCode"": ""904"",
                    ""TotalBaseTax"": 8711.09,
                    ""TotalCalculatedTax"": 21058.05,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 7,
                    ""LetterCount"": 4,
                    ""EnvelopeCount"": 4,
                    ""SubjurisdictionCode"": ""905"",
                    ""TotalBaseTax"": 3842.45,
                    ""TotalCalculatedTax"": 9330.13,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 1,
                    ""LetterCount"": 1,
                    ""EnvelopeCount"": 1,
                    ""SubjurisdictionCode"": ""104"",
                    ""TotalBaseTax"": 357.75,
                    ""TotalCalculatedTax"": 866.9,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 4,
                    ""LetterCount"": 4,
                    ""EnvelopeCount"": 4,
                    ""SubjurisdictionCode"": ""UPP"",
                    ""TotalBaseTax"": 2287.16,
                    ""TotalCalculatedTax"": 5552.05,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                },
                {
                    ""PropertyCount"": 2,
                    ""LetterCount"": 2,
                    ""EnvelopeCount"": 2,
                    ""SubjurisdictionCode"": ""107"",
                    ""TotalBaseTax"": 308.54,
                    ""TotalCalculatedTax"": 810.8,
                    ""LetterNumbers"": null,
                    ""EnvelopeNumbers"": null,
                    ""EnterprisePropertyAccountIds"": [
                        ""L221AD_000000025415"",
                        ""L221AD_000000076209"",
                        ""L221AD_000000037622"",
                        ""L221AD_000000061831"",
                        ""L221AD_000000031012"",
                        ""L221AD_000000025841"",
                        ""L221AD_000000074175"",
                        ""L221AD_000000072932"",
                        ""L221AD_000000041785"",
                        ""L221AD_000000053005"",
                        ""L221AD_000000038138"",
                        ""L221AD_000000062643"",
                        ""L221AD_000000075377"",
                        ""L221AD_000000056318"",
                        ""L221AD_000000028739"",
                        ""L221AD_000000046574"",
                        ""L221AD_000000984138"",
                        ""L221AD_000000090269"",
                        ""L221AD_000000047573"",
                        ""L221AD_000000047700"",
                        ""L221AD_000000105570"",
                        ""L221AD_000000051991"",
                        ""L221AD_000000052121"",
                        ""L221AD_000000071245"",
                        ""L221AD_000000027294"",
                        ""L221AD_000000067803"",
                        ""L221AD_000000046138"",
                        ""L221AD_000000109178"",
                        ""L221AD_000000013232"",
                        ""L221AD_000000040796"",
                        ""L221AD_000000040465"",
                        ""L221AD_000000041232"",
                        ""L221AD_000000011541"",
                        ""L221AD_000000074856"",
                        ""L221AD_000000053889"",
                        ""L221AD_000000042779"",
                        ""L221AD_000000069842"",
                        ""L221AD_000000069046"",
                        ""L221AD_000000035237"",
                        ""L221AD_000000029659"",
                        ""L221AD_000000018257"",
                        ""L221AD_000000028268"",
                        ""L221AD_000000027601"",
                        ""L221AD_000000063146"",
                        ""L221AD_000000063277"",
                        ""L221AD_000000076188"",
                        ""L221AD_000000117313"",
                        ""L221AD_000000094386"",
                        ""L221AD_000000032326"",
                        ""L221AD_000000031057"",
                        ""L221AD_000000024373"",
                        ""L221AD_000000064432"",
                        ""L221AD_000001056000"",
                        ""L221AD_000001005826"",
                        ""L221AD_000001064282"",
                        ""L221AD_000000046818"",
                        ""L221AD_000000068050"",
                        ""L221AD_000000073888"",
                        ""L221AD_000000035161"",
                        ""L221AD_000000019986"",
                        ""L221AD_000000062607"",
                        ""L221AD_000000054751"",
                        ""L221AD_000000041962"",
                        ""L221AD_000000096994"",
                        ""L221AD_000000047336"",
                        ""L221AD_000000061492"",
                        ""L221AD_000000011559"",
                        ""L221AD_000000019710"",
                        ""L221AD_000000090409"",
                        ""L221AD_000000034170"",
                        ""L221AD_000000083916"",
                        ""L221AD_000000042404"",
                        ""L221AD_000000012667"",
                        ""L221AD_000000062604"",
                        ""L221AD_000000076176"",
                        ""L221AD_000000018890"",
                        ""L221AD_000000069575"",
                        ""L221AD_000001085097"",
                        ""L221AD_000000064741"",
                        ""L221AD_000000064995"",
                        ""L221AD_000000073822"",
                        ""L221AD_000000010347"",
                        ""L221AD_000000049415"",
                        ""L221AD_000000066956"",
                        ""L221AD_000000020548"",
                        ""L221AD_000000030637"",
                        ""L221AD_000000031657"",
                        ""L221AD_000000072731"",
                        ""L221AD_000000046245"",
                        ""L221AD_000000012596"",
                        ""L221AD_000000028680"",
                        ""L221AD_000000059824"",
                        ""L221AD_000000026967"",
                        ""L221AD_000000044949"",
                        ""L221AD_000000015990"",
                        ""L221AD_000000073073"",
                        ""L221AD_000001006303"",
                        ""L221AD_000000032483"",
                        ""L221AD_000000041966"",
                        ""L221AD_000000072808"",
                        ""L221AD_000000071183"",
                        ""L221AD_000000026932"",
                        ""L221AD_000000027055"",
                        ""L221AD_000000034848"",
                        ""L221AD_000000054009"",
                        ""L221AD_000000088807"",
                        ""L221AD_000000014644"",
                        ""L221AD_000000022457"",
                        ""L221AD_000000048216"",
                        ""L221AD_000000028441"",
                        ""L221AD_000000046958"",
                        ""L221AD_000000046198"",
                        ""L221AD_000000066571"",
                        ""L221AD_000000044908"",
                        ""L221AD_000000013131"",
                        ""L221AD_000000068510"",
                        ""L221AD_000000040413"",
                        ""L221AD_000000076247"",
                        ""L221AD_000000048143"",
                        ""L221AD_000000040956"",
                        ""L221AD_000000058460"",
                        ""L221AD_000000040686"",
                        ""L221AD_000000056462"",
                        ""L221AD_000000981256"",
                        ""L221AD_000000107470"",
                        ""L221AD_000000072698"",
                        ""L221AD_000000994256"",
                        ""L221AD_000000064166"",
                        ""L221AD_000000024983"",
                        ""L221AD_000000056253"",
                        ""L221AD_000000125177"",
                        ""L221AD_000000023164"",
                        ""L221AD_000000107317"",
                        ""L221AD_000000024424"",
                        ""L221AD_000000106279"",
                        ""L221AD_000000106353"",
                        ""L221AD_000000057245"",
                        ""L221AD_000000015778"",
                        ""L221AD_000000053357"",
                        ""L221AD_000000056208"",
                        ""L221AD_000000032152"",
                        ""L221AD_000000089095"",
                        ""L221AD_000000102558"",
                        ""L221AD_000000037279"",
                        ""L221AD_000000046532"",
                        ""L221AD_000000204564"",
                        ""L221AD_000000992937"",
                        ""L221AD_000000974911"",
                        ""L221AD_000000033163"",
                        ""L221AD_000000012281"",
                        ""L221AD_000000012401"",
                        ""L221AD_000000027207"",
                        ""L221AD_000000027208"",
                        ""L221AD_000000049288"",
                        ""L221AD_000001004650""
                    ]
                }
            ],
            ""MassMailReportOptions"": {
                ""CurrentDateTime"": ""2024-05-23T14:26:53.6490818Z"",
                ""ReportComments"": null,
                ""RunType"": ""First Run"",
                ""AggregateTaxDueByOwner"": true,
                ""SpecificYearSelection"": false,
                ""PriorYearRequirement"": ""must"",
                ""CurrentYear"": 2023,
                ""Returns"": ""exclude"",
                ""AmountType"": ""totaldue"",
                ""AccountsWithNoAttorneyFees"": ""exclude"",
                ""Bankruptcies"": ""exclude"",
                ""Suits"": ""include"",
                ""Judgments"": ""include"",
                ""JurisdictionKey"": ""L221AD"",
                ""ZeroDueAccounts"": ""include"",
                ""PropertyAccounts"": [
                    {
                        ""AccountNumber"": ""000000025415"",
                        ""GeoNumber"": ""48200032600"",
                        ""AssessedName"": ""AVALOS ESIDORA A & ONOFRE N TREVINO c/o ROEL TREVINO""
                    },
                    {
                        ""AccountNumber"": ""000000076209"",
                        ""GeoNumber"": ""10000027000"",
                        ""AssessedName"": ""CUPP DUSTIN""
                    },
                    {
                        ""AccountNumber"": ""000000037622"",
                        ""GeoNumber"": ""A0947000800"",
                        ""AssessedName"": ""OWENS BURL G""
                    },
                    {
                        ""AccountNumber"": ""000000061831"",
                        ""GeoNumber"": ""60100006100"",
                        ""AssessedName"": ""TONCHE SILBESTRE""
                    },
                    {
                        ""AccountNumber"": ""000000031012"",
                        ""GeoNumber"": ""05500060800"",
                        ""AssessedName"": ""VILLANUEVA JOSE L""
                    },
                    {
                        ""AccountNumber"": ""000000025841"",
                        ""GeoNumber"": ""A1002000500"",
                        ""AssessedName"": ""GRIDER LARRY L & SANDRA KAY""
                    },
                    {
                        ""AccountNumber"": ""000000074175"",
                        ""GeoNumber"": ""59426004600"",
                        ""AssessedName"": ""PAYNE PATRICIA ANN""
                    },
                    {
                        ""AccountNumber"": ""000000072932"",
                        ""GeoNumber"": ""R9600000900"",
                        ""AssessedName"": ""CURRY LYNDON M""
                    },
                    {
                        ""AccountNumber"": ""000000046532"",
                        ""GeoNumber"": ""0077002902700"",
                        ""AssessedName"": ""HUBBELL BETTY JO ESTATE""
                    },
                    {
                        ""AccountNumber"": ""000000041785"",
                        ""GeoNumber"": ""S0500005700"",
                        ""AssessedName"": ""COXE RODNEY""
                    },
                    {
                        ""AccountNumber"": ""000000053005"",
                        ""GeoNumber"": ""S0500014400"",
                        ""AssessedName"": ""COXE RODNEY & MELISSA""
                    },
                    {
                        ""AccountNumber"": ""000000038138"",
                        ""GeoNumber"": ""05500013700"",
                        ""AssessedName"": ""MARTINEZ RICHARD""
                    },
                    {
                        ""AccountNumber"": ""000000062643"",
                        ""GeoNumber"": ""05500032500"",
                        ""AssessedName"": ""MARTINEZ RICHARD""
                    },
                    {
                        ""AccountNumber"": ""000000075377"",
                        ""GeoNumber"": ""67600016200"",
                        ""AssessedName"": ""MARTINEZ RICHARD""
                    },
                    {
                        ""AccountNumber"": ""000000056318"",
                        ""GeoNumber"": ""S1300001800"",
                        ""AssessedName"": ""ADAIR SANJUANITA & STEWARD PHYLLIS & JONES TREVOR""
                    },
                    {
                        ""AccountNumber"": ""000000028739"",
                        ""GeoNumber"": ""R0750001800"",
                        ""AssessedName"": ""GONZALES JUAN & MARY""
                    },
                    {
                        ""AccountNumber"": ""000000046574"",
                        ""GeoNumber"": ""A0073013502"",
                        ""AssessedName"": ""PENNEY JOHN""
                    },
                    {
                        ""AccountNumber"": ""000000984138"",
                        ""GeoNumber"": ""A0073018400"",
                        ""AssessedName"": ""PENNEY JOHN""
                    },
                    {
                        ""AccountNumber"": ""000000090269"",
                        ""GeoNumber"": ""Z8812286210"",
                        ""AssessedName"": ""DOTSON TRICIA D""
                    },
                    {
                        ""AccountNumber"": ""000000012281"",
                        ""GeoNumber"": ""112539000"",
                        ""AssessedName"": ""GRIFFITH CONNIE""
                    },
                    {
                        ""AccountNumber"": ""000000012401"",
                        ""GeoNumber"": ""108790000"",
                        ""AssessedName"": ""GRIFFITH CONNIE""
                    },
                    {
                        ""AccountNumber"": ""000000049288"",
                        ""GeoNumber"": ""110068000"",
                        ""AssessedName"": ""GRIFFITH CONNIE""
                    },
                    {
                        ""AccountNumber"": ""000001004650"",
                        ""GeoNumber"": ""8107840"",
                        ""AssessedName"": ""GRIFFITH CONNIE""
                    },
                    {
                        ""AccountNumber"": ""000000047573"",
                        ""GeoNumber"": ""S1200003500"",
                        ""AssessedName"": ""WILLIAMS RONNIE L""
                    },
                    {
                        ""AccountNumber"": ""000000047700"",
                        ""GeoNumber"": ""S1200003600"",
                        ""AssessedName"": ""WILLIAMS RONNIE L""
                    },
                    {
                        ""AccountNumber"": ""000000105570"",
                        ""GeoNumber"": ""S0900003902"",
                        ""AssessedName"": ""WALKER SHELLY & WALKER SHERRY""
                    },
                    {
                        ""AccountNumber"": ""000000051991"",
                        ""GeoNumber"": ""A0370000500"",
                        ""AssessedName"": ""HOGAN WILLIAM K & JENNY R""
                    },
                    {
                        ""AccountNumber"": ""000000052121"",
                        ""GeoNumber"": ""A0370000600"",
                        ""AssessedName"": ""HOGAN WILLIAM K & JENNY R""
                    },
                    {
                        ""AccountNumber"": ""000000071245"",
                        ""GeoNumber"": ""A0511000800"",
                        ""AssessedName"": ""HOGAN WILLIAM K & JENNY R""
                    },
                    {
                        ""AccountNumber"": ""000000027294"",
                        ""GeoNumber"": ""A0072001501"",
                        ""AssessedName"": ""HOGAN WILLIAM KODY & JENNY RAY ANN""
                    },
                    {
                        ""AccountNumber"": ""000000067803"",
                        ""GeoNumber"": ""A1421001000"",
                        ""AssessedName"": ""BREDEMEYER AUGUST III & BREDEMEYER JOSEPH""
                    },
                    {
                        ""AccountNumber"": ""000000046138"",
                        ""GeoNumber"": ""S6000020000"",
                        ""AssessedName"": ""CUELLAR KRYSTAL""
                    },
                    {
                        ""AccountNumber"": ""000000109178"",
                        ""GeoNumber"": ""R1350003800"",
                        ""AssessedName"": ""MASON CRAIG & CAROL""
                    },
                    {
                        ""AccountNumber"": ""000000027207"",
                        ""GeoNumber"": ""101823000"",
                        ""AssessedName"": ""BROWN APRIL""
                    },
                    {
                        ""AccountNumber"": ""000000027208"",
                        ""GeoNumber"": ""101824000"",
                        ""AssessedName"": ""BROWN APRIL""
                    },
                    {
                        ""AccountNumber"": ""000000013232"",
                        ""GeoNumber"": ""60880007600"",
                        ""AssessedName"": ""OHARA OPAL GERALDINE & FREDNICK LEROY""
                    },
                    {
                        ""AccountNumber"": ""000000040796"",
                        ""GeoNumber"": ""64495001400"",
                        ""AssessedName"": ""CHAVEZ ELOY & CHAVEZ ANGELITA & CHAVEZ FRANCISCO""
                    },
                    {
                        ""AccountNumber"": ""000000040465"",
                        ""GeoNumber"": ""48200044000"",
                        ""AssessedName"": ""MC KINZIE DOROTHY WALTRIP""
                    },
                    {
                        ""AccountNumber"": ""000000041232"",
                        ""GeoNumber"": ""48200044600"",
                        ""AssessedName"": ""MC KINZIE DOROTHY WALTRIP""
                    },
                    {
                        ""AccountNumber"": ""000000011541"",
                        ""GeoNumber"": ""57200000100"",
                        ""AssessedName"": ""STARKS ELYCE J""
                    },
                    {
                        ""AccountNumber"": ""000000074856"",
                        ""GeoNumber"": ""62780001000"",
                        ""AssessedName"": ""HARDY WILLIAM C & MARY E""
                    },
                    {
                        ""AccountNumber"": ""000000053889"",
                        ""GeoNumber"": ""50700001700"",
                        ""AssessedName"": ""GUERRA DAVID & IRIS GUERRERO""
                    },
                    {
                        ""AccountNumber"": ""000000042779"",
                        ""GeoNumber"": ""20500010400"",
                        ""AssessedName"": ""YATES MARY B""
                    },
                    {
                        ""AccountNumber"": ""000000069842"",
                        ""GeoNumber"": ""19500010800"",
                        ""AssessedName"": ""WOLFORD M EVERETT ET AL""
                    },
                    {
                        ""AccountNumber"": ""000000069046"",
                        ""GeoNumber"": ""16500000200"",
                        ""AssessedName"": ""LABORICO JOSE LUIS & ELIZABETH""
                    },
                    {
                        ""AccountNumber"": ""000000035237"",
                        ""GeoNumber"": ""80100090000"",
                        ""AssessedName"": ""BALDERAS MELISA ANN""
                    },
                    {
                        ""AccountNumber"": ""000000029659"",
                        ""GeoNumber"": ""57500042769"",
                        ""AssessedName"": ""CLAXTON TONEY & SHERRY""
                    },
                    {
                        ""AccountNumber"": ""000000018257"",
                        ""GeoNumber"": ""75100025100"",
                        ""AssessedName"": ""PADILLA IGNACIO""
                    },
                    {
                        ""AccountNumber"": ""000000028268"",
                        ""GeoNumber"": ""70100084600"",
                        ""AssessedName"": ""VALDEZ JUAN & ROSA ADRIANA""
                    },
                    {
                        ""AccountNumber"": ""000000027601"",
                        ""GeoNumber"": ""54800004700"",
                        ""AssessedName"": ""BRANNER PROPERTIES LLC""
                    },
                    {
                        ""AccountNumber"": ""000000063146"",
                        ""GeoNumber"": ""62525000100"",
                        ""AssessedName"": ""BRANNER PROPERTIES LLC""
                    },
                    {
                        ""AccountNumber"": ""000000063277"",
                        ""GeoNumber"": ""62525000200"",
                        ""AssessedName"": ""BRANNER PROPERTIES LLC""
                    },
                    {
                        ""AccountNumber"": ""000000076188"",
                        ""GeoNumber"": ""A0241001300"",
                        ""AssessedName"": ""BRANNER PROPERTIES LLC""
                    },
                    {
                        ""AccountNumber"": ""000000117313"",
                        ""GeoNumber"": ""42203009800"",
                        ""AssessedName"": ""BRANNER PROPERTIES LLC""
                    },
                    {
                        ""AccountNumber"": ""000000094386"",
                        ""GeoNumber"": ""P1382838521"",
                        ""AssessedName"": ""TEXAS OIL ELECTRIC INC""
                    },
                    {
                        ""AccountNumber"": ""000000032326"",
                        ""GeoNumber"": ""54800008200"",
                        ""AssessedName"": ""GOBERT ALICE FAYE""
                    },
                    {
                        ""AccountNumber"": ""000000031057"",
                        ""GeoNumber"": ""54800007200"",
                        ""AssessedName"": ""REED JOHNNIE H & MAGGIE""
                    },
                    {
                        ""AccountNumber"": ""000000024373"",
                        ""GeoNumber"": ""54800002200"",
                        ""AssessedName"": ""BROWN CLAUDIE JR & YVETTE""
                    },
                    {
                        ""AccountNumber"": ""000000204564"",
                        ""GeoNumber"": ""1411004301700"",
                        ""AssessedName"": ""GUERRERO SANDRA""
                    },
                    {
                        ""AccountNumber"": ""000000992937"",
                        ""GeoNumber"": ""EH0030"",
                        ""AssessedName"": ""GUERRERO SANDRA""
                    },
                    {
                        ""AccountNumber"": ""000000974911"",
                        ""GeoNumber"": ""1411004301302"",
                        ""AssessedName"": ""GUERRERO DAVID ALVAREZ""
                    },
                    {
                        ""AccountNumber"": ""000000064432"",
                        ""GeoNumber"": ""70100059700"",
                        ""AssessedName"": ""PEREZ MANUEL""
                    },
                    {
                        ""AccountNumber"": ""000001056000"",
                        ""GeoNumber"": ""17252014400"",
                        ""AssessedName"": ""ESCOBEDO ELIZABETH RODRIGUEZ""
                    },
                    {
                        ""AccountNumber"": ""000001005826"",
                        ""GeoNumber"": ""P8999444416"",
                        ""AssessedName"": ""VILLARREAL ANDREW""
                    },
                    {
                        ""AccountNumber"": ""000001064282"",
                        ""GeoNumber"": ""P8999010021"",
                        ""AssessedName"": ""THE ALL STAR PLUMBING GROUP LLC""
                    },
                    {
                        ""AccountNumber"": ""000000046818"",
                        ""GeoNumber"": ""42500003600"",
                        ""AssessedName"": ""RIOS ERMINIA""
                    },
                    {
                        ""AccountNumber"": ""000000068050"",
                        ""GeoNumber"": ""80100010400"",
                        ""AssessedName"": ""SAUCEDO ALBINA""
                    },
                    {
                        ""AccountNumber"": ""000000073888"",
                        ""GeoNumber"": ""40400043400"",
                        ""AssessedName"": ""VELASQUEZ FREDDIE & GLORIA""
                    },
                    {
                        ""AccountNumber"": ""000000035161"",
                        ""GeoNumber"": ""47710002500"",
                        ""AssessedName"": ""AGUIRRE MARGARETA FLORES""
                    },
                    {
                        ""AccountNumber"": ""000000019986"",
                        ""GeoNumber"": ""A0708005100"",
                        ""AssessedName"": ""MC MAHON MELISSA MEEKS""
                    },
                    {
                        ""AccountNumber"": ""000000062607"",
                        ""GeoNumber"": ""66400002500"",
                        ""AssessedName"": ""MARTINEZ JEFFREY & MARGARET""
                    },
                    {
                        ""AccountNumber"": ""000000054751"",
                        ""GeoNumber"": ""61300004400"",
                        ""AssessedName"": ""FERGUSON JUSTIN""
                    },
                    {
                        ""AccountNumber"": ""000000041962"",
                        ""GeoNumber"": ""12500000200"",
                        ""AssessedName"": ""PHOENIX COLLISION INC.""
                    },
                    {
                        ""AccountNumber"": ""000000096994"",
                        ""GeoNumber"": ""P7538706410"",
                        ""AssessedName"": ""PHOENIX COLLISION INC""
                    },
                    {
                        ""AccountNumber"": ""000000047336"",
                        ""GeoNumber"": ""47850000200"",
                        ""AssessedName"": ""CORTINEZ ROGELIO O""
                    },
                    {
                        ""AccountNumber"": ""000000061492"",
                        ""GeoNumber"": ""80100110200"",
                        ""AssessedName"": ""LANCE LYANA JO""
                    },
                    {
                        ""AccountNumber"": ""000000011559"",
                        ""GeoNumber"": ""32000070600"",
                        ""AssessedName"": ""BUENRROSTRO FRANCISCO & VERONICA ORTEGON""
                    },
                    {
                        ""AccountNumber"": ""000000037279"",
                        ""GeoNumber"": ""107737000"",
                        ""AssessedName"": ""MERCER PATRICIA DOLENE""
                    },
                    {
                        ""AccountNumber"": ""000000019710"",
                        ""GeoNumber"": ""60100026500"",
                        ""AssessedName"": ""CAMPOS DOMINGO""
                    },
                    {
                        ""AccountNumber"": ""000000090409"",
                        ""GeoNumber"": ""Z8812172205"",
                        ""AssessedName"": ""CARLTON DIANA M DAMIAN""
                    },
                    {
                        ""AccountNumber"": ""000000034170"",
                        ""GeoNumber"": ""37000035300"",
                        ""AssessedName"": ""ARRIOLA ENRIQUETA""
                    },
                    {
                        ""AccountNumber"": ""000000083916"",
                        ""GeoNumber"": ""P7231319210"",
                        ""AssessedName"": ""FLEMING SHAWNTE""
                    },
                    {
                        ""AccountNumber"": ""000000042404"",
                        ""GeoNumber"": ""A0230004900"",
                        ""AssessedName"": ""GONZALES FELIPE & FRANCES""
                    },
                    {
                        ""AccountNumber"": ""000000012667"",
                        ""GeoNumber"": ""37000018500"",
                        ""AssessedName"": ""CORONADO YVONNE RENEE""
                    },
                    {
                        ""AccountNumber"": ""000000062604"",
                        ""GeoNumber"": ""23900002800"",
                        ""AssessedName"": ""CORONADO YVONNE RENEE""
                    },
                    {
                        ""AccountNumber"": ""000000076176"",
                        ""GeoNumber"": ""32000015900"",
                        ""AssessedName"": ""METHOUCELA NITBASHIRIZIGO & IRANKUNDA JOSIANE""
                    },
                    {
                        ""AccountNumber"": ""000000018890"",
                        ""GeoNumber"": ""32000024200"",
                        ""AssessedName"": ""KEY STANLEY G & MARGARET JUNE""
                    },
                    {
                        ""AccountNumber"": ""000000069575"",
                        ""GeoNumber"": ""37000010200"",
                        ""AssessedName"": ""GALVAN JOE & STELLA""
                    },
                    {
                        ""AccountNumber"": ""000001085097"",
                        ""GeoNumber"": ""37000037800"",
                        ""AssessedName"": ""ROCHA RODOLFO ET AL""
                    },
                    {
                        ""AccountNumber"": ""000000064741"",
                        ""GeoNumber"": ""04000002301"",
                        ""AssessedName"": ""SANCHEZ ALONZO & SARAH L""
                    },
                    {
                        ""AccountNumber"": ""000000064995"",
                        ""GeoNumber"": ""04000002500"",
                        ""AssessedName"": ""SANCHEZ JUAN ALONZO & SARA LOZANO""
                    },
                    {
                        ""AccountNumber"": ""000000073822"",
                        ""GeoNumber"": ""41900021500"",
                        ""AssessedName"": ""SANCHEZ JUAN ALONZO & SARA LOZANO""
                    },
                    {
                        ""AccountNumber"": ""000000010347"",
                        ""GeoNumber"": ""37000016700"",
                        ""AssessedName"": ""SILLER JOSUE""
                    },
                    {
                        ""AccountNumber"": ""000000049415"",
                        ""GeoNumber"": ""41900002700"",
                        ""AssessedName"": ""SALAZAR JOSE ANGEL""
                    },
                    {
                        ""AccountNumber"": ""000000066956"",
                        ""GeoNumber"": ""S7000003900"",
                        ""AssessedName"": ""SALAZAR JOSE ANGEL""
                    },
                    {
                        ""AccountNumber"": ""000000020548"",
                        ""GeoNumber"": ""70100078700"",
                        ""AssessedName"": ""JONES CAROLYN YUVONNE""
                    },
                    {
                        ""AccountNumber"": ""000000030637"",
                        ""GeoNumber"": ""46700005800"",
                        ""AssessedName"": ""MASTON LEWIS""
                    },
                    {
                        ""AccountNumber"": ""000000031657"",
                        ""GeoNumber"": ""46700006600"",
                        ""AssessedName"": ""MASTON LEWIS""
                    },
                    {
                        ""AccountNumber"": ""000000072731"",
                        ""GeoNumber"": ""75100014600"",
                        ""AssessedName"": ""MASTON LEWIS & BILLIE FIELDS""
                    },
                    {
                        ""AccountNumber"": ""000000046245"",
                        ""GeoNumber"": ""75100046600"",
                        ""AssessedName"": ""Confidential Owner""
                    },
                    {
                        ""AccountNumber"": ""000000012596"",
                        ""GeoNumber"": ""68400005900"",
                        ""AssessedName"": ""THACKER FRANK""
                    },
                    {
                        ""AccountNumber"": ""000000028680"",
                        ""GeoNumber"": ""26800100400"",
                        ""AssessedName"": ""THACKER FRANK & DORIS""
                    },
                    {
                        ""AccountNumber"": ""000000059824"",
                        ""GeoNumber"": ""05500030400"",
                        ""AssessedName"": ""THACKER FRANK & DORIS""
                    },
                    {
                        ""AccountNumber"": ""000000026967"",
                        ""GeoNumber"": ""60100032100"",
                        ""AssessedName"": ""PORTILLO CELSA DEBORAH""
                    },
                    {
                        ""AccountNumber"": ""000000044949"",
                        ""GeoNumber"": ""64900009800"",
                        ""AssessedName"": ""SCARBOROUGH CRYSTAL CHEYENNE""
                    },
                    {
                        ""AccountNumber"": ""000000015990"",
                        ""GeoNumber"": ""31000000200"",
                        ""AssessedName"": ""VILLANUEVA LUIS & BLANCA""
                    },
                    {
                        ""AccountNumber"": ""000000073073"",
                        ""GeoNumber"": ""39000002500"",
                        ""AssessedName"": ""WESSELS ROBERT JAMES SR""
                    },
                    {
                        ""AccountNumber"": ""000001006303"",
                        ""GeoNumber"": ""S7000003900"",
                        ""AssessedName"": ""GONZALES AURORA""
                    },
                    {
                        ""AccountNumber"": ""000000032483"",
                        ""GeoNumber"": ""53600004800"",
                        ""AssessedName"": ""HUBBARD CURTIS""
                    },
                    {
                        ""AccountNumber"": ""000000041966"",
                        ""GeoNumber"": ""53600012100"",
                        ""AssessedName"": ""STOKES YOLANDA""
                    },
                    {
                        ""AccountNumber"": ""000000072808"",
                        ""GeoNumber"": ""68400000200"",
                        ""AssessedName"": ""PHILLIPS PATRICIA JANE HATCHETT""
                    },
                    {
                        ""AccountNumber"": ""000000071183"",
                        ""GeoNumber"": ""69500010900"",
                        ""AssessedName"": ""CASTILLO ARMANDO A & LINDA C""
                    },
                    {
                        ""AccountNumber"": ""000000026932"",
                        ""GeoNumber"": ""59700013400"",
                        ""AssessedName"": ""MOLINA RAFAEL""
                    },
                    {
                        ""AccountNumber"": ""000000027055"",
                        ""GeoNumber"": ""59700013500"",
                        ""AssessedName"": ""MOLINA RAFAEL""
                    },
                    {
                        ""AccountNumber"": ""000000034848"",
                        ""GeoNumber"": ""59700019200"",
                        ""AssessedName"": ""KIMES DORIS E""
                    },
                    {
                        ""AccountNumber"": ""000000054009"",
                        ""GeoNumber"": ""18625007000"",
                        ""AssessedName"": ""CARLTON TAMMY""
                    },
                    {
                        ""AccountNumber"": ""000000088807"",
                        ""GeoNumber"": ""Z8812129204"",
                        ""AssessedName"": ""CARLTON TAMMY""
                    },
                    {
                        ""AccountNumber"": ""000000014644"",
                        ""GeoNumber"": ""05500048100"",
                        ""AssessedName"": ""RAY DELORES""
                    },
                    {
                        ""AccountNumber"": ""000000022457"",
                        ""GeoNumber"": ""48200030300"",
                        ""AssessedName"": ""SANCHEZ ROSA G & GONZALES ANGEL""
                    },
                    {
                        ""AccountNumber"": ""000000048216"",
                        ""GeoNumber"": ""26800115400"",
                        ""AssessedName"": ""LEHR RAYMOND""
                    },
                    {
                        ""AccountNumber"": ""000000028441"",
                        ""GeoNumber"": ""59000020000"",
                        ""AssessedName"": ""KOONSMAN KENDLE DALE""
                    },
                    {
                        ""AccountNumber"": ""000000046958"",
                        ""GeoNumber"": ""29400001900"",
                        ""AssessedName"": ""MASON SHIRLEY ANN SMITH""
                    },
                    {
                        ""AccountNumber"": ""000000046198"",
                        ""GeoNumber"": ""53000013600"",
                        ""AssessedName"": ""DEGNAN THOMAS E""
                    },
                    {
                        ""AccountNumber"": ""000000066571"",
                        ""GeoNumber"": ""40400037600"",
                        ""AssessedName"": ""WILLIAMS MARCELIA""
                    },
                    {
                        ""AccountNumber"": ""000000044908"",
                        ""GeoNumber"": ""43700005700"",
                        ""AssessedName"": ""SERRANO PATRICIA""
                    },
                    {
                        ""AccountNumber"": ""000000013131"",
                        ""GeoNumber"": ""26800088000"",
                        ""AssessedName"": ""WARREN MICHAEL D & PAULA D""
                    },
                    {
                        ""AccountNumber"": ""000000068510"",
                        ""GeoNumber"": ""42100000400"",
                        ""AssessedName"": ""GONZALES ELENA CORONADO""
                    },
                    {
                        ""AccountNumber"": ""000000040413"",
                        ""GeoNumber"": ""59489017800"",
                        ""AssessedName"": ""AYOTTE BRIAN""
                    },
                    {
                        ""AccountNumber"": ""000000076247"",
                        ""GeoNumber"": ""61500004200"",
                        ""AssessedName"": ""HULTZ RANDALL KEITH""
                    },
                    {
                        ""AccountNumber"": ""000000048143"",
                        ""GeoNumber"": ""63800000300"",
                        ""AssessedName"": ""RATCLIFF PATSY ET AL""
                    },
                    {
                        ""AccountNumber"": ""000000040956"",
                        ""GeoNumber"": ""62440003500"",
                        ""AssessedName"": ""SERRANO ALICIA ANJELICA""
                    },
                    {
                        ""AccountNumber"": ""000000058460"",
                        ""GeoNumber"": ""13500033300"",
                        ""AssessedName"": ""NAPIER RUBY A""
                    },
                    {
                        ""AccountNumber"": ""000000040686"",
                        ""GeoNumber"": ""67150001100"",
                        ""AssessedName"": ""LERMA MICHELLE & JOSE LERMA""
                    },
                    {
                        ""AccountNumber"": ""000000033163"",
                        ""GeoNumber"": ""1411004301600"",
                        ""AssessedName"": ""DUKE DENNIS M ESTATE & SHARON KAY""
                    },
                    {
                        ""AccountNumber"": ""000000056462"",
                        ""GeoNumber"": ""22000000300"",
                        ""AssessedName"": ""RABON ELIZABETH L""
                    },
                    {
                        ""AccountNumber"": ""000000981256"",
                        ""GeoNumber"": ""08700013100"",
                        ""AssessedName"": ""HAWKS WESLEY D & SHERRY""
                    },
                    {
                        ""AccountNumber"": ""000000107470"",
                        ""GeoNumber"": ""R8425001400"",
                        ""AssessedName"": ""HAWKS WESLEY D & SHERRY K""
                    },
                    {
                        ""AccountNumber"": ""000000072698"",
                        ""GeoNumber"": ""61130006400"",
                        ""AssessedName"": ""HAWKS WES & SHERRY""
                    },
                    {
                        ""AccountNumber"": ""000000994256"",
                        ""GeoNumber"": ""63685009700"",
                        ""AssessedName"": ""HAWKS WES & SHERRY""
                    },
                    {
                        ""AccountNumber"": ""000000064166"",
                        ""GeoNumber"": ""A0896001900"",
                        ""AssessedName"": ""SHOWCASE CONSTRUCTION LLC""
                    },
                    {
                        ""AccountNumber"": ""000000024983"",
                        ""GeoNumber"": ""69100009200"",
                        ""AssessedName"": ""CHEUNG NAVEJAS JENNIFER""
                    },
                    {
                        ""AccountNumber"": ""000000056253"",
                        ""GeoNumber"": ""62425003500"",
                        ""AssessedName"": ""NAVEJAS EMMANUEL""
                    },
                    {
                        ""AccountNumber"": ""000000125177"",
                        ""GeoNumber"": ""18250000300"",
                        ""AssessedName"": ""NAVEJAS EMMANUEL & JENNIFER""
                    },
                    {
                        ""AccountNumber"": ""000000023164"",
                        ""GeoNumber"": ""32000027500"",
                        ""AssessedName"": ""FIEDLER PAM""
                    },
                    {
                        ""AccountNumber"": ""000000107317"",
                        ""GeoNumber"": ""62555000100"",
                        ""AssessedName"": ""LARA JOE DAVID & MONA GAYLE""
                    },
                    {
                        ""AccountNumber"": ""000000024424"",
                        ""GeoNumber"": ""22960000700"",
                        ""AssessedName"": ""CAMMELL LLC""
                    },
                    {
                        ""AccountNumber"": ""000000106279"",
                        ""GeoNumber"": ""54125001800"",
                        ""AssessedName"": ""CAMMELL LLC""
                    },
                    {
                        ""AccountNumber"": ""000000106353"",
                        ""GeoNumber"": ""54125009200"",
                        ""AssessedName"": ""CAMMELL LLC""
                    },
                    {
                        ""AccountNumber"": ""000000057245"",
                        ""GeoNumber"": ""28820005200"",
                        ""AssessedName"": ""WEEKS SHERRY D""
                    },
                    {
                        ""AccountNumber"": ""000000015778"",
                        ""GeoNumber"": ""41000000300"",
                        ""AssessedName"": ""STOKES REBECCA""
                    },
                    {
                        ""AccountNumber"": ""000000053357"",
                        ""GeoNumber"": ""50700001300"",
                        ""AssessedName"": ""STOKES REBECCA""
                    },
                    {
                        ""AccountNumber"": ""000000056208"",
                        ""GeoNumber"": ""64730006600"",
                        ""AssessedName"": ""STOKES REBECCA""
                    },
                    {
                        ""AccountNumber"": ""000000032152"",
                        ""GeoNumber"": ""A0187008500"",
                        ""AssessedName"": ""STOKES REBECCA PORTILLO""
                    },
                    {
                        ""AccountNumber"": ""000000089095"",
                        ""GeoNumber"": ""Z8812530300"",
                        ""AssessedName"": ""POWERS MIKEL""
                    },
                    {
                        ""AccountNumber"": ""000000102558"",
                        ""GeoNumber"": ""A0236016300"",
                        ""AssessedName"": ""POWERS MIKEL""
                    }
                ],
                ""CurrentYearRequirement"": ""must"",
                ""HoldKeys"": [
                    ""PayoutAgreement"",
                    ""HomesteadPayout""
                ],
                ""NonDelinquent"": ""exclude"",
                ""PropertyTypes"": [
                    ""real"",
                    ""personal"",
                    ""oil"",
                    ""mobilehome"",
                    ""other"",
                    ""unknown""
                ],
                ""YearRangeFrom"": null,
                ""YearRangeTo"": null,
                ""TaxRecordFilterType"": ""all"",
                ""AmountDueRangeFrom"": 0,
                ""AmountDueRangeTo"": null,
                ""SelectSubjurisdictions"": true,
                ""CannotOweAnyTaxesBefore"": null,
                ""CannotOweAnyTaxesAfter"": null,
                ""MostRecentTaxesMustBeAfter"": null,
                ""RealPropertyTypeCannotOweAnyTaxesBefore"": null,
                ""RealPropertyTypeMostRecentTaxesMustBeAfter"": null,
                ""PersonalPropertyTypeCannotOweAnyTaxesBefore"": null,
                ""PersonalPropertyTypeMostRecentTaxesMustBeAfter"": null,
                ""OilPropertyTypeCannotOweAnyTaxesBefore"": null,
                ""OilPropertyTypeMostRecentTaxesMustBeAfter"": null,
                ""OtherPropertyTypeCannotOweAnyTaxesBefore"": null,
                ""OtherPropertyTypeMostRecentTaxesMustBeAfter"": null,
                ""UnknownPropertyTypeCannotOweAnyTaxesBefore"": null,
                ""UnknownPropertyTypeMostRecentTaxesMustBeAfter"": null,
                ""MobileHomePropertyTypeCannotOweAnyTaxesBefore"": null,
                ""MobileHomePropertyTypeMostRecentTaxesMustBeAfter"": null,
                ""SubjurisdictionKeys"": [
                    ""L221AD_000"",
                    ""L221AD_101"",
                    ""L221AD_102"",
                    ""L221AD_103"",
                    ""L221AD_104"",
                    ""L221AD_105"",
                    ""L221AD_106"",
                    ""L221AD_107"",
                    ""L221AD_108"",
                    ""L221AD_20"",
                    ""L221AD_201"",
                    ""L221AD_901"",
                    ""L221AD_904"",
                    ""L221AD_905"",
                    ""L221AD_906"",
                    ""L221AD_911"",
                    ""L221AD_912"",
                    ""L221AD_BP4"",
                    ""L221AD_CE2"",
                    ""L221AD_CED"",
                    ""L221AD_EWD"",
                    ""L221AD_SOT"",
                    ""L221AD_UPP"",
                    ""L221AD_VWD"",
                    ""L221AD_WIN"",
                    ""L221AD_WLY""
                ],
                ""CalculationMonth"": 5,
                ""CalculationYear"": 2024,
                ""InvalidNames"": ""exclude"",
                ""QuarterPayType"": ""accounts"",
                ""QuarterPays"": ""exclude"",
                ""QuarterPayAccounts"": null,
                ""HalfPayType"": ""taxrecords"",
                ""HalfPays"": ""exclude"",
                ""InsolventTaxRecords"": ""exclude"",
                ""CanceledTaxRecords"": ""exclude"",
                ""PaidTaxRecords"": ""exclude"",
                ""OutputDirectory"": ""C:\\WebSites\\SuitSystem.Web\\Files\\MassMail\\L221AD"",
                ""BatchKey"": ""sragsdale_SHKKLQ"",
                ""AlteringUserLoginName"": ""sragsdale"",
                ""DataLoadEvent"": {
                    ""DataLoadDate"": ""2024-04-08T00:00:00.0000000"",
                    ""FileDate"": ""2024-04-08T00:00:00.0000000"",
                    ""DataloadKey"": ""L221AD_20240409_125521"",
                    ""FileName"": ""L221AD4D"",
                    ""DisplayName"": ""04/08/2024 : L221AD4D""
                },
                ""RequireExcludeAccountsWithSelectedSubjurisdictions"": null,
                ""RequireExcludeAccountsSubjurisdictionKeys"": [],
                ""FileFormat"": ""csg""
            }
        }
    ],
    ""Files"": null,
    ""IncludeCorrectionNotice"": false,
    ""JobCompleteDate"": null,
    ""JurisdictionCode"": ""L221AD"",
    ""LetterDate"": ""2024-05-24T00:00:00.0000000"",
    ""LetterHeadAddress"": {
        ""AddressType"": null,
        ""AddressAddDate"": null,
        ""ChangedByLoginName"": null,
        ""CareOf"": null,
        ""City"": ""Abilene"",
        ""EffectiveDate"": null,
        ""ReturnDate"": null,
        ""ReturnType"": null,
        ""ReturnedByLoginName"": null,
        ""State"": ""tx"",
        ""Street"": ""P.O. Box 3018"",
        ""ZipCode"": ""79604"",
        ""ZipPlus"": ""3018"",
        ""IsValid"": true,
        ""Hash"": -223798882,
        ""HashString"": ""AT:\r\nCO:\r\nS:P.O. BOX 3018\r\nC:ABILENE\r\nS:TX\r\nZC:79604\r\nZP:3018\r\n""
    },
    ""LetterPhone"": ""(325) 676-9381, ext. 3"",
    ""LetterTemplate"": ""defaultpayout"",
    ""MassMailTemplate"": ""Letter Report.rtf"",
    ""Number"": ""L221AD_20240523_0926"",
    ""NumberOfMonths"": 2,
    ""ReportComments"": null,
    ""RequestDate"": ""2024-05-23T14:26:22.4938818Z"",
    ""RequestingUserLoginName"": ""sragsdale"",
    ""ReturnAddress"": {
        ""AddressType"": null,
        ""AddressAddDate"": null,
        ""ChangedByLoginName"": null,
        ""CareOf"": null,
        ""City"": ""Abilene"",
        ""EffectiveDate"": null,
        ""ReturnDate"": null,
        ""ReturnType"": null,
        ""ReturnedByLoginName"": null,
        ""State"": ""tx"",
        ""Street"": ""P.O. Box 1800"",
        ""ZipCode"": ""79604"",
        ""ZipPlus"": ""1800"",
        ""IsValid"": true,
        ""Hash"": -1631375074,
        ""HashString"": ""AT:\r\nCO:\r\nS:P.O. BOX 1800\r\nC:ABILENE\r\nS:TX\r\nZC:79604\r\nZP:1800\r\n""
    },
    ""SelectedSubjurisdictionKeys"": [
        ""L221AD_000"",
        ""L221AD_101"",
        ""L221AD_102"",
        ""L221AD_103"",
        ""L221AD_104"",
        ""L221AD_105"",
        ""L221AD_106"",
        ""L221AD_107"",
        ""L221AD_108"",
        ""L221AD_20"",
        ""L221AD_201"",
        ""L221AD_901"",
        ""L221AD_904"",
        ""L221AD_905"",
        ""L221AD_906"",
        ""L221AD_911"",
        ""L221AD_912"",
        ""L221AD_BP4"",
        ""L221AD_CE2"",
        ""L221AD_CED"",
        ""L221AD_EWD"",
        ""L221AD_SOT"",
        ""L221AD_UPP"",
        ""L221AD_VWD"",
        ""L221AD_WIN"",
        ""L221AD_WLY""
    ],
    ""TaxCodeDate"": null,
    ""TaxCodeYear"": null,
    ""UpdateCompleteDate"": null,
    ""WorkOrderType"": ""DelinquentNotice"",
    ""DeliveryPoint"": ""00"",
    ""CheckDigit"": null,
    ""TaxRecordFilterType"": ""all"",
    ""CurrentYearRequirement"": ""must"",
    ""HalfPay"": ""exclude"",
    ""HalfPayType"": ""taxrecords"",
    ""QuarterPay"": ""exclude"",
    ""QuarterPayType"": ""accounts"",
    ""IncludeQuarterPayAccounts"": false,
    ""HoldKeys"": [
        ""PayoutAgreement"",
        ""HomesteadPayout""
    ],
    ""IncludeBankruptcyAccounts"": false,
    ""ActiveSuits"": ""include"",
    ""Judgments"": ""include"",
    ""FilterTaxRecordsStartYear"": null,
    ""FilterTaxRecordsEndYear"": null,
    ""SpecificYearSelection"": false,
    ""PriorYearRequirement"": ""must"",
    ""PropertyAccountTypes"": [
        ""real"",
        ""personal"",
        ""oil"",
        ""mobilehome"",
        ""other"",
        ""unknown""
    ],
    ""IncludeNonDelinquentTaxRecords"": false,
    ""IncludeNotSubjectToAttorneyFees"": false,
    ""CurrentYear"": 2023,
    ""Returns"": ""exclude"",
    ""IncludeInvalidNames"": false,
    ""LetterName"": ""Central Appraisal District of Taylor County"",
    ""PayName"": ""Central Appraisal District of Taylor County"",
    ""PaymentInfo"": null,
    ""CreditCardStatement"": ""If you would like to pay by credit card, please visit www.taylor-cad.org or call 1(844) 463-8917. There will be a nominal fee charged for this service."",
    ""PayInPersonStatement"": null,
    ""SpecialParagraph1"": null,
    ""SpecialParagraph2"": null,
    ""TaxAmountGreaterThan"": 5,
    ""NumberOfAccountsPerLetter"": 20,
    ""NumberOfLettersPerEnvelope"": 4,
    ""JurisdictionName"": ""Taylor Co Cent.Appr.Dist."",
    ""HasFirstRun"": true,
    ""CannotOweAnyTaxesBefore"": null,
    ""CannotOweAnyTaxesAfter"": null,
    ""MostRecentTaxesMustBeAfter"": null,
    ""RealPropertyTypeCannotOweAnyTaxesBefore"": null,
    ""RealPropertyTypeMostRecentTaxesMustBeAfter"": null,
    ""PersonalPropertyTypeCannotOweAnyTaxesBefore"": null,
    ""PersonalPropertyTypeMostRecentTaxesMustBeAfter"": null,
    ""OilPropertyTypeCannotOweAnyTaxesBefore"": null,
    ""OilPropertyTypeMostRecentTaxesMustBeAfter"": null,
    ""OtherPropertyTypeCannotOweAnyTaxesBefore"": null,
    ""OtherPropertyTypeMostRecentTaxesMustBeAfter"": null,
    ""UnknownPropertyTypeCannotOweAnyTaxesBefore"": null,
    ""UnknownPropertyTypeMostRecentTaxesMustBeAfter"": null,
    ""MobileHomePropertyTypeCannotOweAnyTaxesBefore"": null,
    ""MobileHomePropertyTypeMostRecentTaxesMustBeAfter"": null,
    ""WorkOrderFileCount"": 0,
    ""RequireExcludeAccountsWithSelectedSubjurisdictions"": null,
    ""RequireExcludeAccountsSubjurisdictionKeys"": [],
    ""@metadata"": {
        ""@collection"": ""WorkOrder"",
        ""Raven-Clr-Type"": ""SuitSystem.Core.Service.CaseIndexWindowsService.Domain.RavenWorkOrder, SuitSystem.Core""
    }
}";

    }
}