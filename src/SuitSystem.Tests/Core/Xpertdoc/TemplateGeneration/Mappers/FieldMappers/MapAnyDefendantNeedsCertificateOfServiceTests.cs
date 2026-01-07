using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapAnyDefendantNeedsCertificateOfServiceTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapAnyDefendantNeedsCertificateOfService _mapper;
			private Target _target;
			private TemplateData _templateData;
			private SelectedData _selectedData;

			[SetUp]
			public void BeforeEachTest()
			{
				_target = new Target();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case(),
					Defendants = new List<Defendant>()
				};
				var mocker = new RhinoAutoMocker<MapAnyDefendantNeedsCertificateOfService>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Should_return_with_AnyDefendantNeedsCertificateOfService_set_to_false_if_no_defendant_needs_certificate_of_service()
			{
				var defendant = new Defendant
					{
						Name = "Bob"
					};
				var temp = _selectedData.Defendants.ToList(); // because _selectedData.Defendants is IReadOnlyList
				temp.Add(defendant);
				_selectedData.Defendants = temp;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.AnyDefendantNeedsCertificateOfService.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_with_AnyDefendantNeedsCertificateOfService_set_to_true_if_any_defendant_needs_certificate_of_service()
			{
				var answers = new List<Answer>
					{
						new Answer
							{
								AnswerType = AnswerType.GetAll().First(x => x.HasAnswer)
							}
					};
				var defendant = new Defendant
					{
						Name = "Bob"
					};
				answers.ForEach(defendant.Answers.Add);
				_selectedData.Case.Defendants.Add(defendant);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.AnyDefendantNeedsCertificateOfService.ShouldBeTrue();
			}

			public class Target : IHaveDefendantNeedsCertificateOfService
			{
				public bool AnyDefendantNeedsCertificateOfService { get; set; }
			}
		}
	}
}