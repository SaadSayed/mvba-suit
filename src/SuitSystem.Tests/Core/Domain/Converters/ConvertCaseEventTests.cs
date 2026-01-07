using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.Converters
{
	[UsedImplicitly]
	public class ConvertCaseEventTests
	{
		[TestFixture]
		public class When_asked_to_Convert
		{
			[Test][Retry(2)]
			public void Given_a_case__should_copy_it_to_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case
				{
					ControlNumber = "ABC123"
				};
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType);
				result.Case.ShouldBeSameInstanceAs(@case);
			}

			[Test][Retry(2)]
			public void Given_a_case_event_type__should_copy_it_to_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case();
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType);
				result.Event.ShouldBeEqualTo(caseEventType);
			}

			[Test][Retry(2)]
			public void Given_a_create_date__should_copy_it_to_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case();
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType);
				result.CreateDate.ShouldBeEqualTo(createDate);
			}

			[Test][Retry(2)]
			public void Given_a_document_type__should_copy_it_to_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case
				{
					ControlNumber = "ABC123"
				};
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType);
				result.Document.ShouldBeEqualTo(documentType);
			}

			[Test][Retry(2)]
			public void Given_a_User__should_copy_it_to_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case();
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType);
				result.CreatedBy.ShouldBeSameInstanceAs(user);
			}

			[Test][Retry(2)]
			public void Given_details_is_not_null__should_set_Details_to_that_value_on_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case
				{
					ControlNumber = "ABC123"
				};
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType, "Jones");
				result.Details.ShouldBeEqualTo("Jones");
			}

			[Test][Retry(2)]
			public void Given_details_is_null__should_set_Details_to_null_on_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case
				{
					ControlNumber = "ABC123"
				};
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType);
				result.Details.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_referenceId_is_not_null__should_set_ReferenceId_to_that_value_on_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case
				{
					ControlNumber = "ABC123"
				};
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType, referenceId:121);
				result.ReferenceId.ShouldBeEqualTo(121);
			}

			[Test][Retry(2)]
			public void Given_referenceId_is_null__should_set_ReferenceId_to_null_on_the_result_object()
			{
				var user = new User
				{
					FirstName = "Bob"
				};
				var createDate = new DateTime(2017, 6, 22);
				var @case = new Case
				{
					ControlNumber = "ABC123"
				};
				var documentType = DocumentType.AbstractOfJudgment;
				var caseEventType = SuitCaseEventType.CaseCreated;
				var result = ConvertToSuitCaseCaseEvent.Convert(user, createDate, createDate, @case, caseEventType, documentType);
				result.ReferenceId.ShouldBeNull();
			}
		}
	}
}