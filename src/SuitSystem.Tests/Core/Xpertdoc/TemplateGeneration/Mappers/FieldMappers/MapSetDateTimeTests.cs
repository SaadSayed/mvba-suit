using System;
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
	public class MapSetDateTimeTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapSetDate _mapper;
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

				var mocker = new RhinoAutoMocker<MapSetDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_Set_date()
			{
				_templateData.SetDate = new DateTime(2010, 1, 19);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.SetDate.ShouldBeEqualTo(_templateData.SetDate);
			}

			[Test][Retry(2)]
			public void Given_a_Set_time()
			{
				_templateData.SetTime = "11:00 AM";
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.SetTime.ShouldBeEqualTo(_templateData.SetTime);
			}

			public class Target : IHaveSetDateTime
			{
				public DateTime? SetDate { get; set; }
				public string SetTime { get; set; }
			}
		}
	}
}