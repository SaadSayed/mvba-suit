using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class SearchSuitCitationsTests
	{
		[TestFixture]
		public class When_asked_if_ShouldKeepDefendant
		{
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_defendant_has_citations__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_defendant_does_not_have_citations__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 100,
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationFromDate_is_20211001_and_defendant_citation_has_no_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationFromDate_is_20211001_and_defendant_citation_date_is_before_from_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 1, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationFromDate_is_20211001_and_defendant_citation_date_is_on_the_from_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 10, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationFromDate_is_20211001_and_defendant_citation_date_is_after_the_from_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 12, 31)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationDateTo_is_20211001_and_defendant_citation_has_no_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationDateTo_is_20211001_and_defendant_citation_date_is_before_from_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 1, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationDateTo_is_20211001_and_defendant_citation_date_is_on_the_from_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 10, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationDateTo_is_20211001_and_defendant_citation_date_is_after_the_from_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 12, 31)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_defendant_has_citations__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_defendant_does_not_have_citations__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 100,
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationFromDate_is_20211001_and_defendant_citation_has_no_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationFromDate_is_20211001_and_citation_date_is_before_from_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 1, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationFromDate_is_20211001_and_citation_date_is_on_from_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 10, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationFromDate_is_20211001_and_citation_date_is_after_from_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 12, 31)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationFromDate_is_20211001_and_defendant_has_no_citations__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 400,
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationDateTo_is_20211001_and_defendant_citation_has_no_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationDateTo_is_20211001_and_citation_date_is_before_from_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 1, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationDateTo_is_20211001_and_citation_date_is_on_to_date__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 10, 1)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationDateTo_is_20211001_and_citation_date_is_after_from_date__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 300,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 12, 31)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateTo = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationDateTo_is_20211001_and_defendant_has_no_citations__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 400,
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_defendant_has_citations__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_defendant_does_not_have_citations__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 100,
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_CitationDateTo_is_20211001_and_defendant_does_not_have_a_citation__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = 100,
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only,
					CitationDateTo = new DateTime(2021, 12, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_CitationDateTo_is_20211001_and_defendant_has_a_citation__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = new DateTime(2021, 12, 31)
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only,
					CitationDateTo = new DateTime(2021, 12, 1)
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_ServiceType_is_CiteByPost_and_defendant_has_non_matching_ServiceType_and_a_citation_with_a_matching_ServiceType__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CertifiedMail,
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							ServiceType = ServiceType.CitationByPosting
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_ServiceType_is_CiteByPost_and_defendant_does_not_have_citations_but_has_matching_ServiceType__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CitationByPosting,
					DefendantId = -200,
					CitationHistory = new RavenSuitDefendantCitation[]
					{
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_ServiceType_is_CiteByPost_and_defendant_does_not_have_citations_and_has_non_matching_ServiceType__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.PersonalService,
					DefendantId = -200,
					CitationHistory = new RavenSuitDefendantCitation[]
					{
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_ServiceType_is_CiteByPost_and_defendant_does_not_have_citations_but_has_matching_ServiceType__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CitationByPosting,
					DefendantId = -200,
					CitationHistory = new RavenSuitDefendantCitation[]
					{
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_ServiceType_is_CiteByPost_and_defendant_does_not_have_citations_and_has_non_matching_ServiceType__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.PersonalService,
					DefendantId = -200,
					CitationHistory = new RavenSuitDefendantCitation[]
					{
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_ServiceType_is_CiteByPost_and_defendant_does_not_have_citations_but_has_matching_ServiceType__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CitationByPosting,
					DefendantId = -200,
					CitationHistory = new RavenSuitDefendantCitation[]
					{
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_ServiceType_is_CiteByPost_and_defendant_does_not_have_citations_and_has_non_matching_ServiceType__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.PersonalService,
					DefendantId = -200,
					CitationHistory = new RavenSuitDefendantCitation[]
					{
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_ServiceType_is_CiteByPost_and_defendant_has_non_matching_ServiceType_and_a_citation_with_a_matching_ServiceType__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CertifiedMail,
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							ServiceType = ServiceType.CitationByPosting
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_ServiceType_is_CiteByPost_and_defendant_has_non_matching_ServiceType_and_a_citation_with_non_matching_ServiceType__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CertifiedMail,
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							ServiceType = ServiceType.CertifiedMail
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_ServiceType_is_CiteByPost_and_defendant_has_non_matching_ServiceType_and_a_citation_with_a_matching_ServiceType__Should_return_true()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CertifiedMail,
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							ServiceType = ServiceType.CitationByPosting
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_ServiceType_is_CiteByPost_and_defendant_has_non_matching_ServiceType_and_a_citation_with_non_matching_ServiceType__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					ServiceType = ServiceType.CertifiedMail,
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							ServiceType = ServiceType.CertifiedMail
						}
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					ServiceTypes = new List<string>{ServiceType.CitationByPosting.Key}
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_defendant_is_inactive__Should_return_false()
			{
				var defendant = new RavenSuitCaseDefendant
				{
					Inactive = true,
					DefendantId = -200,
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include
				};
				var result = SearchSuitCaseDefendantCitations.ShouldKeepDefendant(queryModel, defendant);
				result.ShouldBeFalse();
			}

		}
		[TestFixture]
		public class When_asked_to_FilterDefendants
		{
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude__Should_only_return_defendants_that_have_citations()
			{
				var defendants = new[]
				{
					new RavenSuitCaseDefendant
					{
						DefendantId = -200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation()
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 100,
						CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude
				};
				var result = SearchSuitCaseDefendantCitations.FilterDefendants(queryModel, defendants).ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().DefendantId.ShouldBeEqualTo(-200);
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Exclude_and_CitationFromDate_is_20211001__Should_only_return_defendants_that_have_citations_with_CitationDate_on_or_after_the_requested_date()
			{
				var defendants = new[]
				{
					new RavenSuitCaseDefendant
					{
						DefendantId = -200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation()
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = -300,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation
							{
								CitationDate = new DateTime(2021, 1, 1)
							}
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation
							{
								CitationDate = new DateTime(2021, 10, 1)
							}
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 300,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation
							{
								CitationDate = new DateTime(2021, 12, 31)
							}
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = -400,
						CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Exclude,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.FilterDefendants(queryModel, defendants).ToList();
				result.Count.ShouldBeEqualTo(2);
				var ids = result.Select(x => x.DefendantId).ToList();
				ids.ShouldContainAll(new[] { 200, 300 });
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include__Should_return_defendants_whether_they_have_citations_or_not()
			{
				var defendants = new[]
				{
					new RavenSuitCaseDefendant
					{
						DefendantId = -200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation()
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 100,
						CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include
				};
				var result = SearchSuitCaseDefendantCitations.FilterDefendants(queryModel, defendants).ToList();
				result.Count.ShouldBeEqualTo(2);
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Include_and_CitationFromDate_is_20211001__Should_return_defendants_that_DO_NOT_have_citations_AND_those_with_CitationDate_on_or_after_the_requested_date()
			{
				var defendants = new[]
				{
					new RavenSuitCaseDefendant
					{
						DefendantId = -200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation()
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = -300,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation
							{
								CitationDate = new DateTime(2021, 1, 1)
							}
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation
							{
								CitationDate = new DateTime(2021, 10, 1)
							}
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 300,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation
							{
								CitationDate = new DateTime(2021, 12, 31)
							}
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 400,
						CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Include,
					CitationDateFrom = new DateTime(2021, 10, 1)
				};
				var result = SearchSuitCaseDefendantCitations.FilterDefendants(queryModel, defendants).ToList();
				result.Count.ShouldBeEqualTo(3);
				var ids = result.Select(x => x.DefendantId).ToList();
				ids.ShouldContainAll(new []{200, 300, 400});
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only__Should_only_return_defendants_that_DO_NOT_have_citations()
			{
				var defendants = new[]
				{
					new RavenSuitCaseDefendant
					{
						DefendantId = -200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation()
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 100,
						CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only
				};
				var result = SearchSuitCaseDefendantCitations.FilterDefendants(queryModel, defendants).ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().DefendantId.ShouldBeEqualTo(100);
			}
			[Test][Retry(2)]
			public void Given_NoCitationIssued_is_Only_and_CitationDateTo_is_20211001__Should_only_return_defendants_that_DO_NOT_have_citations()
			{
				var defendants = new[]
				{
					new RavenSuitCaseDefendant
					{
						DefendantId = -200,
						CitationHistory = new[]
						{
							new RavenSuitDefendantCitation
							{
								CitationDate = new DateTime(2021, 12, 31)
							}
						}
					},
					new RavenSuitCaseDefendant
					{
						DefendantId = 100,
						CitationHistory = Array.Empty<RavenSuitDefendantCitation>()
					}
				};
				var queryModel = new AdvancedSuitCaseSearchQueryModel
				{
					NoCitationIssued = IncludeExcludeOnly.Only,
					CitationDateTo = new DateTime(2021, 12, 1)
				};
				var result = SearchSuitCaseDefendantCitations.FilterDefendants(queryModel, defendants).ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().DefendantId.ShouldBeEqualTo(100);
			}

		}
	}
}