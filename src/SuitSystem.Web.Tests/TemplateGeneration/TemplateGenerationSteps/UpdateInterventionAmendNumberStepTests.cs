using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using Rhino.Mocks;

using StructureMap.AutoMocking;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class UpdateInterventionAmendNumberStepTests
	{
		[TestFixture]
		public class When_asked_to_execute_the_step
		{
			private const int AmendNumber = 1;
			private Alert _alert;
			private DocumentGenerationStepResult _result;
			private SelectedData _selectedData;
			private UpdateInterventionAmendNumberStep _step;
			private TemplateData _templateData;
			private IMediator _mediator;

			[SetUp]
			public void BeforeEachTest()
			{
				_selectedData = new SelectedData
				{
					DocumentType = DocumentType.PleaOfIntervention,
					Case = new Case(),
					Defendants = new List<Defendant>(),
					Tracts = new List<Tract>()
				};

				var mocker = new RhinoAutoMocker<UpdateInterventionAmendNumberStep>();
				_step = mocker.ClassUnderTest;
				_templateData = new TemplateData();
				_mediator = mocker.Get<IMediator>();
			}

			[TearDown]
			public void AfterEachTest()
			{
				_mediator.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_a_case_that_has_been_filed_and_Generate_All_set_to_true()
			{
				Test.Given(_step)
					.When(Asked_to_update_amend_number)
					.With(Case_that_has_been_filed_and_Generate_All_set_to_true)
					.Expect(Save_the_case_with_new_amend_number)
					.Should(Update_the_amend_number_on_case)
					.Should(Return_valid_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_that_has_not_been_filed_and_Generate_All_set_to_true()
			{
				Test.Given(_step)
					.When(Asked_to_update_amend_number)
					.With(Case_that_has_not_been_filed_and_Generate_All_set_to_true)
					.Should(Not_save_the_case_with_new_amend_number)
					.Should(Not_update_the_amend_number_on_case)
					.Should(Return_valid_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_amend_number_equal_to_template_data_amend_number()
			{
				Test.Given(_step)
					.When(Asked_to_update_amend_number)
					.With(Same_amend_number)
					.Should(Not_save_the_case_with_new_amend_number)
					.Should(Return_valid_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_amend_number_less_than_template_data_amend_number()
			{
				Test.Given(_step)
					.When(Asked_to_update_amend_number)
					.With(Updated_amend_number)
					.Expect(Save_the_case_with_new_amend_number)
					.Should(Update_Case_amend_number)
					.Should(Return_valid_notification)
					.Verify();
			}

			private void Asked_to_update_amend_number()
			{
				_result = _step.Execute(_templateData, _selectedData);
			}

			private void Case_that_has_been_filed_and_Generate_All_set_to_true()
			{
				_selectedData.Case = new Case
				{
					InterventionAmendNumber = AmendNumber,
					FileDate = DateTime.Now
				};
				_templateData = new TemplateData
				{
					InterventionAmendNumber = 2
				};
				_selectedData.GenerateAll = true;
				_alert = Alert.Empty();
			}

			private void Case_that_has_not_been_filed_and_Generate_All_set_to_true()
			{
				_selectedData.Case = new Case
				{
					InterventionAmendNumber = AmendNumber
				};
				_templateData = new TemplateData
				{
					InterventionAmendNumber = 2
				};
				_selectedData.GenerateAll = true;
				_alert = Alert.Empty();
			}

			private void Not_save_the_case_with_new_amend_number()
			{
				_mediator.AssertWasNotCalled(x => x.Send(new SaveSuitCaseToSqlServer.Request(_selectedData.Case)));
			}

			private void Not_update_the_amend_number_on_case()
			{
				_selectedData.Case.InterventionAmendNumber.ShouldBeEqualTo(AmendNumber);
			}

			private void Return_valid_notification()
			{
				_result.Result.IsValid.ShouldBeTrue();
			}

			private void Same_amend_number()
			{
				_selectedData.Case = new Case
				{
					InterventionAmendNumber = AmendNumber
				};
				_templateData = new TemplateData
				{
					InterventionAmendNumber = AmendNumber
				};
				_alert = Alert.Empty();
			}

			private void Save_the_case_with_new_amend_number()
			{
				_mediator.Expect(x => x.Send(new SaveSuitCaseToSqlServer.Request(_selectedData.Case))).IgnoreArguments().Return(Task.FromResult(_alert));
			}

			private void Update_Case_amend_number()
			{
				_selectedData.Case.InterventionAmendNumber.ShouldBeEqualTo(_templateData.InterventionAmendNumber);
			}

			private void Update_the_amend_number_on_case()
			{
				_selectedData.Case.InterventionAmendNumber.ShouldBeEqualTo(AmendNumber + 1);
			}

			private void Updated_amend_number()
			{
				_selectedData.Case = new Case
				{
					InterventionAmendNumber = AmendNumber
				};
				_templateData = new TemplateData
				{
					InterventionAmendNumber = 2
				};
				_alert = Alert.Empty();
			}
		}
	}
}