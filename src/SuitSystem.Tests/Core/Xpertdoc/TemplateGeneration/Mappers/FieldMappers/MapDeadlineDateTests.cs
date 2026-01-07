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
	public class MapDeadlineDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapDeadlineDate _mapper;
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

				var mocker = new RhinoAutoMocker<MapDeadlineDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_Deadline_date()
			{
				_templateData.DeadlineDate = new DateTime(2016, 4, 15);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.DeadlineDate.ShouldBeEqualTo(_templateData.DeadlineDate);
			}

			public class Target : IHaveDeadlineDate
			{
				public DateTime? DeadlineDate { get; set; }
			}
		}
	}
}