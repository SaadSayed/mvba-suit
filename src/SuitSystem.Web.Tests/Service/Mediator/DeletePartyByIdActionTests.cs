using System.Threading.Tasks;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using Rhino.Mocks;

using StructureMap.AutoMocking;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class DeletePartyByIdActionTests
	{
        [TestFixture]
        [Ignore("manual")]
        public class When_asked_to_delete_a_party
		{
			private const string ErrorMessage = "Error!";
			private Alert _result;
			private DeleteSuitCasePartyByIdAngular _controller;
			private int _partyId;
			private Party _partyToBeDeleted;
			private IRepository _repository;
			private ISaveService _saveService;
			private IMediator _mediator;

			[SetUp]
			public void BeforeEachTest()
			{
				var automocker = new RhinoAutoMocker<DeleteSuitCasePartyByIdAngular>();
				_controller = automocker.ClassUnderTest;
				_mediator = automocker.Get<IMediator>();
				_repository = automocker.Get<IRepository>();
				_saveService = automocker.Get<ISaveService>();
			}

			[TearDown]
			public void AfterEachTest()
			{
				_repository.VerifyAllExpectations();
				_mediator.VerifyAllExpectations();
				_saveService.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_a_valid_party_id()
			{
				Test.Given(_controller)
					.When(Deleting_a_party)
					.With(A_valid_party_id)
					.Should(Return_a_success_message)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_invalid_party_id()
			{
				Test.Given(_controller)
					.When(Deleting_a_party)
					.With(An_invalid_party_id)
					.Should(Return_a_failure_message)
					.Verify();
			}

			private void A_valid_party_id()
			{
				_partyId = 6;
				_partyToBeDeleted = new Party
					{
						Id = _partyId,
						Case = new Case
							{
								Id = 1
							},
						PartyType = SuitCaseEntityType.Plaintiff
					};

				var notification = NotificationUtility.GetSuccessNotification("Success").ToAlert();

				_mediator.Expect(x => x.Send(new GetSuitCasePartyById.Request(_partyId))).IgnoreArguments().Return(Task.FromResult(_partyToBeDeleted));
				_saveService.Expect(x => x.Delete<Party>(_partyId)).Return(notification);
			}

			private void An_invalid_party_id()
			{
				_partyId = 10;
				_partyToBeDeleted = new Party
					{
						Id = 0,
						Case = new Case(),
						PartyType = SuitCaseEntityType.Plaintiff
				};
				var notification = NotificationUtility.GetErrorNotification(ErrorMessage).ToAlert();

				_mediator.Expect(x => x.Send(new GetSuitCasePartyById.Request(_partyId))).IgnoreArguments().Return(Task.FromResult(_partyToBeDeleted));
				_saveService.Expect(x => x.Delete<Party>(_partyId)).Return(notification);
			}

			private void Deleting_a_party()
			{
				_result = _controller.Delete(_partyToBeDeleted);
			}

			private void Return_a_failure_message()
			{
				_result.Text.ShouldBeEqualTo(ErrorMessage);
			}

			private void Return_a_success_message()
			{
				_result.Text.ShouldBeEqualTo($"{_partyToBeDeleted.PartyType.Description} was successfully deleted");
			}
		}
	}
}