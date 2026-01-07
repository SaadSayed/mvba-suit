using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class CaseAttorneyLookupTests
	{
		[TestFixture]
		public class When_asked_to_Populate_for_secondary_attorney : SubcutaneousIntegrationTestBase
		{
			private SelectedData _selectedData;
			private TemplateData _templateData;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.TemplateDataMappingSteps.Any(y=>typeof(INeedSecondaryAttorney) == y))
				};
			}

			private void Populate()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);
			}
			
			[Test][Retry(2)]
			public void Given_document_type_requires_secondary_attorney_and_secondary_attorney_is_selected__should_include_secondary_attorney()
			{
				_templateData.SecondaryAttorney = new Attorney { BarNumber = "x", Name = "Bob", Office = new Office{MailingAddress = new Address{Street = "700 Jeffrey Way", City = "Round Rock", State = State.Texas, ZipCode = "78664"}}};
				Populate();
				_selectedData.CaseAttorneyLookup.GetAllAttorneysInOrder().Any().ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_document_type_requires_secondary_attorney_and_secondary_attorney_is_NOT_selected__should_not_include_secondary_attorney()
			{
				Populate();
				_selectedData.CaseAttorneyLookup.GetAllAttorneysInOrder().Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_document_type_DOES_NOT_require_secondary_attorney_and_secondary_attorney_is_selected__should_not_include_secondary_attorney()
			{
				_templateData.SecondaryAttorney = new Attorney { BarNumber = "x", Name = "Bob" };
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.TemplateDataMappingSteps.All(y => typeof(INeedSecondaryAttorney) != y));
				Populate();
				_selectedData.CaseAttorneyLookup.GetAllAttorneysInOrder().Any().ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_document_type_DOES_NOT_require_secondary_attorney_and_secondary_attorney_is_NOT_selected__should_not_include_secondary_attorney()
			{
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.TemplateDataMappingSteps.All(y => typeof(INeedSecondaryAttorney) != y));
				Populate();
				_selectedData.CaseAttorneyLookup.GetAllAttorneysInOrder().Any().ShouldBeFalse();
			}
		}
		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_AttorneysForText_for_TaxWarrant : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_AttorneysForText_to_Defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_AttorneysForText_for_Intervention : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_AttorneysForText_to_Defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_AttorneysForText_for_Suit : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Suit
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_AttorneysForText_to_Defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("ATTORNEY AD LITEM");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_AttorneysForText_for_Suit : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Suit
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANT");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANT");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_AttorneysForText_to_Defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANTS");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_AttorneysForText_for_Intervention : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANT");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANT");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_AttorneysForText_to_Defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANTS");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_AttorneysForText_for_TaxWarrant : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANT");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_AttorneysForText_to_Defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANT");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_AttorneysForText_to_Defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for DEFENDANTS");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_PartiesRepresentedAsSentence_for_TaxWarrant : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_PartiesRepresentedAsSentence_toEMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_PartiesRepresentedAsSentence_for_Intervention : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_PartiesRepresentedAsSentence_for_Suit : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Suit
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_PartiesRepresentedAsSentence_for_Suit : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Suit
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_PartiesRepresentedAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedAsSentence_to__r2_and_d2()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("r2 and d2");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_PartiesRepresentedAsSentence_for_Intervention : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_PartiesRepresentedAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedAsSentence_to__r2_and_d2()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("r2 and d2");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_PartiesRepresentedAsSentence_for_TaxWarrant : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_PartiesRepresentedAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedAsSentence_to__rd_and_d2()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("r2 and d2");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_PartiesRepresentedWithIntervenorsAsSentence_for_TaxWarrant : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_toEMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_PartiesRepresentedWithIntervenorsAsSentence_for_Intervention : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_ad_litem_attorney_PartiesRepresentedWithIntervenorsAsSentence_for_Suit : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Suit
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.AdLitemAttorney = _externalAttorney.BarNumber;
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.AdLitem, ServiceType.CitationByPosting, addAnswers);
			}

			private void Populate(AnswerType answerType)
			{
				Populate(answerType, ServiceType.CitationByPosting);
			}

			private void Populate(ServiceType serviceType)
			{
				Populate(AnswerType.AdLitem, serviceType);
			}

			private void Populate(AnswerType answerType, ServiceType serviceType, bool addAnswers = true)
			{
				foreach (var p in _selectedData.Case.Defendants)
				{
					p.ServiceType = serviceType;
				}

				if (addAnswers)
				{
					var answer = new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case };
					foreach (var p in _selectedData.Case.Defendants)
					{
						answer.Defendants.Add(p);
					}

					_selectedData.Case.Answers.Add(answer);
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_not_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_ServiceType_is_not_CitationByPosting_or_CitationByPublication__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(ServiceType.CertifiedMail);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_types_does_not_include_ad_litem_in_signature__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => !x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys);
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_ad_litem_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.AdLitemAttorney = null;
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_PartiesRepresentedWithIntervenorsAsSentence_for_Suit : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Suit
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__r2_and_d2()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("r2 and d2");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_PartiesRepresentedWithIntervenorsAsSentence_for_Intervention : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__r2_and_d2()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("r2 and d2");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_defendant_attorney_PartiesRepresentedWithIntervenorsAsSentence_for_TaxWarrant : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;
			private NonMvbaAttorney _externalAttorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.GetAll().First(x => x.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
				};

				_externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				_templateData.DefendantAttorneys.Add(_externalAttorney.BarNumber);
			}

			private void Populate(bool addAnswers = true)
			{
				Populate(AnswerType.GeneralDenial, addAnswers);
			}

			private void Populate(AnswerType answerType, bool addAnswers = true)
			{
				if (addAnswers)
				{
					foreach (var p in _selectedData.Case.Defendants)
					{
						p.Answers.Add(new Answer { AnswerType = answerType, Attorney = _externalAttorney, Case = _selectedData.Case });
					}
				}

				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(_externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_defendants__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_no_answers__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_defendant_attorney_was_not_selected_by_user__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_templateData.DefendantAttorneys.Clear();
				Populate(false);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_attorney_info_is_not_valid__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_externalAttorney.Name = "";
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_Disclaimer__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.Disclaimer);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_defendant_but_AnswerType_is_AdLitem__should_not_add_attorney()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate(AnswerType.AdLitem);
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_active_defendant_and_one_inactive_defendant__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__d()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "di", Inactive = true });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("d");
			}

			[Test][Retry(2)]
			public void Given_two_active_defendants__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__rd_and_d2()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "r2" });
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d2" });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("r2 and d2");
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_active_defendant_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Defendants.Add(new Defendant { Name = "d" });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_their_party_attorney_AttorneysForText_for_TaxWarrant : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.TaxWarrant
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.Judgment
				};
			}

			private void Populate()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				var externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				foreach (var p in _selectedData.Case.Parties)
				{
					p.ClientSubjurisdiction =TestObjects.AnySubjurisdiction;
					p.ExternalAttorney = externalAttorney;
				}

				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_plaintiffs_or_intervenors__should_not_add_attorney()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "ei", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient, Inactive = true });
				_selectedData.Case.Parties.Add(new Party { Name = "fi", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient, Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_only_one_mvba_client_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_only_one_non_mvba_client_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_one_intervenor_and_one_non_client_intervenor__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENORS");
			}

			[Test][Retry(2)]
			public void Given_one_mvba_client_intervenor_and_one_non_client_plaintiff__should_set_AttorneysForText_to_Plaintiff_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFF AND INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_multiple_intervenors__should_set_AttorneysForText_to_Plaintiff_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFF AND INTERVENORS");
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_one_intervenor__should_set_AttorneysForText_to_Plaintiffs_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS AND INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_multiple_intervenors__should_set_AttorneysForText_to_Plaintiffs_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS AND INTERVENORS");
			}
		}

		[TestFixture]
		public class When_asked_for_their_party_attorney_AttorneysForText_for_Suit : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Suit
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.Judgment
				};
			}

			private void Populate()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				var externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				foreach (var p in _selectedData.Case.Parties)
				{
					p.ClientSubjurisdiction =TestObjects.AnySubjurisdiction;
					p.ExternalAttorney = externalAttorney;
				}

				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_plaintiffs_or_intervenors__should_not_add_attorney()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "ei", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient, Inactive = true });
				_selectedData.Case.Parties.Add(new Party { Name = "fi", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient, Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_only_one_actual_mvba_client_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_only_one_actual_non_mvba_client_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient, InterventionWasFiled = true });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_one_actual_intervenor_and_one_actual_non_client_intervenor__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient, InterventionWasFiled = true });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENORS");
			}

			[Test][Retry(2)]
			public void Given_one_actual_mvba_client_intervenor_and_one_non_client_plaintiff__should_set_AttorneysForText_to_Plaintiff_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFF AND INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_actual_plaintiff_and_multiple_intervenors__should_set_AttorneysForText_to_Plaintiff_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFF AND INTERVENORS");
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_one_actual_intervenor__should_set_AttorneysForText_to_Plaintiffs_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS AND INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_multiple_actual_intervenors__should_set_AttorneysForText_to_Plaintiffs_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS AND INTERVENORS");
			}
			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_one_actual_intervenor_and_one_potential_intervenor__should_set_AttorneysForText_to_Plaintiffs_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = false });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS AND INTERVENOR");
			}
			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_multiple_potential_intervenors__should_set_AttorneysForText_to_Plaintiffs()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = false });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = false });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS");
			}
		}

		[TestFixture]
		public class When_asked_for_their_attorney_party_AttorneysForText_for_Intervention : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.Judgment
				};
			}

			private void Populate()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				var externalAttorney = new NonMvbaAttorney
				{
					Name = "Bob",
					BarNumber = "1234567"
				};
				foreach (var p in _selectedData.Case.Parties)
				{
					p.ClientSubjurisdiction =TestObjects.AnySubjurisdiction;
					p.ExternalAttorney = externalAttorney;
				}

				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(externalAttorney);
			}

			[Test][Retry(2)]
			public void Given_no_active_plaintiffs_or_intervenors__should_not_add_attorney()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "ei", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient, Inactive = true });
				_selectedData.Case.Parties.Add(new Party { Name = "fi", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient, Inactive = true });
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_only_one_mvba_client_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_only_one_non_mvba_client_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_one_intervenor_and_one_non_client_intervenor__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for INTERVENORS");
			}

			[Test][Retry(2)]
			public void Given_one_mvba_client_intervenor_and_one_non_client_plaintiff__should_set_AttorneysForText_to_Plaintiff_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFF AND INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor_and_document_is_TakeNothingJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.TakeNothingJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor_and_document_is_CourtCostsJudgment__should_not_add_attorneys()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.CourtCostsJudgment;
				Populate();
				_attorney.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_multiple_intervenors__should_set_AttorneysForText_to_Plaintiff_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFF AND INTERVENORS");
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_one_intervenor__should_set_AttorneysForText_to_Plaintiffs_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS AND INTERVENOR");
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_multiple_intervenors__should_set_AttorneysForText_to_Plaintiffs_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorney for PLAINTIFFS AND INTERVENORS");
			}
		}

		[TestFixture]
		public class When_asked_for_mvba_attorney_AttorneysForText : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.Citation
				};
			}

			private void Populate()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				foreach (var p in _selectedData.Case.Parties)
				{
					p.ClientSubjurisdiction =TestObjects.AnySubjurisdiction;
				}

				var party = _selectedData.Case.Parties.First();
                Debug.Assert(party.ClientSubjurisdiction != null, "party.ClientSubjurisdiction != null");
                var signingAttorney = party.ClientSubjurisdiction.Jurisdiction.SigningAttorney;
				_templateData.SigningAttorney = signingAttorney;

				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(signingAttorney);
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_no_client_mvba_plaintiffs_or_intervenors__should_set_AttorneysForText_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_only_one_client_mvba_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_client_mvba_intervenor_and_one_non_client_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_client_mvba_intervenor_and_one_non_client_plaintiff__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_multiple_client_mvba_intervenors__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenors");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_is_not_intervenor_specific__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_is_Plea_of_Intervention__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.PleaOfIntervention;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenors");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenors");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_no_client_mvba_plaintiffs_or_intervenors__should_set_AttorneysForText_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_only_one_client_mvba_plaintiff__should_set_AttorneysForText_to_Plaintiff()
			{
				_selectedData.Case.Parties.Add(new Party { PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiff");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_non_client_plaintiff__should_set_AttorneysForText_to_Plaintiff()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiff");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs__should_set_AttorneysForText_to_Plaintiffs()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiffs");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_actual_client_mvba_intervenor_and_document_type_is_NOT_Plea_of_Intervention_and_includes_plaintiffs__should_set_AttorneysForText_to_Plaintiff_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true});
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll()
					.First(x => x.ShowPartiesInSignatureBlock && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiff and Intervenor");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_type_does_not_include_plaintiffs__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_type_does_not_include_intervenors__should_set_AttorneysForText_to_Plaintiff()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiff");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_actual_client_mvba_intervenors_and_document_type_includes_plaintiffs__should_set_AttorneysForText_to_Plaintiff_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true});
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true});
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll()
					.First(x => x.ShowPartiesInSignatureBlock && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiff and Intervenors");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_plaintiffs__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenors");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_intervenors__should_set_AttorneysForText_to_Plaintiff()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiff");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_actual_client_mvba_intervenor_and_document_type_includes_plaintiffs__should_set_AttorneysForText_to_Plaintiffs_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true});
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll()
					.First(x => x.ShowPartiesInSignatureBlock && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiffs and Intervenor");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor_and_document_type_does_not_include_plaintiffs__should_set_AttorneysForText_to_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenor");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor_and_document_type_does_not_include_intervenors__should_set_AttorneysForText_to_Plaintiffs()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiffs");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_potential_client_mvba_intervenors_and_document_type_includes_plaintiffs__should_set_AttorneysForText_to_Plaintiffs()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll()
					.First(x => x.ShowPartiesInSignatureBlock && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiffs");
			}
			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_actual_client_mvba_intervenors_and_document_type_includes_plaintiffs__should_set_AttorneysForText_to_Plaintiffs_and_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient});
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll()
					.First(x => x.ShowPartiesInSignatureBlock && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiffs and Intervenors");
			}
			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_actual_client_mvba_intervenor_and_one_potential_client_mvba_intervenor_and_document_type_includes_plaintiffs__should_set_AttorneysForText_to_Plaintiffs_and_Intervenor()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient});
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = false });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll()
					.First(x => x.ShowPartiesInSignatureBlock && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && 
					            x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiffs and Intervenor");
			}
			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_potential_client_mvba_intervenors_and_document_type_is_Plea_of_Intervention__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.PleaOfIntervention;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenors");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_intervenors__should_set_AttorneysForText_to_Plaintiffs()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Plaintiffs");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_plaintiffs__should_set_AttorneysForText_to_Intervenors()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Intervenors");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_no_client_mvba_plaintiffs_or_intervenors__should_set_AttorneysForText_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_only_one_client_mvba_plaintiff__should_set_AttorneysForText_to_Applicant()
			{
				_selectedData.Case.Parties.Add(new Party { PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Applicant");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_one_client_mvba_plaintiff_and_one_non_client_plaintiff__should_set_AttorneysForText_to_Applicant()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Applicant");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_multiple_client_mvba_plaintiffs__should_set_AttorneysForText_to_Applicants()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Applicants");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_one_client_mvba_plaintiff_and_one_client_mvba_intervenor__should_set_AttorneysForText_to_Applicant()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Applicant");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors__should_set_AttorneysForText_to_Applicant()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Applicant");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor__should_set_AttorneysForText_to_Applicants()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Applicants");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors__should_set_AttorneysForText_to_Applicants()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.AttorneysForText.ShouldBeEqualTo("Attorneys for Applicants");
			}
		}

		[TestFixture]
		public class When_asked_for_mvba_attorney_PartiesRepresentedAsSentence : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.Citation
				};
			}

			private void Populate()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				foreach (var p in _selectedData.Case.Parties)
				{
					p.ClientSubjurisdiction =TestObjects.AnySubjurisdiction;
				}

				var party = _selectedData.Case.Parties.First();
                Debug.Assert(party.ClientSubjurisdiction != null, "party.ClientSubjurisdiction != null");
                var signingAttorney = party.ClientSubjurisdiction.Jurisdiction.SigningAttorney;
				_templateData.SigningAttorney = signingAttorney;

				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(signingAttorney);
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_no_client_mvba_plaintiffs_or_intervenors__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_only_one_client_mvba_intervenor__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_client_mvba_intervenor_and_one_non_client_intervenor__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_client_mvba_intervenor_and_one_non_client_plaintiff__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_is_not_intervenor_specific__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_is_Plea_of_Intervention__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.PleaOfIntervention;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_no_client_mvba_plaintiffs_or_intervenors__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_only_one_client_mvba_plaintiff__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_non_client_plaintiff__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_no_client_mvba_plaintiffs_or_intervenors__should_set_PartiesRepresentedAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_only_one_client_mvba_plaintiff__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_one_client_mvba_plaintiff_and_one_non_client_plaintiff__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_multiple_client_mvba_plaintiffs__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_one_client_mvba_plaintiff_and_one_client_mvba_intervenor__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedAsSentence_to__a()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedAsSentence.ShouldBeEqualTo("a and b");
			}
		}

		[TestFixture]
		public class When_asked_for_mvba_attorney_PartiesRepresentedWithIntervenorsAsSentence : SubcutaneousIntegrationTestBase
		{
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private AttorneyModelForTemplates _attorney;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.Citation
				};
			}

			private void Populate()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				foreach (var p in _selectedData.Case.Parties)
				{
					p.ClientSubjurisdiction =TestObjects.AnySubjurisdiction;
				}

				var party = _selectedData.Case.Parties.First();
                Debug.Assert(party.ClientSubjurisdiction != null, "party.ClientSubjurisdiction != null");
                var signingAttorney = party.ClientSubjurisdiction.Jurisdiction.SigningAttorney;
				_templateData.SigningAttorney = signingAttorney;

				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				_attorney = _selectedData.CaseAttorneyLookup.Get(signingAttorney);
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_no_client_mvba_plaintiffs_or_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_only_one_client_mvba_intervenor__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_inactive_client_mvba_intervenor__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "ci", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, Inactive = true });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_client_mvba_intervenor_and_one_non_client_intervenor__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "f", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_client_mvba_intervenor_and_one_non_client_plaintiff__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c_and_d()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c and d");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_and_one_active_and_one_inactive_client_mvba_intervenor__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "di", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, Inactive = true });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_is_not_intervenor_specific__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_is_Plea_of_Intervention__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.PleaOfIntervention;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c_and_d()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c and d");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_an_intervention_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c_and_d()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c and d");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_no_client_mvba_plaintiffs_or_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_only_one_client_mvba_plaintiff__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_non_client_plaintiff__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_actual_client_mvba_intervenor_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_and_c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a and c");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_client_mvba_intervenor_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_one_actual_client_mvba_intervenor_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_actual_client_mvba_intervenors_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_c_and_d()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a, c and d");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c_and_d()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c and d");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_one_client_mvba_plaintiff_and_multiple_actual_client_mvba_intervenors_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true});
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_actual_client_mvba_intervenor_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_b_and_c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a, b and c");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_actual_client_mvba_intervenors_and_document_type_includes_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_b_c_and_d()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient, InterventionWasFiled = true });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a, b, c and d");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_suit_and_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors_and_document_type_does_not_include_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__c_and_d()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.Suit;
				_selectedData.DocumentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock && !x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs && x.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors);
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("c and d");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_no_client_mvba_plaintiffs_or_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to_EMPTY()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_only_one_client_mvba_plaintiff__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_one_client_mvba_plaintiff_and_one_non_client_plaintiff__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "e", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.NonMvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_and_multiple_client_mvba_plaintiffs__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_and_b()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_one_client_mvba_plaintiff_and_one_client_mvba_intervenor__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_one_client_mvba_plaintiff_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_multiple_client_mvba_plaintiffs_and_one_client_mvba_intervenor__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_and_b()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a and b");
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant_multiple_client_mvba_plaintiffs_and_multiple_client_mvba_intervenors__should_set_PartiesRepresentedWithIntervenorsAsSentence_to__a_and_b()
			{
				_selectedData.Case.Parties.Add(new Party { Name = "a", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "b", PartyType = SuitCaseEntityType.Plaintiff, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "c", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.Parties.Add(new Party { Name = "d", PartyType = SuitCaseEntityType.Intervenor, ClientType = ClientType.MvbaClient });
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				Populate();
				_attorney.PartiesRepresentedWithIntervenorsAsSentence.ShouldBeEqualTo("a and b");
			}
		}
	}
}