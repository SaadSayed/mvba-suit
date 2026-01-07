using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core.PacerData;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataDateFiledParserTests
	{
		[TestFixture]
		public class Given__Date_Filed__is_in_the_first_line_but_is_not_the_first_text_in_the_line : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_date_filed()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.LostRivers);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDateFiled>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
// ReSharper disable once PossibleInvalidOperationException
				@case.DateFiled.Value.ShouldBeEqualTo(new DateTime(2010, 3, 10));
			}
		}

		[TestFixture]
		public class Given_a_Case_that_already_has_a_file_date : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_not_replace_the_existing_file_date()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.StarlaSmith);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDateFiled>();
				var group = grouped.First(parser.IsMatch);

				var existingDateFiled = new DateTime(2011, 1, 10);
				var @case = new BankruptcyCase
					{
						DateFiled = existingDateFiled
					};
				parser.Populate(@case, group, false);
				@case.DateFiled.ShouldNotBeNull();
// ReSharper disable once PossibleInvalidOperationException
				@case.DateFiled.Value.ShouldBeEqualTo(existingDateFiled);
			}
		}

		[TestFixture]
		public class Given_a_day_greater_than_12_e_g__12_16_2011 : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_date_filed()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.StarlaSmith);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDateFiled>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
// ReSharper disable once PossibleInvalidOperationException
				@case.DateFiled.Value.ShouldBeEqualTo(new DateTime(2011, 12, 16));
			}
		}

		[TestFixture]
		public class Given_a_group_where_the_Date_filed_is_not_the_first_line : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_file_date()
			{
				const string lines = @"
Debtor disposition:  Standard Discharge
Date filed:      09/30/2011
Date terminated:      01/09/2012
Debtor discharged:      01/04/2012
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDateFiled>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.DateFiled.ShouldNotBeNull();
// ReSharper disable once PossibleInvalidOperationException
				@case.DateFiled.Value.ShouldBeEqualTo(new DateTime(2011, 9, 30));
			}
		}

		[TestFixture]
		public class Given_a_group_where_the_Date_filed_is_not_on_the_same_line_as_the_label : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_file_date()
			{
				const string lines = @"
Date filed:

  06/03/2016

341 meeting:

  07/15/2016

Deadline for objecting to discharge:

  09/13/2016
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDateFiled>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.DateFiled.ShouldNotBeNull();
// ReSharper disable once PossibleInvalidOperationException
				@case.DateFiled.Value.ShouldBeEqualTo(new DateTime(2016, 6, 3));
			}
		}

		[TestFixture]
		public class Given_day_and_month_less_than_10_e_g__08_02_2010 : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_date_filed()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDateFiled>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
// ReSharper disable once PossibleInvalidOperationException
				@case.DateFiled.Value.ShouldBeEqualTo(new DateTime(2010, 8, 2));
			}
		}
	}
}