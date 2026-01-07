using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Pacer;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataGroupTypeTests
	{
		[TestFixture]
		public class Given_a_party_with_type__Claims_Agent
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Claims Agent";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Claims_Register
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Claims Register";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Claims_and_Noticing_Agent
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Claims and Noticing Agent";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Consolidated_Debtor
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Consolidated-Debtor";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Counter_Defendant
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Counter-Defendant";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Creditor_Committee
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Creditor Committee";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Debtor_Designee
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Debtor Designee";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Debtor_In_Possession
		{
			[Test][Retry(2)]
			public void Should_match_Debtor()
			{
				const string partyType = "Debtor In Possession";
				var result = PacerDataGroupType.Debtor.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Foreign_Representative
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Foreign Representative";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Jnt_Admin_Debtor
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Jnt Admin Debtor";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Liquidating_Trust
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Liquidating Trust";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Liquidating_Trustee
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Liquidating Trustee";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Liquidator
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Liquidator";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Noticing_Claims_Agent
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Noticing / Claims Agent";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Petitioning_Creditor
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Petitioning Creditor";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Plaintiff
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Plaintiff";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__Successor_Trustee
		{
			[Test][Retry(2)]
			public void Should_match_OtherParticipant()
			{
				const string partyType = "Successor Trustee";
				var result = PacerDataGroupType.OtherParticipant.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__US_Trustee
		{
			[Test][Retry(2)]
			public void Should_match_US_Trustee()
			{
				const string partyType = "US Trustee";
				var result = PacerDataGroupType.UsTrustee.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__U_S_Trustee
		{
			[Test][Retry(2)]
			public void Should_match_U_S_Trustee()
			{
				const string partyType = "U.S. Trustee";
				var result = PacerDataGroupType.UsTrustee.IsMatch(new PacerDataGroup(new[] { partyType }));
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_a_party_with_type__U_S_Trustee_and_an_email_address
		{
			[Test][Retry(2)]
			public void Should_match_U_S_Trustee()
			{
				var lines = @"U.S. Trustee
US Trustee - Greenbelt, 11 
6305 Ivy Lane, Suite 600 
Greenbelt, MD 20770 
Email: USTPRegion04.GB.ECF@USDOJ.GOV".Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
				var result = PacerDataGroupType.UsTrustee.IsMatch(new PacerDataGroup(lines));
				result.ShouldBeTrue();
				result = PacerDataGroupType.Attorney.IsMatch(new PacerDataGroup(lines));
				result.ShouldBeFalse();
			}
		}

		[TestFixture]
		public class Given_a_debtor_with_an_email_address
		{
			[Test][Retry(2)]
			public void Should_not_assume_attorney()
			{
				var lines = @"Debtor
Thomas Zane Reeves 
PO Box 466 
Eagle Butte, SD 57625 
Dewey-SD 
SSN/ITIN: xxx-xx-2028 
Email: tomreeves2131@gmail.com".Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
				var result = PacerDataGroupType.Debtor.IsMatch(new PacerDataGroup(lines));
				result.ShouldBeTrue();
				result = PacerDataGroupType.Attorney.IsMatch(new PacerDataGroup(lines));
				result.ShouldBeFalse();
			}
		}
	}
}