using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Validators;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class VerifyThatDeadlineDateIsValidTests
	{
		[TestFixture]
		public class When_asked_to_verify_that_a_deadline_date_is_valid : SubcutaneousIntegrationTestBase
		{
			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_verifier = IoCUtility.GetInstance<VerifyThatDeadlineDateIsValid>();
				_selectedData = new SelectedData();
				_templateData = new TemplateData();
			}

			private VerifyThatDeadlineDateIsValid _verifier;
			private SelectedData _selectedData;
			private TemplateData _templateData;

			[Test][Retry(2)]
			public void Given_a_date_with_out_of_range_year__Should_get__Invalid()
			{
				_templateData.DeadlineDate = new DateTime(ValidateNullableDate.MinYear - 1, 4, 15);
				var notification = _verifier.Execute(_templateData, _selectedData).First();
				notification.Result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_valid_date__Should_get__Valid()
			{
				_templateData.DeadlineDate = new DateTime(2016, 4, 15);
				var notification = _verifier.Execute(_templateData, _selectedData).First();
				notification.Result.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_null__Should_get__Invalid()
			{
				_templateData.DeadlineDate = null;
				var notification = _verifier.Execute(_templateData, _selectedData).First();
				notification.Result.IsValid.ShouldBeFalse();
			}
		}
	}
}