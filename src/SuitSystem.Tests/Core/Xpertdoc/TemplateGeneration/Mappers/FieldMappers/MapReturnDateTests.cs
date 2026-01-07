using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapReturnDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapReturnDate _mapper;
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
						                Case = new Case(),
						                Defendants = new List<Defendant>()
					                };
				var mocker = new RhinoAutoMocker<MapReturnDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_return_date()
			{
				_templateData.ReturnDay = 12;
				_templateData.ReturnMonth = "January";
				_templateData.ReturnYear = 2011;
				var expected = ThreePartDateFormats.GetDate(_templateData.ReturnDay, _templateData.ReturnMonth, _templateData.ReturnYear);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.ReturnDate.ShouldBeEqualTo(expected);
			}

			public class Target : IHaveReturnDate
			{
				public string ReturnDate { get; set; }
			}
		}
	}
}