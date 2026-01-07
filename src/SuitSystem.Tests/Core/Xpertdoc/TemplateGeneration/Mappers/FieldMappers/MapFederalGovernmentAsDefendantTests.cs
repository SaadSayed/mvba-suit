using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapFederalGovernmentAsDefendantTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapFederalGovernmentAsDefendant _mapper;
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
				var mocker = new RhinoAutoMocker<MapFederalGovernmentAsDefendant>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_federal_government_defendant()
			{
				_selectedData.Case.Defendants.Add(new Defendant
					{
						Id = 1,
						Name = "D1",
						DefendantType = SuitDefendantType.FederalGovernment
					});
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasFederalGovernmentAsDefendant.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_no_federal_government_defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant
					{
						Id = 1,
						Name = "D1",
						DefendantType = SuitDefendantType.Individual
					});
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasFederalGovernmentAsDefendant.ShouldBeFalse();
			}

			public class Target : IHaveFederalGovernmentAsDefendant
			{
				public bool HasFederalGovernmentAsDefendant { get; set; }
				public bool HasNonFederalDefendant { get; set; }
			}
		}
	}
}