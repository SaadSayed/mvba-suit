using System;

using JetBrains.Annotations;
using FluentAssert;

using NUnit.Framework;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[UsedImplicitly]
	public class ProcessTdhcaMobileHomeLiensTests
	{
		[TestFixture]
		public class When_asked_to_PopulateCauseNumbersAndJudgmentDates
		{
			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_NULL_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200520_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_mvba__should_set_AccountMvbaJudgmentDate_to_5SLASH20SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "mvba";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_NULL_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(7);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(7);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(7);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(7);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(7);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(4);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_ADASHa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("A-a");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(5);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(6);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(7);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"No current suit judgment date, but there is an account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_client_CauseNumber_is_aa_and_client_JudgmentDate_is_20200410_and_client_Comment_is_ee_and_mvba_CauseNumber_is_ADASHa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee_and_informationSource_is_taxoffice__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_set_AccountTaxOfficeCauseNumber_to_aa_and_AccountTaxOfficeJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				var accountClientSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = "taxoffice";

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeEqualTo("aa");
				result.AccountTaxOfficeJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(7);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"Account suit cause number is coming from the client",
					"Current suit cause number different than account client cause number",
					"Current suit judgment date different than account client judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_NULL_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"There is a current suit judgment date, but no account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_NULL_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_NULL__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(1);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"No current suit judgment date, but there is an account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200410_and_currentSuit_Comment_is_ee__should_set_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_4SLASH10SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeNull();
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_aa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_set_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_aa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeNull();
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("aa");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit judgment date different than account MVBA judgment date",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_NULL__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = null,
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(2);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_NULL_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = null,
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeNull();
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}

			[Test][Retry(2)]
			public void Given_mvba_CauseNumber_is_aa_and_mvba_JudgmentDate_is_20200410_and_mvba_Comment_is_ee_and_currentSuit_CauseNumber_is_ADASHa_and_currentSuit_JudgmentDate_is_20200520_and_currentSuit_Comment_is_ee__should_AccountMvbaCauseNumber_to_aa_and_AccountMvbaJudgmentDate_to_4SLASH10SLASH2020_and_ActiveSuitCauseNumber_to_ADASHa_and_ActiveSuitJudgmentDate_to_5SLASH20SLASH2020()
			{
				SuitInformation accountClientSuit = null;
				var accountMvbaSuit = new SuitInformation
				{
					CauseNumber = "aa",
					JudgmentDate = new DateTime(2020, 4, 10),
					Comment = "ee",
				};
				var currentSuit = new SuitInformation
				{
					CauseNumber = "A-a",
					JudgmentDate = new DateTime(2020, 5, 20),
					Comment = "ee",
				};
				const string informationSource = null;

				var result = new SuitAccountAuditInfo();
				ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(result, accountClientSuit, accountMvbaSuit, currentSuit, informationSource);
				result.AccountMvbaCauseNumber.ShouldBeEqualTo("aa");
				result.AccountMvbaJudgmentDate.ShouldBeEqualTo("4/10/2020");
				result.AccountTaxOfficeCauseNumber.ShouldBeNull();
				result.AccountTaxOfficeJudgmentDate.ShouldBeNull();
				result.ActiveSuitCauseNumber.ShouldBeEqualTo("A-a");
				result.ActiveSuitJudgmentDate.ShouldBeEqualTo("5/20/2020");
				result.Comments.Count.ShouldBeEqualTo(3);
				result.Comments.ShouldContainAll(new[]
				{
					"Current suit cause number different than account MVBA suit cause number",
					"ee"
				});
			}
		}
	}
}