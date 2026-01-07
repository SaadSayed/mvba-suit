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
	public class MapLisPendensRecordingInformationTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapLisPendensRecordingInformation _mapper;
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
				var mocker = new RhinoAutoMocker<MapLisPendensRecordingInformation>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_matching_target()
			{
				_templateData.LisPendensRecordingInformation = "LisPendensRecordingInformation";
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.LisPendensRecordingInformation.ShouldBeEqualTo(_templateData.LisPendensRecordingInformation);
			}

			public class Target : IHaveLisPendensRecordingInformation
			{
				public string LisPendensRecordingInformation { get; set; }
			}
		}
	}
}