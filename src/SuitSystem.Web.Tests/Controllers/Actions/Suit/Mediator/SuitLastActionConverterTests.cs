using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Controllers.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public class SuitLastActionConverterTests
    {
        [TestFixture]
        public class When_asked_to_get_last_citation : SubcutaneousIntegrationTestBase
        {
            private Defendant _defendant;
            private string _expectedResult;
            private string _result;
            private GetSuitCaseDefendantLastCitationInfo _defendantService;

            protected override void Before_Each_Test()
            {
                base.Before_Each_Test();
                _defendantService = IoCUtility.GetInstance<GetSuitCaseDefendantLastCitationInfo>();
            }

            [Test][Retry(2)]
            public void Given_a_defendant_with_multiple_citations_with_outcome()
            {
                Test.Given(_defendantService)
                    .When(Asked_to_get_last_citation)
                    .With(Defendant_with_multiple_citations_with_outcome)
                    .Should(Return_last_citation)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_defendant_with_multiple_citations_without_outcome()
            {
                Test.Given(_defendantService)
                    .When(Asked_to_get_last_citation)
                    .With(Defendant_with_multiple_citations_without_outcome)
                    .Should(Return_last_citation)
                    .Verify();
            }

            private void Asked_to_get_last_citation()
            {
                _result = _defendantService.Get(_defendant);
            }

            private void Defendant_with_multiple_citations_with_outcome()
            {
                _defendant = new Defendant();
                _defendant.CitationHistory.Add(new Citation
                {
                    Id = 1,
                    CitationDate = new DateTime(2010, 2, 1),
                    ServiceType = ServiceType.PersonalService,
                    Outcome = ServiceOutcomeType.Served,
                    OutcomeDate = new DateTime(2010, 3, 1)
                });
                _defendant.CitationHistory.Add(new Citation
                {
                    Id = 2,
                    CitationDate = new DateTime(2010, 6, 1),
                    ServiceType = ServiceType.CertifiedMail,
                    Outcome = ServiceOutcomeType.Served,
                    OutcomeDate = new DateTime(2010, 8, 1)
                });
                var citation = _defendant.CitationHistory[1];
                // ReSharper disable PossibleNullReferenceException
                _expectedResult = $"{citation.CitationDate.DisplayAs_9_23_1976()} {citation.ServiceType.Description} - {citation.Outcome.Description} {citation.OutcomeDate.DisplayAs_9_23_1976()}";
                // ReSharper restore PossibleNullReferenceException
            }

            private void Defendant_with_multiple_citations_without_outcome()
            {
                _defendant = new Defendant();
                _defendant.CitationHistory.Add(new Citation
                {
                    Id = 1,
                    CitationDate = new DateTime(2010, 2, 1),
                    ServiceType = ServiceType.PersonalService
                });
                _defendant.CitationHistory.Add(new Citation
                {
                    Id = 2,
                    CitationDate = new DateTime(2010, 6, 1),
                    ServiceType = ServiceType.CertifiedMail
                });
                var citation = _defendant.CitationHistory[1];
                // ReSharper disable once PossibleNullReferenceException
                _expectedResult = $"{citation.CitationDate.DisplayAs_9_23_1976()} {citation.ServiceType.Description}";
            }

            private void Return_last_citation()
            {
                _result.ShouldBeEqualTo(_expectedResult);
            }
        }

    }
}
