using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.BatchControllerTests
{
    [TestFixture]
    public class When_asked_to_AssignBatchesToUser : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_be_able_to_assign_a_batch_to_someone_else()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBatchesControllerWrapper.Create(model);
            saveResult.Alert.IsSuccess().ShouldBeTrue(() => saveResult.Alert.Text);

            var originalBatch = saveResult.Items.First();

            var identifier = originalBatch.Id;
            identifier.ShouldNotBeNull();

            var users = SubcutaneousUsersControllerWrapper.List().Items;
            users.Count.ShouldBeGreaterThan(0);
            var user = users[new Random().Next(users.Count)];
            user.ShouldNotBeNull();
            var request = new AssignBatchesToUserAngular.Request
            {
                BatchIds = new List<string>{identifier},
                Comment = "Test",
                UserKey = user.Key
            };
            var assigned = SubcutaneousBatchesControllerWrapper.AssignBatchesToUser(request);
            assigned.Alert.IsSuccess().ShouldBeTrue(() => assigned.Alert.Text);
            assigned.Alert.Text.ShouldStartWith("Batch was assigned to ");

            var updatedBatch = assigned.Items.First();
            updatedBatch.OwnerLoginName.ShouldBeEqualTo(user.Key);
        }

        [Test][Retry(2)]
        public void Given_no_batch_ids__Should_get_an_error_alert()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBatchesControllerWrapper.Create(model);
            saveResult.Alert.IsSuccess().ShouldBeTrue(() => saveResult.Alert.Text);

            var originalBatch = saveResult.Items.First();

            var identifier = originalBatch.Id;
            identifier.ShouldNotBeNull();

            var users = SubcutaneousUsersControllerWrapper.List().Items;
            users.Count.ShouldBeGreaterThan(0);
            var user = users[new Random().Next(users.Count)];
            user.ShouldNotBeNull();
            var request = new AssignBatchesToUserAngular.Request
            {
                BatchIds = new List<string>(),
                Comment = "Test",
                UserKey = user.Key
            };
            SubcutaneousBatchesControllerWrapper.AssignBatchesToUser(request, AssignBatchesToUserAngular.Error_PleaseChooseOneOrMoreBatches, false);
        }

        [Test][Retry(2)]
        public void Given_no_user__Should_get_an_error_alert()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBatchesControllerWrapper.Create(model);
            saveResult.Alert.IsSuccess().ShouldBeTrue(() => saveResult.Alert.Text);

            var originalBatch = saveResult.Items.First();

            var identifier = originalBatch.Id;
            identifier.ShouldNotBeNull();

            var users = SubcutaneousUsersControllerWrapper.List().Items;
            users.Count.ShouldBeGreaterThan(0);
            var user = users[new Random().Next(users.Count)];
            user.ShouldNotBeNull();
            var request = new AssignBatchesToUserAngular.Request
            {
                BatchIds = new List<string> { identifier },
                Comment = "Test",
                // ReSharper disable once AssignNullToNotNullAttribute
                UserKey = null
            };
            SubcutaneousBatchesControllerWrapper.AssignBatchesToUser(request, AssignBatchesToUserAngular.Error_PleasePickAUser, false);
        }

        [Test][Retry(2)]
        public void Given_invalid_user__Should_get_an_error_alert()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBatchesControllerWrapper.Create(model);
            saveResult.Alert.IsSuccess().ShouldBeTrue(() => saveResult.Alert.Text);

            var originalBatch = saveResult.Items.First();

            var identifier = originalBatch.Id;
            identifier.ShouldNotBeNull();

            var users = SubcutaneousUsersControllerWrapper.List().Items;
            users.Count.ShouldBeGreaterThan(0);
            var user = users[new Random().Next(users.Count)];
            user.ShouldNotBeNull();
            var request = new AssignBatchesToUserAngular.Request
            {
                BatchIds = new List<string> { identifier },
                Comment = "Test",
                UserKey = Guid.NewGuid().ToString()
            };
            SubcutaneousBatchesControllerWrapper.AssignBatchesToUser(request, AssignBatchesToUserAngular.Error_PleasePickAnExistingUser, false);
        }
    }
}