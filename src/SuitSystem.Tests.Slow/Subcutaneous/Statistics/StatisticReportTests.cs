using System;
using System.Globalization;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Statistics
{
	[UsedImplicitly]
	public class StatisticReportTests
	{
		[UsedImplicitly]
		[TestFixture]
		public class When_asked_for_a_Jurisdiction_report_with_history_excluded : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_Suit_Filed_having_1_PropertyAccount_having_2_TractTaxRecords_in_each_of_4_Subjurisdictions_and_Case_having_4_Defendants()
			{
				var baseTaxes2009 = new[] { 256.78m, 654.10m, 44.48m, 67.24m };
				var baseTaxes2010 = new[] { 261.22m, 654.10m, 47.10m, 62.79m };
				const int taxYear2009 = 2009;
				const int taxYear2010 = 2010;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var currentDate = new DateTime(2011, 5, 26);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(currentDate);

				var court =TestObjects.AnyCourt;

				var firstSubjurisdiction =TestObjects.AnySubjurisdiction;
				firstSubjurisdiction.ContractShortName = "1st Subjurisdiction";
				var secondSubjurisdiction =TestObjects.GetNewSubjurisdiction();
				secondSubjurisdiction.ContractShortName = "2nd Subjurisdiction";
				var thirdSubjurisdiction =TestObjects.GetNewSubjurisdiction();
				thirdSubjurisdiction.ContractShortName = "3rd Subjurisdiction";
				var fourthSubjurisdiction =TestObjects.GetNewSubjurisdiction();
				fourthSubjurisdiction.ContractShortName = "4th Subjurisdiction";
				var fileDate = new DateTime(2011, 4, 19);
				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Name = "Defendant 1")
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Name = "Defendant 2")
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Name = "Defendant 3")
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Name = "Defendant 4")
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2009, baseTaxes2009[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2009, baseTaxes2009[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2009, baseTaxes2009[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2009, baseTaxes2009[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2010, baseTaxes2010[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2010, baseTaxes2010[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2010, baseTaxes2010[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2010, baseTaxes2010[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.Edit()
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = fileDate)
					.Set(x => x.CauseNumber = "SPBPRW")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(TestObjects.AnyJurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();
				statistics.Count.ShouldBeEqualTo(4 /* # subjur */ * 1 /* # properties */ * 4 /* # defendants */);

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTaxes2009.Sum() + baseTaxes2010.Sum());
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				int reportedDefendantCount = Convert.ToInt32(first.Defendants);
				reportedDefendantCount.ShouldBeEqualTo(4);
				var sumTotalDueFromStatistics = statistics.Sum(x => x.TotalDue) / reportedDefendantCount;

				reportedTotalDue.ShouldBeEqualTo(sumTotalDueFromStatistics);
				DateTime eventDate = Convert.ToDateTime(first.EventDate);
				eventDate.ShouldBeEqualTo(fileDate);
				DateTime createDate = Convert.ToDateTime(first.CreateDate);
				createDate.Date.ShouldBeEqualTo(currentDate);
			}

			[Test][Retry(2)]
			public void Given_Suit_Filed_2_times_and_FileDate_the_second_time_is_after_that_of_the_first_time__should_use_event_date_from_most_recently_created_statistic()
			{
				var baseTaxes2007 = new[] { 256.78m };
				const int taxYear2007 = 2009;

				var currentDate = new DateTime(2012, 5, 26);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(currentDate);

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var firstSubjurisdiction =TestObjects.AnySubjurisdiction;
				firstSubjurisdiction.ContractShortName = "1st Subjurisdiction";
				var fileDate = new DateTime(2011, 11, 29);

				var court =TestObjects.AnyCourt;

				var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Name = "Defendant 1")
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2007, baseTaxes2007[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.Edit()
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = fileDate)
					.Set(x => x.CauseNumber = "KLGXLJ")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = null)
					.Set(x => x.CauseNumber = null)
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update();

				currentDate = new DateTime(2012, 5, 27);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(currentDate);
				var fileDate2 = new DateTime(2011, 12, 29);


				var report = @case
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = fileDate2)
					.Set(x => x.CauseNumber = "KLGXLJ")
					.Update()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(TestObjects.AnyJurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();
				statistics.Count.ShouldBeEqualTo(3);

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTaxes2007.Sum());
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				int reportedDefendantCount = Convert.ToInt32(first.Defendants);
				reportedDefendantCount.ShouldBeEqualTo(1);
				var totalDueFromStatistics = statistics.Last().TotalDue;

				reportedTotalDue.ShouldBeEqualTo(totalDueFromStatistics);
				DateTime eventDate = Convert.ToDateTime(first.EventDate);
				eventDate.ShouldBeEqualTo(fileDate2);
				DateTime createDate = Convert.ToDateTime(first.CreateDate);
				createDate.Date.ShouldBeEqualTo(currentDate);
			}

			[Test][Retry(2)]
			public void Given_Suit_Filed_2_times_and_FileDate_the_second_time_is_before_that_of_the_first_time__should_use_event_date_from_most_recently_created_statistic()
			{
				var baseTaxes2007 = new[] { 256.78m };
				const int taxYear2007 = 2009;

				var currentDate = new DateTime(2012, 5, 26);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(currentDate);

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var firstSubjurisdiction =TestObjects.AnySubjurisdiction;
				firstSubjurisdiction.ContractShortName = "1st Subjurisdiction";
				var fileDate = new DateTime(2009, 1, 1);
				var court =TestObjects.AnyCourt;

				var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Name = "Defendant 1")
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2007, baseTaxes2007[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.Edit()
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = fileDate)
					.Set(x => x.CauseNumber = "NTFYNS")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = null)
					.Set(x => x.CauseNumber = null)
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update();

				currentDate = new DateTime(2012, 5, 27);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(currentDate);
				var fileDate2 = new DateTime(1996, 9, 4);


				var report = @case
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = fileDate2)
					.Set(x => x.CauseNumber = "NTFYNS")
					.Update()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(TestObjects.AnyJurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();
				statistics.Count.ShouldBeEqualTo(3);

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTaxes2007.Sum());
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				int reportedDefendantCount = Convert.ToInt32(first.Defendants);
				reportedDefendantCount.ShouldBeEqualTo(1);
				var totalDueFromStatistics = statistics.Last().TotalDue;

				reportedTotalDue.ShouldBeEqualTo(totalDueFromStatistics);
				DateTime eventDate = Convert.ToDateTime(first.EventDate);
				eventDate.ShouldBeEqualTo(fileDate2);
				DateTime createDate = Convert.ToDateTime(first.CreateDate);
				createDate.Date.ShouldBeEqualTo(currentDate);

			}


			[Test][Retry(2)]
			public void Given_Suit_Filed_having_2_PropertyAccounts_having_4_TractTaxRecords_in_each_of_4_Subjurisdictions_and_Case_having_1_Defendant()
			{
				var prop1BaseTaxes2007 = new[] { 50.81000m, 154.65000m, 8.76000m, 12.98000m };
				var prop1BaseTaxes2008 = new[] { 205.69000m, 618.30000m, 35.49000m, 52.81000m };
				var prop1BaseTaxes2009 = new[] { 204.86000m, 618.30000m, 35.48000m, 53.65000m };
				var prop1BaseTaxes2010 = new[] { 208.41000m, 618.30000m, 37.57000m, 50.10000m };

				var prop2BaseTaxes2007 = new[] { 25.42000m, 77.34000m, 4.38000m, 6.49000m };
				var prop2BaseTaxes2008 = new[] { 249.77000m, 750.79000m, 43.09000m, 64.13000m };
				var prop2BaseTaxes2009 = new[] { 248.76000m, 750.79000m, 43.09000m, 65.14000m };
				var prop2BaseTaxes2010 = new[] { 253.07000m, 750.79000m, 45.62000m, 60.83000m };

				const int taxYear2007 = 2007;
				const int taxYear2008 = 2008;
				const int taxYear2009 = 2009;
				const int taxYear2010 = 2010;

				var currentDate = new DateTime(2011, 7, 7);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(currentDate);
				var taxCalculationMonth = GetMonthsDropDownList.GetItem(currentDate.Month);
				var taxCalculationYear = currentDate.Year;


				var firstSubjurisdiction =TestObjects.AnySubjurisdiction;
				firstSubjurisdiction.ContractShortName = "1st Subjurisdiction";
				var secondSubjurisdiction =TestObjects.GetNewSubjurisdiction();
				secondSubjurisdiction.ContractShortName = "2nd Subjurisdiction";
				var thirdSubjurisdiction =TestObjects.GetNewSubjurisdiction();
				thirdSubjurisdiction.ContractShortName = "3rd Subjurisdiction";
				var fourthSubjurisdiction =TestObjects.GetNewSubjurisdiction();
				fourthSubjurisdiction.ContractShortName = "4th Subjurisdiction";

				var fileDate = new DateTime(2011, 4, 28);
				var court =TestObjects.AnyCourt;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Name = "Defendant 1")
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2007, prop1BaseTaxes2007[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2007, prop1BaseTaxes2007[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2007, prop1BaseTaxes2007[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2007, prop1BaseTaxes2007[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2008, prop1BaseTaxes2008[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2008, prop1BaseTaxes2008[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2008, prop1BaseTaxes2008[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2008, prop1BaseTaxes2008[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2009, prop1BaseTaxes2009[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2009, prop1BaseTaxes2009[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2009, prop1BaseTaxes2009[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2009, prop1BaseTaxes2009[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2010, prop1BaseTaxes2010[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2010, prop1BaseTaxes2010[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2010, prop1BaseTaxes2010[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2010, prop1BaseTaxes2010[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.GotoTract()
					.NewPropertyAccount()
					.Save()

					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2007, prop2BaseTaxes2007[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2007, prop2BaseTaxes2007[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2007, prop2BaseTaxes2007[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2007, prop2BaseTaxes2007[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2007))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2008, prop2BaseTaxes2008[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2008, prop2BaseTaxes2008[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2008, prop2BaseTaxes2008[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2008, prop2BaseTaxes2008[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2008))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2009, prop2BaseTaxes2009[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2009, prop2BaseTaxes2009[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2009, prop2BaseTaxes2009[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2009, prop2BaseTaxes2009[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2009))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2010, prop2BaseTaxes2010[0], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2010, prop2BaseTaxes2010[1], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(thirdSubjurisdiction.Id, taxYear2010, prop2BaseTaxes2010[2], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(fourthSubjurisdiction.Id, taxYear2010, prop2BaseTaxes2010[3], SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2010))
					.Set(x => x.TaxCalculationMonth.SelectedValue = taxCalculationMonth)
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()

					.ReturnToCase()
					.Edit()
					.Set(x => x.JudgmentDate = null)
					.Set(x => x.FileDate = fileDate)
					.Set(x => x.CauseNumber = "LSDSGV")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(TestObjects.AnyJurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();
				statistics.Count.ShouldBeEqualTo(4 /* # subjur */ * 2 /* # properties */ * 1 /* # defendants */);

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(prop1BaseTaxes2007.Sum() + prop1BaseTaxes2008.Sum() + prop1BaseTaxes2009.Sum() + prop1BaseTaxes2010.Sum() + prop2BaseTaxes2007.Sum() + prop2BaseTaxes2008.Sum() + prop2BaseTaxes2009.Sum() + prop2BaseTaxes2010.Sum());
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);

				int reportedDefendantCount = Convert.ToInt32(first.Defendants);
				reportedDefendantCount.ShouldBeEqualTo(1);

				var sumTotalDueFromStatistics = statistics.Sum(x => x.TotalDue) / reportedDefendantCount;

				reportedTotalDue.ShouldBeEqualTo(sumTotalDueFromStatistics);
				DateTime eventDate = Convert.ToDateTime(first.EventDate);
				eventDate.ShouldBeEqualTo(fileDate);
				DateTime createDate = Convert.ToDateTime(first.CreateDate);
				createDate.Date.ShouldBeEqualTo(currentDate);
			}


			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_1_TractTaxRecord_and_PreSuitDemandLetter_is_generated()
			{
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 1, 2));
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;
				const int taxYear = 2009;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				DateTime eventDate = Convert.ToDateTime(first.EventDate);
				DateTime createDate = Convert.ToDateTime(first.CreateDate);
				eventDate.Date.ShouldBeGreaterThanOrEqualTo(createDate.Date);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_2_TractTaxRecords_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const decimal thirdBaseTax = 289.55m;
				const decimal thirdTotalDue = 327.19m;
				const decimal fourthBaseTax = 1242.78m;
				const decimal fourthTotalDue = 1404.34m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2010;
				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction();
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear1, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear2, thirdBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, fourthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax + thirdBaseTax + fourthBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue + thirdTotalDue + fourthTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
                    })
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const int taxYear1 = 2009;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear1, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic second = report[0];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const int taxYear = 2009;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2); // 1 for personal liability, 1 for lienholder
				dynamic second = report[0];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic second = report[0];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;
				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic second = report[0];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_a_statistic_was_generated_without_an_event_date_the_report_should_return_the_create_date_as_the_event_date()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;
				const int taxYear = 2009;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.Petition)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				var rawStatistics = Repository.GetAll<Statistic>().ToList();
				rawStatistics.Count.ShouldBeEqualTo(1);
				rawStatistics.First().EventDate.ShouldBeNull();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedDefendantCount = Convert.ToInt32(first.Defendants);
				reportedDefendantCount.ShouldBeEqualTo(1);
				DateTime eventDate = Convert.ToDateTime(first.EventDate);
				DateTime createDate = Convert.ToDateTime(first.CreateDate);
				eventDate.Date.ShouldBeGreaterThanOrEqualTo(createDate.Date);
			}
		}

		[UsedImplicitly]
		[TestFixture]
		public class When_asked_for_a_Jurisdiction_report_with_history_included : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_1_TractTaxRecord_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLettersCount = Convert.ToInt32(first.Letters);
				reportedLettersCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_2_TractTaxRecords_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const decimal thirdBaseTax = 289.55m;
				const decimal thirdTotalDue = 327.19m;
				const decimal fourthBaseTax = 1242.78m;
				const decimal fourthTotalDue = 1404.34m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2010;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction();
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear1, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear2, thirdBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, fourthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax + thirdBaseTax + fourthBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue + thirdTotalDue + fourthTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const int taxYear = 2009;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const int taxYear = 2009;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.AnySubjurisdiction;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction();
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.JurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
			}
		}

		[UsedImplicitly]
		[TestFixture]
		public class When_asked_for_a_Subjurisdiction_report_with_history_excluded : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_1_TractTaxRecord_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.Subjurisdiction.SelectedValues.Add(new KeyValue(subjurisdiction.Key, subjurisdiction.ContractSortName)))
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const int taxYear = 2009;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic second = report[0];
				if (second.Subjurisdiction.Replace("\"", "") != subjurisdiction2.ContractSortName)
				{
					second = report[1];
				}
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2); // 2 subjurisdictions
				dynamic second = report[1];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_2_TractTaxRecords_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const decimal thirdBaseTax = 289.55m;
				const decimal fourthBaseTax = 1242.78m;
				const decimal fourthTotalDue = 1404.34m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2010;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear1, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear2, thirdBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, fourthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2); // 2 subjurisdictions
				dynamic second = report[1];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax + fourthBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue + fourthTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2); // 2 subjurisdictions
				dynamic second = report[1];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2); // 2 subjurisdictions
				dynamic second = report[1];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2); // 1 personal, 1 lienholder
				dynamic second = report[0];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("999");
				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(4); // 2 subjurisdictions, 1 personal, 1 lienholder
				dynamic fourth = report[1];
				decimal reportedBaseTax = decimal.Parse(fourth.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(fourth.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(fourth.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(fourth.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = fourth.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2); // 1 personal, 1 lienholder
				dynamic second = report[0];
				decimal reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(4); // 2 subjurisdictions, 1 personal, 1 lienholder
				dynamic fourth = report[1];
				decimal reportedBaseTax = decimal.Parse(fourth.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(fourth.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(fourth.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(fourth.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = fourth.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}
		}

		[UsedImplicitly]
		[TestFixture]
		public class When_asked_for_a_Subjurisdiction_report_with_history_included : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_1_TractTaxRecord_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLettersCount = Convert.ToInt32(first.Letters);
				reportedLettersCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_1_PropertyAccount_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const int taxYear = 2009;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_1_Subjurisdiction_2_TractTaxRecords_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_1_TractTaxRecord_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_1_Defendant_2_PropertyAccounts_2_Subjurisdictions_2_TractTaxRecords_each_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const decimal thirdBaseTax = 289.55m;
				const decimal thirdTotalDue = 327.19m;
				const decimal fourthBaseTax = 1242.78m;
				const decimal fourthTotalDue = 1404.34m;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear1 = 2009;
				const int taxYear2 = 2010;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear1, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear2, thirdBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, fourthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + thirdBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + thirdTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax + fourthBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue + fourthTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(1);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_1_Capacity_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(2);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal baseTax = 272.28m;
				const decimal totalDue = 418.21m;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(baseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(totalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_1_PropertyAccount_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 1978.01m;
				const int taxYear = 2009;
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(4);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic second = report[2];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);

				dynamic third = report[1];
				reportedBaseTax = decimal.Parse(third.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				reportedTotalDue = decimal.Parse(third.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				reportedLetterCount = Convert.ToInt32(third.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(third.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = third.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic fourth = report[3];
				reportedBaseTax = decimal.Parse(fourth.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(fourth.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(fourth.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(fourth.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = fourth.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_1_Subjurisdiction_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;

				var subjurisdiction =TestObjects.AnySubjurisdiction;

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction.Jurisdiction)
					.Set(x => x.IncludeHistory = true)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(2);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);

				dynamic second = report[1];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(2);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction.ContractSortName);
			}

			[Test][Retry(2)]
			public void Given_Case_having_2_Defendants_2_Capacities_2_PropertyAccounts_2_Subjurisdictions_and_PreSuitDemandLetter_is_generated()
			{
				const decimal firstBaseTax = 272.28m;
				const decimal firstTotalDue = 418.21m;
				const decimal secondBaseTax = 1287.77m;
				const decimal secondTotalDue = 2163.46m;

				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear1 = 2009;
				const int taxYear2 = 2008;

				var subjurisdiction1 =TestObjects.GetNewSubjurisdiction("000");
				var subjurisdiction2 =TestObjects.GetNewSubjurisdiction("999");

				subjurisdiction1.Jurisdiction.ShouldBeEqualTo(subjurisdiction2.Jurisdiction);

				var report = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction1.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.GotoTract()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction2.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
					})
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
					})
					.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
					{
						SelectedValue =CountriesDropDownList.GetItem(Country.UnitedStates)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitDemandLetter)
					.GotoGenerationDetails()
					.SelectAllDefendants()
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate()
					.ReturnToCase()
					.GotoStatisticsReport()
					.SetStatisticReportGranularityType(StatisticReportGranularityType.SubjurisdictionStatistics)
					.AddJurisdiction(subjurisdiction1.Jurisdiction)
					.SetStatisticReportTypeGranularity(StatisticReportTypeGranularity.AllReportTypes)
					.Set(x => x.IncludeHistory = true)
					.DownloadDetails();

				report.Count.ShouldBeEqualTo(4);
				dynamic first = report[0];
				decimal reportedBaseTax = decimal.Parse(first.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				decimal reportedTotalDue = decimal.Parse(first.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				int reportedLetterCount = Convert.ToInt32(first.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				int reportedPropertyCount = Convert.ToInt32(first.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				string subjurisdictionName = first.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic second = report[2];
				reportedBaseTax = decimal.Parse(second.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(second.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(second.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(second.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = second.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);

				dynamic third = report[1];
				reportedBaseTax = decimal.Parse(third.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(firstBaseTax);
				reportedTotalDue = decimal.Parse(third.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(firstTotalDue);
				reportedLetterCount = Convert.ToInt32(third.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(third.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = third.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction1.ContractSortName);

				dynamic fourth = report[3];
				reportedBaseTax = decimal.Parse(fourth.BaseTax, NumberStyles.Currency);
				reportedBaseTax.ShouldBeEqualTo(secondBaseTax);
				reportedTotalDue = decimal.Parse(fourth.TotalDue, NumberStyles.Currency);
				reportedTotalDue.ShouldBeEqualTo(secondTotalDue);
				reportedLetterCount = Convert.ToInt32(fourth.Letters);
				reportedLetterCount.ShouldBeEqualTo(1);
				reportedPropertyCount = Convert.ToInt32(fourth.Properties);
				reportedPropertyCount.ShouldBeEqualTo(1);
				subjurisdictionName = fourth.Subjurisdiction;
				subjurisdictionName.Replace("\"", "").ShouldBeEqualTo(subjurisdiction2.ContractSortName);
			}
		}
	}
}