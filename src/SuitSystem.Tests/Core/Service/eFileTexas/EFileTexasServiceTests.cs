using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Tests.Core.Service.eFileTexas
{
	[UsedImplicitly]
	public class EFileTexasServiceTests
	{
		/// <summary>
		/// bugz 42509
		/// </summary>
// ReSharper disable once ClassNeverInstantiated.Global
		public class When_asked_if_an_envelope_can_be_submitted_for_a_Case
		{
			[TestFixture]
			public class Given_an_initial_filing
			{
				private const bool IsInitialFiling = true;

				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_pending_filings_and_case_found_in_efiletexas__should_return_false()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeFalse();
				}

				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_pending_filings_and_case_not_found_in_efiletexas__should_return_false()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeFalse();
				}
				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_no_pending_filings_and_case_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}

				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_no_pending_filings_and_case_not_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}
				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_pending_filings_and_case_found_in_efiletexas__should_return_false()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeFalse();
				}

				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_pending_filings_and_case_not_found_in_efiletexas__should_return_false()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeFalse();
				}
				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_no_pending_filings_and_case_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}

				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_no_pending_filings_and_case_not_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}
			}
			[TestFixture]
			public class Given_a_subsequent_filing
			{
				private const bool IsInitialFiling = false;

				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_pending_filings_and_case_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}

				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_pending_filings_and_case_not_found_in_efiletexas__should_return_false()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeFalse();
				}
				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_no_pending_filings_and_case_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}

				[Test][Retry(2)]
				public void In_an_integrated_court_and_there_are_no_pending_filings_and_case_not_found_in_efiletexas__should_return_false()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = true;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeFalse();
				}
				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_pending_filings_and_case_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}

				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_pending_filings_and_case_not_found_in_efiletexas__should_return_false()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = true;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeFalse();
				}
				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_no_pending_filings_and_case_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = true;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}

				[Test][Retry(2)]
				public void In_a_non_integrated_court_and_there_are_no_pending_filings_and_case_not_found_in_efiletexas__should_return_true()
				{
					const bool caseFoundInEFileTexas = false;
					const bool hasPendingFilings = false;
					const bool isIntegratedCourt = false;
					var result = CanSubmitFiling.Check(IsInitialFiling, caseFoundInEFileTexas, hasPendingFilings, isIntegratedCourt);
					result.ShouldBeTrue();
				}
			}
		}
	}
}