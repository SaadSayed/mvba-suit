using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.DocumentModelMappers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Models.DocumentModelMappers
{
	[UsedImplicitly]
	public class MapSelectedAttorneysTests
	{
		[TestFixture]
		public class When_asked_to_map : SubcutaneousIntegrationTestBase
		{
			private NonMvbaAttorney _attorney;
			private Case _case;
			private MapSelectedAttorneys _converter;
			private LetterModel _letterModel;
			private IRepository _repository;
			private TemplateAggregateListContainer _templateAggregateListContainer;

			[Test][Retry(2)]
			public void Given_an_attorney_associated_with_multiple_defendants_on_different_answers()
			{
				Test.Verify(
					with_a_selected_Attorney,
					that_is_associated_with_Answers_for_multiple_Defendants_on_different_answers,
					when_asked_to_convert,
					should_not_duplicate_the_Defendants
					);
			}

			[Test][Retry(2)]
			public void Given_an_attorney_associated_with_multiple_defendants_on_same_answer()
			{
				Test.Verify(
					with_a_selected_Attorney,
					that_is_associated_with_Answers_for_multiple_Defendants_on_same_answer,
					when_asked_to_convert,
					should_not_duplicate_the_Defendants
					);
			}

			protected override void Before_Each_Test()
			{
				_repository = Wrappers.Subcutaneous.Repository;
				_letterModel = new LetterModel();
				_case = new Case();
				_repository.Save(_case);

				_letterModel.Cases.Add(_case.Id);

				_converter = IoCUtility.GetInstance<MapSelectedAttorneys>();
				_templateAggregateListContainer = new TemplateAggregateListContainer();

				base.Before_Each_Test();
			}

			private void should_not_duplicate_the_Defendants()
			{
				_templateAggregateListContainer.SelectedCaseAttorneys.First().Defendants.GroupBy(x => x.Id).Any(x => x.Count() > 1).ShouldBeFalse();
			}

			private void that_is_associated_with_Answers_for_multiple_Defendants_on_different_answers()
			{
				// add an answer to the case
				var answer1 = new Answer
					{
						Attorney = _attorney,
						AnswerDate = new DateTime(2011, 5, 19),
						Case = _case
					};
				_repository.Save(answer1);

				// add a second answer to the case
				var answer2 = new Answer
					{
						Attorney = _attorney,
						AnswerDate = new DateTime(2011, 5, 20),
						Case = _case
					};
				_repository.Save(answer2);

				// add a defendant to the case
				var defendant1 = new Defendant
					{
						Name = "Bob"
					};
                    _case.Defendants.Add(defendant1);
                _repository.Save(defendant1);

				// associate it with the first answer
				defendant1.Answers.Add(answer1);
				answer1.Defendants.Add(defendant1);

				// add another defendant to the case
				var defendant2 = new Defendant
					{
						Name = "John"
					};
                    _case.Defendants.Add(defendant2);
                _repository.Save(defendant2);

				// associate it with the first answer
				answer1.Defendants.Add(defendant2);
				defendant2.Answers.Add(answer1);

				// associate it with the second answer
				answer2.Defendants.Add(defendant2);
				defendant2.Answers.Add(answer2);
			}

			private void that_is_associated_with_Answers_for_multiple_Defendants_on_same_answer()
			{
				// add an answer to the case
				var answer = new Answer
					{
						Attorney = _attorney,
						Case = _case
					};
				_repository.Save(answer);

				// add a defendant to the case
				var defendant1 = new Defendant
					{
						Name = "Bob"
					};
                _case.Defendants.Add(defendant1);
                _repository.Save(defendant1);

				// associate it with the answer
				defendant1.Answers.Add(answer);
				answer.Defendants.Add(defendant1);

				// add another defendant to the case
				var defendant2 = new Defendant
					{
						Name = "John"
					};
                _case.Defendants.Add(defendant2);
				_repository.Save(defendant2);

				// associate it with the answer
				answer.Defendants.Add(defendant2);
				defendant2.Answers.Add(answer);
			}

			private void when_asked_to_convert()
			{
				_converter.Map(_letterModel, _templateAggregateListContainer);
			}

			private void with_a_selected_Attorney()
			{
				_attorney = new NonMvbaAttorney
					{
						BarNumber = "A6",
						Name = "Bob"
					};
				_letterModel.SelectedAttorneys.Add( new CaseAttorney.CaseAttorneyKey(_attorney, _case).ToString());
			}
		}
	}
}