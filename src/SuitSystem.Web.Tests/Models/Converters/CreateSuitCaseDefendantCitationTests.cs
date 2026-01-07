using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class CreateSuitCaseDefendantCitationTests
	{
		[TestFixture]
		public class When_asked_to_convert_to_defendant_citation : SubcutaneousIntegrationTestBase
		{
			private IMediator _mediator;
			private Defendant _defendantFromRepository;
			private Citation _expectedConvertResult;
			private Month _month;
			private Citation _result;
			private Defendant _source;
			private TemplateData _templateData;
			private DateTime _citationDate;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_source = new Defendant
					{
						Id = 2,
						ServiceType = ServiceType.SecretaryOfState,
						ServicePartyType = ServicePartyType.RegisteredAgent,
						ServiceParty = "Service Party",
						ServiceAddress = new AddressWithCountryAndCounty
							{
								Street = "123 Street",
								City = "Round Rock",
								State = State.Texas,
								ZipCode = "78664"
							}
					};

				_templateData = new TemplateData
					{
						IssueDay = 2,
						IssueMonth = "January",
						IssueYear = 2010,
						FirstPublicationDate = new DateTime(2010, 2, 4),
						Newspaper = new Newspaper
							{
								Name = "Herald"
							}
					};

				_defendantFromRepository = new Defendant
					{
						Id = _source.Id
					};

				_citationDate = new DateTime(2022, 8, 8);
				_mediator = IoCUtility.GetInstance<IMediator>();
                Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(DateTime.Now);

				_month = new Month(1, _templateData.IssueMonth);
			}

			[Test][Retry(2)]
			public void Given_a_non_citation_by_publication_Defendant()
			{
				Test.Given(_mediator)
					.When(Convert_is_called_with_defendant)
					.With(Service_type_is_personal_service)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_citation_by_publication_Defendant()
			{
				Test.Given(_mediator)
					.When(Convert_is_called_with_defendant)
					.With(Service_type_is_Citation_by_Publication)
					.Should(Map_the_values)
					.Verify();
			}

			private void Convert_is_called_with_defendant()
			{
				var issueDate = _mediator.Send(new GetDateIfComplete.Request(_templateData.IssueDay, _templateData.IssueMonth, _templateData.IssueYear)).Result;
				var returnDate = _mediator.Send(new GetDateIfComplete.Request(_templateData.ReturnDay, _templateData.ReturnMonth, _templateData.ReturnYear)).Result;

				_result = _mediator.Send(new CreateSuitCaseDefendantCitation.Request(_citationDate, _source, issueDate, returnDate, _templateData.FirstPublicationDate, _templateData.SecondPublicationDate, _templateData.Newspaper, _source.ServiceParty, _source.ServicePartyType, _source.ServiceType, _source.SecretaryOfStateType, _source.ServiceAddress?.FormatUsingCommaSeparator() ?? "")).Result;
			}

            private void Service_type_is_personal_service()
			{
				_source.ServiceType = ServiceType.PersonalService;
				_expectedConvertResult = new Citation
					{
						CitationDate = _citationDate,
						ServiceType = _source.ServiceType,
						SecretaryOfStateType = _source.SecretaryOfStateType,
						ServicePartyType = _source.ServicePartyType,
						ServiceParty = "Service Party",
// ReSharper disable once AssignNullToNotNullAttribute
						ServiceAddress = _source.ServiceAddress.FormatUsingCommaSeparator(),
						Defendant = _defendantFromRepository,
// ReSharper disable once PossibleInvalidOperationException
						IssueDate = new DateTime(
							_templateData.IssueYear.Value, 
							_month.MonthNumber, 
							// ReSharper disable once PossibleInvalidOperationException
							_templateData.IssueDay.Value),
						FirstPublicationDate = null,
						ReturnDate = null,
						SecondPublicationDate = null,
						Newspaper = null
					};
			}

			private void Service_type_is_Citation_by_Publication()
			{
				_source.ServiceType = ServiceType.CitationByPublication;
				_expectedConvertResult = new Citation
					{
						CitationDate = _citationDate,
						ServiceType = _source.ServiceType,
						SecretaryOfStateType = _source.SecretaryOfStateType,
						ServicePartyType = _source.ServicePartyType,
						ServiceParty = "Service Party",
// ReSharper disable once AssignNullToNotNullAttribute
						ServiceAddress = _source.ServiceAddress.FormatUsingCommaSeparator(),
						Defendant = _defendantFromRepository,
						// ReSharper disable once PossibleInvalidOperationException
						IssueDate = new DateTime(
							_templateData.IssueYear.Value, 
							_month.MonthNumber, 
							// ReSharper disable once PossibleInvalidOperationException
							_templateData.IssueDay.Value),
						FirstPublicationDate = _templateData.FirstPublicationDate,
						ReturnDate = null,
						SecondPublicationDate = null,
						Newspaper = _templateData.Newspaper
					};
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<Citation>();
				var mapResult = mapperTester.Verify(_result, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString);
			}
		}
	}
}