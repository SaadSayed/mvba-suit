using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapPublicationAndPostingCitationTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private Citation _citationByPublication;
			private Defendant _defendantByPublication;
			private MapPublicationAndPostingCitation _mapper;
			private Target _target;
			private TemplateData _templateData;
			private SelectedData _selectedData;

			[SetUp]
			public void BeforeEachTest()
			{
				_target = new Target();
				_templateData = new TemplateData
					{
						TaxCalculationMonth = new Month(8, "August"),
						TaxCalculationYear = 2010
					};
				_selectedData = new SelectedData
				{
					Case = new Case(),
					Defendants = new List<Defendant>()
				}; 

				var mocker = new RhinoAutoMocker<MapPublicationAndPostingCitation>();
				_defendantByPublication = new Defendant
					{
						Id = 1,
						Name = "D1",
						ServiceType = ServiceType.CitationByPublication
					};

				_citationByPublication = new Citation
					{
						Newspaper = new Newspaper
							{
								Id = 3,
								Name = "Daily Herald"
							},
						CitationDate = new DateTime(2010, 1, 3),
						ServiceType = ServiceType.CitationByPublication,
						FirstPublicationDate = new DateTime(2010, 1, 4),
						SecondPublicationDate = new DateTime(2010, 1, 10)
					};
				_defendantByPublication.CitationHistory.Add(_citationByPublication);
				_selectedData.Case.Defendants.Add(_defendantByPublication);
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Should_map_citation_type()
			{
				Map();
				_target.CitationType.ShouldBeEqualTo("publication");
			}

			[Test][Retry(2)]
			public void Should_map_first_publication_date()
			{
				Map();
				_target.FirstPublicationDate.ShouldBeEqualTo(_citationByPublication.FirstPublicationDate.DisplayAs_September_23_1976());
			}

			[Test][Retry(2)]
			public void Should_map_newspaper_name()
			{
				Map();
                // ReSharper disable once PossibleNullReferenceException
                _target.NewspaperName.ShouldBeEqualTo(_citationByPublication.Newspaper.Name);
			}

			[Test][Retry(2)]
			public void Should_map_second_publication_date()
			{
				Map();
				_target.SecondPublicationDate.ShouldBeEqualTo(_citationByPublication.SecondPublicationDate.DisplayAs_September_23_1976());
			}

			[Test][Retry(2)]
			public void Should_not_throw_an_exception_and_just_return_if_there_are_no_defendants()
			{
				_selectedData.Case.Defendants.Clear();
				try
				{
					_mapper.MapTo(_target, _templateData, _selectedData);
				}
				catch (Exception)
				{
					Assert.Fail("Should not throw an exception if there are no defendants cited by posting or publication");
				}
			}

			[Test][Retry(2)]
			public void Should_set__IsCitationByPosting__to_true_()
			{
				Map();
				_target.IsCitationByPosting.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_set__IsCitationByPublication__to_true_()
			{
				Map();
				_target.IsCitationByPublication.ShouldBeTrue();
			}

			private void Map()
			{
				_mapper.MapTo(_target, _templateData, _selectedData);
			}

			public class Target : IHavePublicationAndPostingCitation
			{
				public string CitationType { get; set; }
				public string FirstPublicationDate { get; set; }
				public string NewspaperName { get; set; }
				public string SecondPublicationDate { get; set; }
				public bool IsCitationByPublication { get; set; }
				public bool IsCitationByPosting { get; set; }
			}
		}
	}
}