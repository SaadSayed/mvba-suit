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
	public class MapJudgmentDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapJudgmentDate _mapper;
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
				var mocker = new RhinoAutoMocker<MapJudgmentDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_templateData_that_does_not_have_judgment_date_and_a_Case_that_does_not_have_a_judgment_date()
			{
				_templateData.JudgmentDate = null;
				_selectedData.Case.JudgmentDate = null;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.JudgmentDate.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_templateData_that_has_judgment_date_and_a_Case_that_has_judgment_date()
			{
				_templateData.JudgmentDate = new DateTime(2010, 1, 18);
				_selectedData.Case.JudgmentDate = new DateTime(2010, 1, 20);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.JudgmentDate.ShouldBeEqualTo(_templateData.JudgmentDate);
			}

			[Test][Retry(2)]
			public void Given_a_templateData_that_has_no_judgment_date_and_a_Case_that_has_judgment_date()
			{
				_templateData.JudgmentDate = null;
				_selectedData.Case.JudgmentDate = new DateTime(2010, 1, 18);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.JudgmentDate.ShouldBeEqualTo(_selectedData.Case.JudgmentDate);
			}

			public class Target : IHaveJudgmentDate
			{
				public DateTime? JudgmentDate { get; set; }
			}
		}
	}
}