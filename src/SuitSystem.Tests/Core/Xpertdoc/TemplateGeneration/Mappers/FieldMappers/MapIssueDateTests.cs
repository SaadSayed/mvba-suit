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
	public class MapIssueDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapIssueDate _mapper;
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
				var mocker = new RhinoAutoMocker<MapIssueDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_matching_target()
			{
				_templateData.IssueDay = 12;
				_templateData.IssueMonth = "January";
				_templateData.IssueYear = 2011;
				var issueDate = ThreePartDateFormats.GetDate(_templateData.IssueDay, _templateData.IssueMonth, _templateData.IssueYear);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.IssueDate.ShouldBeEqualTo(issueDate);
			}

			public class Target : IHaveIssueDate
			{
				public string IssueDate { get; set; }
			}
		}
	}
}