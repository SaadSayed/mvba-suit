using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Tests.Core.Xpertdoc.Model
{
	[UsedImplicitly]
	public class PartiesRepresentedTests
	{
		[TestFixture]
		public class When_asked_to_convert_PartiesRepresented_to_a_string
		{
			private NonMvbaAttorney _defendantAdLitemAttorney;
			private NonMvbaAttorney _defendantAttorney;
			private NonMvbaAttorney _externalAttorney = new NonMvbaAttorney();
			private PartiesRepresentedModelForTemplates _partiesRepresented;
			private string _representation;
			private Attorney _signingAttorney;

			[SetUp]
			public void BeforeEachTest()
			{
				_partiesRepresented = new PartiesRepresentedModelForTemplates();
				_defendantAdLitemAttorney = new NonMvbaAttorney
				{
					Name = "Ad Litem Attorney Name"
				};
				_defendantAttorney = new NonMvbaAttorney
				{
					Name = "Defendant Attorney Name"
				};
				_externalAttorney = new NonMvbaAttorney
				{
					Name = "External Attorney Name"
				};
				_signingAttorney = new Attorney
				{
					Name = "Signing Attorney Name"
				};
			}

			[Test][Retry(2)]
			public void Given_an_attorney_that_is_representing_both_mvba_client_and_non_mvba_client_actual_intervenor()
			{
				Test.Given(_partiesRepresented)
					.When(() => Asked_to_get_parties_represented(_signingAttorney))
					.With(Attorney_representing_mvba_client)
					.With(Attorney_representing_non_mvba_client_actual_intervenor)
					.Should(Return_appropriate_plaintiff_attorney_description)
					.Should(Return_appropriate_intervenor_attorney_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_attorney_that_is_representing_both_mvba_client_and_non_mvba_client_potential_intervenor()
			{
				Test.Given(_partiesRepresented)
					.When(() => Asked_to_get_parties_represented(_signingAttorney))
					.With(Attorney_representing_mvba_client)
					.With(Attorney_representing_non_mvba_client_potential_intervenor)
					.Should(Return_appropriate_plaintiff_attorney_description)
					.Should(Return_appropriate_intervenor_attorney_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_attorney_that_is_representing_defendant_ad_litem()
			{
				Test.Given(_partiesRepresented)
					.When(() => Asked_to_get_parties_represented(_defendantAdLitemAttorney))
					.With(Attorney_representing_ad_litem)
					.Should(Return_appropriate_ad_litem_attorney_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_attorney_that_is_representing_defendants()
			{
				Test.Given(_partiesRepresented)
					.When(() => Asked_to_get_parties_represented(_defendantAttorney))
					.With(Attorney_representing_defendant)
					.Should(Return_appropriate_defendant_attorney_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_attorney_that_is_representing_mvba_client()
			{
				Test.Given(_partiesRepresented)
					.When(() => Asked_to_get_parties_represented(_signingAttorney))
					.With(Attorney_representing_mvba_client)
					.Should(Return_appropriate_plaintiff_attorney_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_attorney_that_is_representing_non_mvba_client()
			{
				Test.Given(_partiesRepresented)
					.When(() => Asked_to_get_parties_represented(_externalAttorney))
					.With(Attorney_representing_non_mvba_client_actual_intervenor)
					.Should(Return_appropriate_intervenor_attorney_description)
					.Verify();
			}

			private void Asked_to_get_parties_represented(IHaveAttorneyForText attorney)
			{
				_representation = _partiesRepresented.GetPartyTypesRepresented(attorney);
			}

			private void Attorney_representing_ad_litem()
			{
				_partiesRepresented.AddAdLitem(_defendantAdLitemAttorney.Name, 0);
			}

			private void Attorney_representing_defendant()
			{
				_partiesRepresented.AddDefendant(_defendantAttorney.Name, 0);
			}

			private void Attorney_representing_mvba_client()
			{
				_partiesRepresented.AddPlaintiff(_signingAttorney.Name, 0, false);
			}

			private void Attorney_representing_non_mvba_client_actual_intervenor()
			{
				_partiesRepresented.AddActualIntervenor(_externalAttorney.Name, 0, false);
			}

			private void Attorney_representing_non_mvba_client_potential_intervenor()
			{
				_partiesRepresented.AddPotentialIntervenor(_externalAttorney.Name, 0, false);
			}

			private void Return_appropriate_ad_litem_attorney_description()
			{
				_representation.ShouldContain("ATTORNEY AD LITEM");
			}

            private void Return_appropriate_defendant_attorney_description()
			{
				_representation.ShouldContain("DEFENDANT");
			}

			private void Return_appropriate_intervenor_attorney_description()
			{
				_representation.ShouldContain("INTERVENOR");
			}

			private void Return_appropriate_plaintiff_attorney_description()
			{
				_representation.ShouldContain(new Attorney().AttorneysForText);
			}
		}
	}
}