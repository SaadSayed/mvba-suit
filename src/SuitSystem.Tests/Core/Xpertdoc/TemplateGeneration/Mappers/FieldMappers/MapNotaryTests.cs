using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Slow.Core.Xpertdoc.TemplateGeneration.FieldMappers
{
	[UsedImplicitly]
	public class MapNotaryTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapNotaryCounty _mapper;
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
				var mocker = new RhinoAutoMocker<MapNotaryCounty>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_matching_target()
			{
				_templateData.NotaryCounty = "Williamson";
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.NotaryCounty.ShouldBeEqualTo("Williamson");
			}

			public class Target : IHaveNotaryCounty
			{
				public string NotaryCounty { get; set; }
			}
		}
	}
}