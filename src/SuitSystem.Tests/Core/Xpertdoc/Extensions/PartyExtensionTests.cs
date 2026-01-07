using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Tests.Core.Xpertdoc.Extensions
{
	[UsedImplicitly]
	public class PartyExtensionTests
	{
		[TestFixture]
		public class When_asked_to_get_singular_or_plural_possessive_words_for_a_list_of_parties
		{
			private List<PartyModelForTemplates> _intervenors;
			private List<PartyModelForTemplates> _parties;
			private List<PartyModelForTemplates> _plaintiffs;
			private string _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_parties = new List<PartyModelForTemplates>();
				_plaintiffs = new List<PartyModelForTemplates>();
				_intervenors = new List<PartyModelForTemplates>();
			}

			[Test][Retry(2)]
			public void Given_a_empty_party_list()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(No_Parties)
					.Should(return_placeholder)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_single_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(One_intervenor)
					.Should(return_singular_possessive_intervenor)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_single_plaintiff()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(One_plaintiff)
					.Should(return_singular_possessive_plaintiff)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_more_than_one_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(More_than_one_intervenor)
					.Should(return_plural_possessive_intervenors)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_more_than_one_plaintiff()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(More_than_one_plaintiff)
					.Should(return_plural_possessive_plaintiffs)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_one_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(Multiple_plaintiffs_and_one_intervenor)
					.Should(return_plural_possessive_plaintiffs_and_singular_possessive_intervenor)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_multiple_intervenors()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(One_plaintiff_and_multiple_intervenors)
					.Should(return_singular_possessive_plaintiff_and_plural_possessive_intervenors)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_possessive_words)
					.With(One_plaintiff_and_one_intervenor)
					.Should(return_singular_possessive_plaintiff_and_singular_possessive_intervenor)
					.Verify();
			}

			private void Asked_to_get_singular_or_plural_possessive_words()
			{
				_plaintiffs.ForEach(x => _parties.Add(x));
				_intervenors.ForEach(x => _parties.Add(x));
				_result = _parties.ChooseSingularOrPluralPossessiveParty(_plaintiffs, _intervenors);
			}

			private void More_than_one_intervenor()
			{
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});

				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I2"
					});
			}

			private void More_than_one_plaintiff()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P2"
					});
			}

			private void Multiple_plaintiffs_and_one_intervenor()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P2"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
			}

			private static void No_Parties()
			{
			}

			private void One_intervenor()
			{
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
			}

			private void One_plaintiff()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
			}

			private void One_plaintiff_and_multiple_intervenors()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I2"
					});
			}

			private void One_plaintiff_and_one_intervenor()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
			}

			private void return_placeholder()
			{
				_result.ShouldBeEqualTo("Plaintiff/s and Intervenor/s");
			}

			private void return_plural_possessive_intervenors()
			{
				_result.ShouldBeEqualTo("Intervenors'");
			}

			private void return_plural_possessive_plaintiffs()
			{
				_result.ShouldBeEqualTo("Plaintiffs'");
			}

			private void return_plural_possessive_plaintiffs_and_singular_possessive_intervenor()
			{
				_result.ShouldBeEqualTo("Plaintiffs' and Intervenor's");
			}

			private void return_singular_possessive_intervenor()
			{
				_result.ShouldBeEqualTo("Intervenor's");
			}

			private void return_singular_possessive_plaintiff()
			{
				_result.ShouldBeEqualTo("Plaintiff's");
			}

			private void return_singular_possessive_plaintiff_and_plural_possessive_intervenors()
			{
				_result.ShouldBeEqualTo("Plaintiff's and Intervenors'");
			}

			private void return_singular_possessive_plaintiff_and_singular_possessive_intervenor()
			{
				_result.ShouldBeEqualTo("Plaintiff's and Intervenor's");
			}
		}

		[TestFixture]
		public class When_asked_to_get_singular_or_plural_words_for_a_list_of_parties
		{
			private List<PartyModelForTemplates> _intervenors;
			private List<PartyModelForTemplates> _parties;
			private List<PartyModelForTemplates> _plaintiffs;
			private string _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_parties = new List<PartyModelForTemplates>();
				_plaintiffs = new List<PartyModelForTemplates>();
				_intervenors = new List<PartyModelForTemplates>();
			}

			[Test][Retry(2)]
			public void Given_a_empty_party_list()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(No_Parties)
					.Should(return_placeholder)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_single_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(One_intervenor)
					.Should(return_singular_intervenor)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_single_plaintiff()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(One_plaintiff)
					.Should(return_singular_plaintiff)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_more_than_one_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(More_than_one_intervenor)
					.Should(return_plural_intervenors)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_more_than_one_plaintiff()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(More_than_one_plaintiff)
					.Should(return_plural_plaintiffs)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_and_one_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(Multiple_plaintiffs_and_one_intervenor)
					.Should(return_plural_plaintiffs_and_singular_intervenor)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_multiple_intervenors()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(One_plaintiff_and_multiple_intervenors)
					.Should(return_singular_plaintiff_and_plural_intervenors)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_and_one_intervenor()
			{
				Test.Static()
					.When(Asked_to_get_singular_or_plural_words)
					.With(One_plaintiff_and_one_intervenor)
					.Should(return_singular_plaintiff_and_singular_intervenor)
					.Verify();
			}

			private void Asked_to_get_singular_or_plural_words()
			{
				_plaintiffs.ForEach(x => _parties.Add(x));
				_intervenors.ForEach(x => _parties.Add(x));
				_result = _parties.ChooseSingularOrPluralParty(_plaintiffs, _intervenors);
			}

			private void More_than_one_intervenor()
			{
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});

				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I2"
					});
			}

			private void More_than_one_plaintiff()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P2"
					});
			}

			private void Multiple_plaintiffs_and_one_intervenor()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P2"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
			}

			private static void No_Parties()
			{
			}

			private void One_intervenor()
			{
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
			}

			private void One_plaintiff()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
			}

			private void One_plaintiff_and_multiple_intervenors()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I2"
					});
			}

			private void One_plaintiff_and_one_intervenor()
			{
				_plaintiffs.Add(new PlaintiffModelForTemplates
					{
						Name = "P1"
					});
				_intervenors.Add(new IntervenorModelForTemplates
					{
						Name = "I1"
					});
			}

			private void return_placeholder()
			{
				_result.ShouldBeEqualTo("Plaintiff/s and Intervenor/s");
			}

			private void return_plural_intervenors()
			{
				_result.ShouldBeEqualTo("Intervenors");
			}

			private void return_plural_plaintiffs()
			{
				_result.ShouldBeEqualTo("Plaintiffs");
			}

			private void return_plural_plaintiffs_and_singular_intervenor()
			{
				_result.ShouldBeEqualTo("Plaintiffs and Intervenor");
			}

			private void return_singular_intervenor()
			{
				_result.ShouldBeEqualTo("Intervenor");
			}

			private void return_singular_plaintiff()
			{
				_result.ShouldBeEqualTo("Plaintiff");
			}

			private void return_singular_plaintiff_and_plural_intervenors()
			{
				_result.ShouldBeEqualTo("Plaintiff and Intervenors");
			}

			private void return_singular_plaintiff_and_singular_intervenor()
			{
				_result.ShouldBeEqualTo("Plaintiff and Intervenor");
			}
		}
	}
}