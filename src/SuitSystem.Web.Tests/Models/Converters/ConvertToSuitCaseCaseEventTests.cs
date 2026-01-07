using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToSuitCaseCaseEventTests
	{
		[TestFixture]
		public class When_asked_to_convert_template_data_model_to_case_event : SubcutaneousIntegrationTestBase
		{
			private const int ReferenceId = 2;
			private Case _case;
			private SuitCaseEventType _caseEventType;
			private ConvertToSuitCaseCaseEvent _converter;
			private string _details;
			private DocumentType _documentType;
			private CaseEvent _expectedConvertResult;
			private CaseEvent _result;
			private TemplateData _source;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertToSuitCaseCaseEvent>();
			}

			[Test][Retry(2)]
			public void Given_a_TemplateDataModel()
			{
				Test.Given(_converter)
					.When(Convert_is_called)
					.With(TemplateDataModel_as_source)
					.Should(Map_the_values)
					.Verify();
			}

			private void Convert_is_called()
			{
				_result = ConvertToSuitCaseCaseEvent.Convert(_source.CreatedBy, _source.CreateDate, _source.CreateDate, _case, _caseEventType, _documentType, _details, ReferenceId);
			}

			private void Map_the_values()
			{
				_expectedConvertResult = new CaseEvent
					{
						CreatedBy = _source.CreatedBy,
						CreateDate = _source.CreateDate,
						EventDate = _source.CreateDate,
						Case = _case,
						Event = _caseEventType,
						Document = _documentType,
						Details = _details,
						ReferenceId = ReferenceId
					};

				var mapperTester = new MappingTester<CaseEvent>();
				var mapResult = mapperTester.Verify(_result, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void TemplateDataModel_as_source()
			{
				_source = new TemplateData
					{
						CreateDate = new DateTime(2010, 6, 1),
						CreatedBy = new User
							{
								Id = 1
							}
					};
				_case = new Case
					{
						Id = 2
					};
				_details = "details";
				_caseEventType = SuitCaseEventType.DocumentCreated;
				_documentType = DocumentType.Citation;
			}
		}
	}
}