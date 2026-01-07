using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class JudgmentCaseTests
	{
		[TestFixture]
		public class When_asked_to_get_answers
		{
			private Defendant _defendant;
			private string _format;
			private SettingCase _settingCase;
			private List<string> _result;

			[SetUp]
			public void BeforeEachTest()
			{
				var @case = new Case
					            {
						            Id = 2,
						            CauseNumber = "C1234"
					            };
				_defendant = new Defendant
					             {
						             Id = 2,
						             Name = "D2"
					             };
				@case.Defendants.Add(_defendant);
				_settingCase = new SettingCase
					                {
						                Id = 2,
						                Case = @case
					                };
			}

			[Test][Retry(2)]
			public void Given_disclaimer_answer_with_Cite_by_Post_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(disclaimer_answer)
				    .With(cite_by_post)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_disclaimer_answer_with_Cite_by_Pub_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(disclaimer_answer)
				    .With(cite_by_pub)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_general_denial_answer_with_Cite_by_Post_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(general_denial_answer)
				    .With(cite_by_post)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_general_denial_answer_with_Cite_by_Pub_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(general_denial_answer)
				    .With(cite_by_pub)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_prose_answer_with_Cite_by_Post_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(prose_answer)
				    .With(cite_by_post)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_prose_answer_with_Cite_by_Pub_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(prose_answer)
				    .With(cite_by_pub)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_waiver_of_service_answer_with_Cite_by_Post_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(waiver_of_service_answer)
				    .With(cite_by_post)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_waiver_of_service_answer_with_Cite_by_Pub_defendant__should_so_indicate()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(waiver_of_service_answer)
				    .With(cite_by_pub)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Should_return_ad_litem_answer()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(ad_litem_answer)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Should_return_disclaimer_answer()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(disclaimer_answer)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Should_return_general_denial_answer()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(general_denial_answer)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Should_return_prose_answer()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(prose_answer)
				    .Should(Return_right_format)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Should_return_waiver_of_service_answer()
			{
				Test.Given(_settingCase)
				    .When(Asked_to_get_answer)
				    .With(waiver_of_service_answer)
				    .Should(Return_right_format)
				    .Verify();
			}

			private void Asked_to_get_answer()
			{
				_result = _settingCase.Case.DefendantAnswers;
			}

			private void Return_right_format()
			{
				_result.First().ShouldBeEqualTo(_format);
			}

			private void ad_litem_answer()
			{
				const string attorneyName = "John Doe";
				var answer = new Answer
					             {
						             Id = 3,
						             AnswerType = AnswerType.AdLitem,
						             AnswerDate = new DateTime(2012, 9, 27),
						             Attorney = new NonMvbaAttorney
							                        {
								                        Name = attorneyName
							                        }
					             };
				answer.Defendants.Add(_defendant);
				_defendant.Answers.Add(answer);
				_format = $"{attorneyName}, Attorney Ad Litem";
			}

			private void cite_by_post()
			{
				_defendant.ServiceType = ServiceType.CitationByPosting;
				_format += " (" + ServiceType.CitationByPosting.Description + ")";
			}

			private void cite_by_pub()
			{
				_defendant.ServiceType = ServiceType.CitationByPublication;
				_format += " (" + ServiceType.CitationByPublication.Description + ")";
			}

			private void disclaimer_answer()
			{
				const string attorneyName = "John Doe";
				var answer = new Answer
					             {
						             Id = 3,
						             AnswerType = AnswerType.Disclaimer,
						             AnswerDate = new DateTime(2012, 9, 27),
						             Attorney = new NonMvbaAttorney
							                        {
								                        Name = attorneyName
							                        }
					             };
				answer.Defendants.Add(_defendant);
				_defendant.Answers.Add(answer);
				_format = $"Disclaimer: {_defendant.Name}";
			}

			private void general_denial_answer()
			{
				const string attorneyName = "John Doe";
				var answer = new Answer
					             {
						             Id = 3,
						             AnswerType = AnswerType.GeneralDenial,
						             AnswerDate = new DateTime(2012, 9, 27),
						             Attorney = new NonMvbaAttorney
							                        {
								                        Name = attorneyName
							                        }
					             };
				answer.Defendants.Add(_defendant);
				_defendant.Answers.Add(answer);
				_format = $"{AnswerType.GeneralDenial.Description}: {answer.Attorney.Name}, {answer.Attorney.AttorneysForText} {_defendant.Name}";
			}

			private void prose_answer()
			{
				const string attorneyName = "John Doe";
				var answer = new Answer
					             {
						             Id = 3,
						             AnswerType = AnswerType.Prose,
						             AnswerDate = new DateTime(2012, 9, 27),
						             Attorney = new NonMvbaAttorney
							                        {
								                        Name = attorneyName
							                        }
					             };
				answer.Defendants.Add(_defendant);
				_defendant.Answers.Add(answer);
				_format = $"Pro se: {_defendant.Name}";
			}

			private void waiver_of_service_answer()
			{
				const string attorneyName = "John Doe";
				var answer = new Answer
					             {
						             Id = 3,
						             AnswerType = AnswerType.WaiverOfService,
						             AnswerDate = new DateTime(2012, 9, 27),
						             Attorney = new NonMvbaAttorney
							                        {
								                        Name = attorneyName
							                        }
					             };
				answer.Defendants.Add(_defendant);
				_defendant.Answers.Add(answer);
				_format = $"{AnswerType.WaiverOfService.Description}: {answer.Attorney.Name}, {answer.Attorney.AttorneysForText} {_defendant.Name}";
			}
		}
	}
}