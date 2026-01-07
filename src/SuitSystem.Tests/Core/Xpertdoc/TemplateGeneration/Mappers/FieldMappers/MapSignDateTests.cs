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
	public class MapSignDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapSignDate _mapper;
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
				var mocker = new RhinoAutoMocker<MapSignDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_matching_target_with_all_fields_populated()
			{
				_templateData.SignDay = 12;
				_templateData.SignMonth = "January";
				_templateData.SignYear = 2011;
				var signDate = ThreePartDateFormats.GetDate(_templateData.SignDay, _templateData.SignMonth, _templateData.SignYear);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.SignDate.ShouldBeEqualTo(signDate);
				_target.SignYear.ShouldBeEqualTo("2011");
			}

			[Test][Retry(2)]
			public void Given_a_matching_target_with_no_fields_populated()
			{
				_templateData.SignDay = null;
				_templateData.SignMonth = null;
				_templateData.SignYear = null;
				var signDate = ThreePartDateFormats.GetDate(_templateData.SignDay, _templateData.SignMonth, _templateData.SignYear);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.SignDate.ShouldBeEqualTo(signDate);
				_target.SignYear.ShouldBeEqualTo("________");
			}

			public class Target : IHaveSignDate
			{
				public string SignDate { get; set; }
				public string SignYear { set; get; }
			}
		}
	}
}