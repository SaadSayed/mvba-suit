using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Defendants
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        [CanBeNull]
        private string _expectedMessage;
        private int _caseId;
        private int _defendantId;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _caseId = Common.CreateCase().Id;
        }

        [Test][Retry(2)]
        public void Given_a_valid_Defendant_id__should_delete_the_defendant_and_redirect_to_the_Case_details_page_with_a_success_message()
        {
            With_a_valid_defendant_id();
            When_deleting_a_defendant();
            Should_remove_the_defendant_from_case();
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Defendant_id__should_redirect_to_the_Case_details_page_with_a_failure_message()
        {
            With_an_invalid_defendant_id();
            When_deleting_a_defendant();
        }

        private void With_a_valid_defendant_id()
        {
            var defendantModel = new DefendantAngularModel
            {
                CaseId = _caseId,
                Capacity =
                {
                    SelectedValue = new DropDownListItemModel(Capacity.Lienholder.Key, null)
                },
                ServiceType =
                {
                    SelectedValue = new DropDownListItemModel(ServiceType.PersonalService.Key, null)
                }
            };
            Common.SetRequiredFields(defendantModel);
            var saveResult = SubcutaneousDefendantsControllerWrapper.Save(defendantModel);
            _defendantId = saveResult.Id;
        }

        private void With_an_invalid_defendant_id()
        {
            _defendantId = 10;
            _expectedMessage = "Unable to find Defendant with id '10'.";
        }

        private void When_deleting_a_defendant()
        {
            SubcutaneousDefendantsControllerWrapper.Delete(new DeleteDefendantByIdAngular.Request { Id = _defendantId.ToString() }, _expectedMessage, _expectedMessage is null, _expectedMessage is null ? 200 : 404);
        }

        private void Should_remove_the_defendant_from_case()
        {
            var @case = IoCUtility.GetInstance<IMediator>().GetSuitCase(_caseId);
            @case.Defendants.Any(x=>x.Id == _defendantId).ShouldBeFalse();
        }
    }

}