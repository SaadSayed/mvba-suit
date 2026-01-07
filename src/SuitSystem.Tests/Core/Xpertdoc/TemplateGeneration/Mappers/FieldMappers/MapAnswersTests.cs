using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
    [UsedImplicitly]
	public class MapAnswersTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapAnswers _mapper;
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
				var mocker = new RhinoAutoMocker<MapAnswers>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_matching_target_with_defendant_having_answers()
			{
				var defendant = new Defendant
					{
						Name = "Bob"
					};
				defendant.Answers.Add(new Answer());
				var temp = _selectedData.Defendants.ToList(); // because _selectedData.Defendants is IReadOnlyList
				temp.Add(defendant);
				_selectedData.Defendants = temp;
				_selectedData.Defendants.ForEach(_selectedData.Case.Defendants.Add);

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.Answers.ShouldBeEqualTo(_selectedData.Defendants.FormatAnswers());
				_target.HasAnswers.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_matching_target_with_defendant_having_no_answers()
			{
				var defendant = new Defendant
					{
						Name = "Bob"
					};
				var temp = _selectedData.Defendants.ToList(); // because _selectedData.Defendants is IReadOnlyList
				temp.Add(defendant);
				_selectedData.Defendants = temp;
				_selectedData.Defendants.ForEach(_selectedData.Case.Defendants.Add);

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.Answers.ShouldBeEqualTo(_selectedData.Defendants.FormatAnswers());
				_target.HasAnswers.ShouldBeFalse();
			}

			public class Target : IHaveAnswers
			{
				public string Answers { get; set; }
				public bool HasAnswers { get; set; }
			}
		}
	}
}