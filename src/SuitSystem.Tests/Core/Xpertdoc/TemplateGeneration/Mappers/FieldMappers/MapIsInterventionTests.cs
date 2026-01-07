using System.Collections.Generic;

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
	public class MapIsInterventionTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapIsIntervention _mapper;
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
				var mocker = new RhinoAutoMocker<MapIsIntervention>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Should_set_IsIntervention_to_false_if_it_is_a_suit()
			{
				_selectedData.Case.SuitType = SuitType.Suit;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.IsIntervention.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_set_IsIntervention_to_true_if_it_is_an_intervention()
			{
				_selectedData.Case.SuitType = SuitType.Intervention;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.IsIntervention.ShouldBeTrue();
			}

			public class Target : IHaveIsIntervention
			{
				public bool IsIntervention { get; set; }
			}
		}
	}
}