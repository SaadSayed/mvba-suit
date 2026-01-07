using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapCreditsTests
	{
		[TestFixture]
		public class When_asked_to_map
		{

			private MapCredits _mapper;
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
				var mocker = new RhinoAutoMocker<MapCredits>();
				_mapper = mocker.ClassUnderTest;
			}

			public class Target : IHaveCredits
			{
				public string Credits { get; set; }
				public bool HasCredits { get; set; }
			}

			[Test][Retry(2)]
			public void Given_a_value_greater_than_zero()
			{
				_selectedData.Credits = 121.5m;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.Credits.ShouldBeEqualTo(_selectedData.Credits.FormatAsDollarValue());
				_target.HasCredits.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_zero_value()
			{
				_selectedData.Credits = 0;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.Credits.ShouldBeEqualTo("");
				_target.HasCredits.ShouldBeFalse();
			}
		}
	}
}