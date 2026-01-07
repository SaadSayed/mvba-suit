using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapNewspaperTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapNewspaper _mapper;
			private Target _target;
			private TemplateData _templateData;
			private SelectedData _selectedData;

			[SetUp]
			public void BeforeEachTest()
			{
				_target = new Target();
				_templateData = new TemplateData
					{
						TaxCalculationMonth = new Month(8, "August"),
						TaxCalculationYear = 2010
					};
				_selectedData = new SelectedData
				{
					Case = new Case(),
					Defendants = new List<Defendant>()
				};

				var mocker = new RhinoAutoMocker<MapNewspaper>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_case()
			{
				_selectedData.Case.Defendants.Clear();
			}

			[Test][Retry(2)]
			public void Should_return_with_Newspaper_name_populated()
			{
				_templateData.Newspaper = new Newspaper
					{
						Name = "The Daily Report",
						Id = 1
					};
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.NewspaperName.ShouldNotBeNullOrEmpty();
			}

			public class Target : IHaveNewspaper
			{
				public string NewspaperName { get; set; }
			}
		}
	}
}