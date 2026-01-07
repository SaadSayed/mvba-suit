using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	[TestFixture]
	public class TheSoftwareGroupRecordTypeTests
	{
		[Test][Retry(2)]
		public void CanIdentifyIntroType()
		{
			const string data = "03/07/198:04 PM PART          CGR;SGR;SGRF;SGRR;EGR;SME;SMEF;EME                                                                                                                                                                                                                                                                          LIMESTONETAX                                                                                                                                                                                                                                              1                                                                                                                                                                                          1                                                                                                                                                                                                                                                                              ";
			TheSoftwareGroupRecordType.Intro.IsMatch(data, 1).ShouldBeTrue();
		}
		[Test][Retry(2)]
		public void CanIdentifyTaxRecordType_Default()
		{
			const string data = "SGR            N116623   N116623                  MITCHELL ENERGY CORP-SUPSENCE                                                                                                                             LEASE V2402 WILD TURKEY M R PALACIOS  MITCHELL ENERGY CORPOR RI 0.004895  A21  BLOCK 168081                                                                               000000224300000004830000000000  0000000000000000000000000000000000000000000000097500000000002000        0000000000                                           O110197   0000003701                                                                                                                    03/07/19                                                                                                                2N116623                                                                                                                                                                                                                                                   ";
			TheSoftwareGroupRecordType.TaxRecord.IsMatch(data, 0).ShouldBeTrue();
		}
		[Test][Retry(2)]
		public void CanIdentifyTaxRecordType_AddSitus()
		{
			const string data = "CNA            M54487    55-006-1072              DIAZ  R                            100 LEE ST                         SPACE 7                            NAVASOTA                 TX        77868         M0055.6 - L & M Mobile Home Park  SPACE 7  SERIAL # 09547  TITLE # 00651465  LABEL # TEX0357515  MAKE Conner  MODEL CONNER                                                SPACE 7 NAVASOTA  TX  77868                                                                         000000270000000012320000000000000000000000000000694000000000000000006940000000252200000009382013        0000000000                                           O0007420  00000025220000000938                                                             0     06/06/14                               07/09/19                                                                                                                2                                                                                                                                                      ";
			TheSoftwareGroupRecordType.TaxRecord.IsMatch(data, 0).ShouldBeTrue();
		}
		[Test][Retry(2)]
		public void CanIdentifyTotalsType()
		{
			const string data = "TOTALS CGR  000000025400250000000000895643000000026295893SGR  000000145987861000000032758337000000178746198SGRF 000000000427396000000000097042000000000524438SGRR 000000000839072000000000186787000000001025859SME  000000123343137000000007319516000000130662653SMEF 000000001630230000000000070657000000001700887                                                                                                                                                                                                                                                                                                                                                                                                                                                                            3                                                                                                                                                                                                                                                                              ";
			TheSoftwareGroupRecordType.Totals.IsMatch(data, 0).ShouldBeTrue();
		}

		[Test][Retry(2)]
		public void CanIdentifySummaryType()
		{
			const string data = "1         1         4                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         ";
			TheSoftwareGroupRecordType.Summary.IsMatch(data, 0).ShouldBeTrue();
		}
	}
}
