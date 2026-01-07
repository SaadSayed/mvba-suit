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
	public class MapAbstractOfJudgmentRecordingInformationTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapAbstractOfJudgmentRecordingInformation _mapper;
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

				var mocker = new RhinoAutoMocker<MapAbstractOfJudgmentRecordingInformation>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_matching_target()
			{
				_templateData.AbstractOfJudgmentRecordingInformation = "AbstractOfJudgmentRecordingInformation";
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.AbstractOfJudgmentRecordingInformation.ShouldBeEqualTo(_templateData.AbstractOfJudgmentRecordingInformation);
			}

			public class Target : IHaveAbstractOfJudgmentRecordingInformation
			{
				public string AbstractOfJudgmentRecordingInformation { get; set; }
			}
		}
	}
}