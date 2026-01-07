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
	public class MapUserInitialsTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapUserInitials _mapper;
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
					Defendants = new List<Defendant>()
				};
				var mocker = new RhinoAutoMocker<MapUserInitials>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_Letter_date()
			{
				_templateData.CreatedBy = new User
					{
						Initials = "abc"
					};
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.UserInitials.ShouldBeEqualTo(_templateData.CreatedBy.Initials);
			}

			public class Target : IHaveUserInitials
			{
				public string UserInitials { get; set; }
			}
		}
	}
}