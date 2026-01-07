using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapDocumentTitleTests
	{
		[TestFixture]
		public class When_asked_to_Get_a_Title_for_Intervention
		{
			[Test][Retry(2)]
			public void Should_create_Amended_Plea_of_Intervention()
			{
				const int amendNumber = 1;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.PleaOfIntervention, amendNumber), Is.EqualTo("First Amended Plea of Intervention"));
			}

			[Test][Retry(2)]
			public void Should_create_a_Plea_of_Intervention()
			{
				const int amendNumber = 0;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.PleaOfIntervention, amendNumber), Is.EqualTo("Plea of Intervention"));
			}

			[Test][Retry(2)]
			public void Should_create_nth_Amended_Plea_of_Intervention()
			{
				var amendNumber = 2;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.PleaOfIntervention, amendNumber), Is.EqualTo("Second Amended Plea of Intervention"));

				amendNumber = 3;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.PleaOfIntervention, amendNumber), Is.EqualTo("Third Amended Plea of Intervention"));
			}

			[Test][Retry(2)]
			public void Should_throw_an_exception_if_document_is_neither_Petition_or_Plea_of_Intervention()
			{
				const int amendNumber = 1;
				Assert.Throws<TemplateGenerationException>(() => MapDocumentTitle.GetTitle(DocumentType.Citation, amendNumber));
			}
		}

		[TestFixture]
		public class When_asked_to_Get_a_Title_for_Petition
		{
			[Test][Retry(2)]
			public void Should_create_Amended_Petition()
			{
				const int amendNumber = 1;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.Petition, amendNumber), Is.EqualTo("First Amended Petition"));
			}

			[Test][Retry(2)]
			public void Should_create_a_Original_Petition()
			{
				const int amendNumber = 0;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.Petition, amendNumber), Is.EqualTo("Original Petition"));
			}

			[Test][Retry(2)]
			public void Should_create_nth_Amended_Petition()
			{
				var amendNumber = 2;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.Petition, amendNumber), Is.EqualTo("Second Amended Petition"));
				amendNumber = 3;
				Assert.That(MapDocumentTitle.GetTitle(DocumentType.Petition, amendNumber), Is.EqualTo("Third Amended Petition"));
			}

			[Test][Retry(2)]
			public void Should_throw_an_exception_if_document_is_neither_Petition_or_Plea_of_Intervention()
			{
				const int amendNumber = 1;
				Assert.Throws<TemplateGenerationException>(() => MapDocumentTitle.GetTitle(DocumentType.Citation, amendNumber));
			}
		}

		[TestFixture]
		public class When_asked_to_map
		{
			private MapDocumentTitle _mapper;
			private SelectedData _selectedData;
			private Target _target;
			private TemplateData _templateData;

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

				var mocker = new RhinoAutoMocker<MapDocumentTitle>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_case()
			{
				_selectedData.Case.Defendants.Clear();
			}

			[Test][Retry(2)]
			public void Given_a_Petition_and_PetitionAmendNumber_1__should_return_with_DocumentTitle_populated()
			{
				_selectedData.DocumentType = DocumentType.Petition;
				_templateData.DocumentTypes = new List<DocumentType>
					                              {
						                              _selectedData.DocumentType
					                              };
				_templateData.PetitionAmendNumber = 1;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.DocumentTitle.ShouldNotBeNullOrEmpty();
				_target.DocumentTitle.ShouldBeEqualTo("First Amended Petition");
			}

			[Test][Retry(2)]
			public void Given_an_Intervention_and_InterventionAmendNumber_2__should_return_with_DocumentTitle_populated()
			{
				_selectedData.DocumentType = DocumentType.PleaOfIntervention;
				_templateData.DocumentTypes = new List<DocumentType>
					                              {
						                              _selectedData.DocumentType
					                              };
				_templateData.InterventionAmendNumber = 2;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.DocumentTitle.ShouldNotBeNullOrEmpty();
				_target.DocumentTitle.ShouldBeEqualTo("Second Amended Plea of Intervention");
			}

			public class Target : IHaveDocumentTitle
			{
				public string DocumentTitle { get; set; }
			}
		}
	}
}