using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Infrastructure.Messaging;

namespace SuitSystem.Tests.Core.Infrastructure.Messaging
{
	[UsedImplicitly]
	public class StartDataloadLoadTests
	{
		[TestFixture]
		public class When_asked_to_MergeDataloadRows__DelinquencyDate_tests
		{
			[Test][Retry(2)]
			public void Given_00000000_20180401_and_20180601__should_use_20180601()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = "20180401"
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate
                    },
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = "20180601"
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.DelinquencyDate.ShouldBeEqualTo("20180601");
			}

			[Test][Retry(2)]
			public void Given_20180401__should_use_20180401()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = "20180401"
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.DelinquencyDate.ShouldBeEqualTo("20180401");
			}

			[Test][Retry(2)]
			public void Given_20180401_and_00000000__should_use_20180401()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate
                    },
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = "20180401"
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.DelinquencyDate.ShouldBeEqualTo("20180401");
			}

			[Test][Retry(2)]
			public void Given_20180401_and_20180601__should_use_20180601()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = "20180601"
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = "",
						DelinquencyDate = "20180401"
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.DelinquencyDate.ShouldBeEqualTo("20180601");
			}
		}

		[TestFixture]
		public class When_asked_to_MergeDataloadRows__PaidIndicator_tests
		{
			[Test][Retry(2)]
			public void Given_a_group_with_all_blanks__should_use_no()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = ""
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = ""
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.No.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_all_half__should_use_half()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Half.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Half.DataloadFileCode
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.Half.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_all_no__should_use_no()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.No.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.No.DataloadFileCode
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.No.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_all_quarter__should_use_quarter()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.Quarter.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_all_yes__should_use_yes()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Yes.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Yes.DataloadFileCode
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.Yes.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_blank_and_half__should_use_half()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Half.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = ""
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.Half.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_blank_and_quarter__should_use_half()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = ""
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.Quarter.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_half_and_yes__should_throw()
			{
				Exception expectedException = null;
				try
				{
					var input = new List<DataloadAccountTaxRecord>
					{
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.Half.DataloadFileCode
						},
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.Yes.DataloadFileCode
						},
					};
					StartDataloadLoadAsync.MergeDataloadRows(input);
				}
				catch(Exception exception)
				{
					expectedException = exception;
				}
				Assert.That(expectedException?.Message, Is.EqualTo("a s1 2018 has both yes and non-yes paid indicators."));
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_no_and_half__should_use_half()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.No.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Half.DataloadFileCode
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.Half.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_no_and_quarter__should_use_half()
			{
				var input = new List<DataloadAccountTaxRecord>
				{
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.No.DataloadFileCode
					},
					new DataloadAccountTaxRecord
					{
						AccountNumber = "a",
						TaxYear = "2018",
						SubjurisdictionCode = "s1",
						PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode
					},
				};
				var result = StartDataloadLoadAsync.MergeDataloadRows(input);
				result.PaidIndicator.ShouldBeEqualTo(PaidIndicatorType.Quarter.Key);
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_no_and_yes__should_throw()
			{
				Exception expectedException = null;
				try
				{
					var input = new List<DataloadAccountTaxRecord>
					{
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.No.DataloadFileCode
						},
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.Yes.DataloadFileCode
						},
					};
					StartDataloadLoadAsync.MergeDataloadRows(input);
				}
				catch (Exception exception)
				{
					expectedException = exception;
				}
				Assert.That(expectedException?.Message, Is.EqualTo("a s1 2018 has both yes and non-yes paid indicators."));
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_quarter_and_half__should_throw()
			{
				Exception expectedException = null;
				try
				{
					var input = new List<DataloadAccountTaxRecord>
					{
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode
						},
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.Half.DataloadFileCode
						},
					};
					StartDataloadLoadAsync.MergeDataloadRows(input);
				}
				catch (Exception exception)
				{
					expectedException = exception;
				}
                Assert.That(expectedException?.Message, Is.EqualTo("a s1 2018 has both half and quarter paid indicators."));
			}

			[Test][Retry(2)]
			public void Given_a_group_with_both_quarter_and_yes__should_throw()
			{
				Exception expectedException = null;
				try
				{
					var input = new List<DataloadAccountTaxRecord>
					{
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode
						},
						new DataloadAccountTaxRecord
						{
							AccountNumber = "a",
							TaxYear = "2018",
							SubjurisdictionCode = "s1",
							PaidIndicator = PaidIndicatorType.Yes.DataloadFileCode
						},
					};
					StartDataloadLoadAsync.MergeDataloadRows(input);
				}
				catch (Exception exception)
				{
					expectedException = exception;
				}
                Assert.That(expectedException?.Message, Is.EqualTo("a s1 2018 has both yes and non-yes paid indicators."));			
            }
		}
	}
}