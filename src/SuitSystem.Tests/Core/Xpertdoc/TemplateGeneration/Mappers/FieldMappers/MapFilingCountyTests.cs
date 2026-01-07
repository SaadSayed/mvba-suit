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
	public class MapFilingCountyTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapFilingCounty _mapper;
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
				var mocker = new RhinoAutoMocker<MapFilingCounty>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_Case()
			{
				_selectedData.Case = new Case
					                     {
						                     FilingCounty = new County
							                                    {
								                                    Name = "Williamson",
								                                    CountySeat = "Georgetown",
								                                    ServiceOfficer = ServiceOfficer.DistrictClerk
							                                    }
					                     };
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.FilingCounty.ShouldBeEqualTo("Williamson");
				_target.CountySeat.ShouldBeEqualTo("Georgetown");
				_target.ExecutingOfficerName.ShouldBeEqualTo(ServiceOfficer.DistrictClerk.Description);
			}

			[Test][Retry(2)]
			public void Given_a_Sale()
			{
				_selectedData.Sale =new Sale
					                    {
						                    County = new County
							                             {
								                             Name = "Williamson",
								                             CountySeat = "Georgetown",
								                             ServiceOfficer = ServiceOfficer.DistrictClerk
														 },
											SaleType = SaleType.CatalogOnly
					                    };
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.FilingCounty.ShouldBeEqualTo("Williamson");
				_target.CountySeat.ShouldBeEqualTo("Georgetown");
				_target.ExecutingOfficerName.ShouldBeEqualTo(ServiceOfficer.DistrictClerk.Description);
			}

			[Test][Retry(2)]
			public void Given_a_matching_target_with_no_service_officer()
			{
				_selectedData.Case = new Case
					                     {
						                     FilingCounty = new County
							                                    {
								                                    Name = "Williamson",
								                                    CountySeat = "Georgetown",
								                                    ServiceOfficer = null
							                                    }
					                     };
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.FilingCounty.ShouldBeEqualTo("Williamson");
				_target.CountySeat.ShouldBeEqualTo("Georgetown");
				_target.ExecutingOfficerName.ShouldBeEqualTo(ServiceOfficer.Constable.Description);
			}

			[Test][Retry(2)]
			public void Given_the_County_has_ClerkHandlesCiteByPost_and_Sheriff_service_officer__Should_return__Sheriff()
			{
				_selectedData.Case = new Case
					                     {
						                     FilingCounty = new County
							                                    {
								                                    Name = "Williamson",
								                                    CountySeat = "Georgetown",
																	ServiceOfficer = ServiceOfficer.Sheriff,
																	ClerkHandlesCiteByPost = true
							                                    }
					                     };
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.FilingCounty.ShouldBeEqualTo("Williamson");
				_target.CountySeat.ShouldBeEqualTo("Georgetown");
				_target.ExecutingOfficerName.ShouldBeEqualTo(ServiceOfficer.Sheriff.Description);
			}

			[Test][Retry(2)]
			public void Given_the_County_has_ClerkHandlesCiteByPost_and_null_service_officer__Should_return_the_default_service_officer()
			{
				_selectedData.Case = new Case
					                     {
						                     FilingCounty = new County
							                                    {
								                                    Name = "Williamson",
								                                    CountySeat = "Georgetown",
								                                    ServiceOfficer = null,
																	ClerkHandlesCiteByPost = true
							                                    }
					                     };
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.FilingCounty.ShouldBeEqualTo("Williamson");
				_target.CountySeat.ShouldBeEqualTo("Georgetown");
// ReSharper disable once PossibleNullReferenceException
				_target.ExecutingOfficerName.ShouldBeEqualTo(ServiceOfficer.GetDefault().Description);
			}

			public class Target : IHaveFilingCounty
			{
				public string FilingCounty { get; set; }
				public string CountySeat { get; set; }
				public string ExecutingOfficerName { get; set; }
			}
		}
	}
}