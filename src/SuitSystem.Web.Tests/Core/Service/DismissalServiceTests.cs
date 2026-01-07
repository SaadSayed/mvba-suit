using System.Threading.Tasks;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using Rhino.Mocks;

using StructureMap.AutoMocking;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Web.Tests.Core.Service
{
	[UsedImplicitly]
	public class DismissalServiceTests
	{
		[TestFixture]
		public class When_asked_to_dismiss_a_case
		{
			private Case _case;
			private int _caseId;
			private DismissSuitCase _dismissalService;
			private Alert _alert;
			private IRepository _repository;
			private ISaveService _saveService;
			private IMediator _mediator;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<DismissSuitCase>();
				_repository = mocker.Get<IRepository>();
				_saveService = mocker.Get<ISaveService>();
				_mediator = mocker.Get<IMediator>();
				_dismissalService = mocker.ClassUnderTest;
			}

			[TearDown]
			public void AfterEachTest()
			{
				_repository.VerifyAllExpectations();
				_saveService.VerifyAllExpectations();
				_mediator.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_Dismiss_set_false()
			{
				Test.Given(_dismissalService)
					.When(Asked_to_dismiss_case)
					.With(Dismiss_set_to_false)
					.Expect(Update_the_Case)
					.Should(Dismiss_the_Case)
					.Verify();
			}

			private void Asked_to_dismiss_case()
			{
				_alert = _dismissalService.Dismiss(_case);
			}

			private void Dismiss_set_to_false()
			{
				_caseId = 1;
				_case = new Case
					{
						Id = _caseId,
						Inactive = false
					};

				_alert = Alert.Empty();
			}

			private void Dismiss_the_Case()
			{
				_alert.IsSuccess().ShouldBeTrue();
				_mediator.AssertWasCalled(x => x.Send(new SaveSuitCaseToSqlServer.Request(_case)), x=>x.IgnoreArguments().Return(Task.FromResult(Alert.Empty())));
			}

			private void Update_the_Case()
			{
				_mediator.Expect(x => x.Send(new SaveSuitCaseToSqlServer.Request(_case))).IgnoreArguments().Return(Task.FromResult(_alert));
			}
		}
	}
}