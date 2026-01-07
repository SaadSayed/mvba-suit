using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToBankruptcyCaseEventTests
	{
		[TestFixture]
		public class When_asked_to_convert_template_data_model_to_case_event : SubcutaneousIntegrationTestBase
		{
			private const int ReferenceId = 2;
			private BankruptcyCase _case;
			private BankruptcyCaseEventType _caseEventType;
			private ConvertToBankruptcyCaseEvent _converter;
			private string _details;
			private DocumentType _documentType;
			private BankruptcyCaseEvent _expectedConvertResult;
			private BankruptcyCaseEvent _result;
			private TemplateData _source;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertToBankruptcyCaseEvent>();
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
				_result = ConvertToBankruptcyCaseEvent.Convert(_source.CreatedBy, _source.CreateDate, _case, _caseEventType, _documentType, _details, ReferenceId);
			}

			private void Map_the_values()
			{
				_expectedConvertResult = new BankruptcyCaseEvent
					{
						CreatedBy = _source.CreatedBy,
						CreateDate = _source.CreateDate,
						EventDate = _source.CreateDate,
						BankruptcyCase = _case,
						Event = _caseEventType,
						Document = _documentType,
						Details = _details,
						ReferenceId = ReferenceId
					};

				var mapperTester = new MappingTester<BankruptcyCaseEvent>();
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
				_case = new BankruptcyCase
					{
						Id = 2
					};
				_details = "details";
				_caseEventType = BankruptcyCaseEventType.DocumentCreated;
				_documentType = DocumentType.Citation;
			}
		}
	}
}