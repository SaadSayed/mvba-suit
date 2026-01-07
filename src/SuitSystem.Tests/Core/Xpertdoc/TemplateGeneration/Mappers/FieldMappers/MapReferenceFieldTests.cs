using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapReferenceFieldTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapReferenceField _mapper;
			private SelectedData _selectedData;
			private Target _target;
			private TemplateData _templateData;

			[SetUp]
			public void BeforeEachTest()
			{
				_target = new Target();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
					{
						Defendants = new List<Defendant>()
					};

				var mocker = new RhinoAutoMocker<MapReferenceField>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_reference_field__should_map_the_reference_from_the_template_data_to_the_target()
			{
				_templateData.Reference = "reference field";
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.Reference.ShouldBeEqualTo(_templateData.Reference);
			}

			public class Target : IHaveReferenceField
			{
				public string Reference { get; set; }
			}
		}
	}
}