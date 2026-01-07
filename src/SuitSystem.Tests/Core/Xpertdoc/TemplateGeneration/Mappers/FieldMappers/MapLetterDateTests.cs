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
	public class MapLetterDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapLetterDate _mapper;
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

				var mocker = new RhinoAutoMocker<MapLetterDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_Letter_date()
			{
				_templateData.LetterDate = new DateTime(2010, 1, 19);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.LetterDate.ShouldBeEqualTo(_templateData.LetterDate);
			}

			public class Target : IHaveLetterDate
			{
				public DateTime? LetterDate { get; set; }
			}
		}
	}
}