using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	
	public class TrieTests
	{
		[TestFixture]
		public class Trie_MatchEndOf_tests_ignore_case
		{
			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__potential_shorter_match()
			{
				var trie = new Trie<string>(true, true);
				foreach (var key in new[] { "her", "er", "father" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("HEATHER");
				result.ShouldBeEqualTo("her");
			}

			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__input_same_length_as_expected_key_()
			{
				var trie = new Trie<string>(true, true);
				foreach (var key in new[] { "HE", "HER", "HERS" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("her");
				result.ShouldBeEqualTo("HER");
			}

			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__potential_longer_match_not_at_end()
			{
				var trie = new Trie<string>(true, true);
				foreach (var key in new[] { "HE", "SHE", "HIM", "HER" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("her he");
				result.ShouldBeEqualTo("HE");
			}

			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__no_matches()
			{
				var trie = new Trie<string>(true, true);
				foreach (var key in new[] { "HE", "SHE", "HIM", "HER" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("e");
				result.ShouldBeNull();
			}

		}
		[TestFixture]
		public class Trie_MatchEndOf_tests
		{
			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__potential_shorter_match()
			{
				var trie = new Trie<string>(true);
				foreach (var key in new[] { "her", "er", "father" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("heather");
				result.ShouldBeEqualTo("her");
			}

			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__input_same_length_as_expected_key_()
			{
				var trie = new Trie<string>(true);
				foreach (var key in new[] { "he", "her", "hers" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("her");
				result.ShouldBeEqualTo("her");
			}

			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__potential_longer_match_not_at_end()
			{
				var trie = new Trie<string>(true);
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("her he");
				result.ShouldBeEqualTo("he");
			}

			[Test][Retry(2)]
			public void Test_find_longest_matching_suffix__no_matches()
			{
				var trie = new Trie<string>(true);
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchEndOf("e");
				result.ShouldBeNull();
			}

		}
		[TestFixture]
		public class Trie_MatchContains_tests_ignore_case
		{
			[Test][Retry(2)]
			public void Test_find_trie_item_in_input__at_start()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "her", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("HEATHER");
				result.Count.ShouldBeEqualTo(2);
				result[0].ShouldBeEqualTo("heath");
				result[1].ShouldBeEqualTo("her");
			}
			[Test][Retry(2)]
			public void Test_find_trie_item_in_input__short_key_matches_multiple_times_return_it_once()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "j", "M" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("JMjm");
				result.Count.ShouldBeEqualTo(2);
				result[0].ShouldBeEqualTo("j");
				result[1].ShouldBeEqualTo("M");
			}

			[Test][Retry(2)]
			public void Test_trie_item_in_input__in_middle()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("EATHERS");
				result.Count.ShouldBeEqualTo(1);
				result[0].ShouldBeEqualTo("he");
			}
			[Test][Retry(2)]
			public void Test_trie_item_in_input__at_end()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "her", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("EATHER");
				result.Count.ShouldBeEqualTo(1);
				result[0].ShouldBeEqualTo("her");
			}
			[Test][Retry(2)]
			public void Test_trie_item_in_input__multiple_take_longest()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "heat", "heath", "at", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("HEATHER");
				result.Count.ShouldBeEqualTo(3);
				var ordered = result.OrderBy(x => x.Length).ToList();
				ordered[0].ShouldBeEqualTo("at");
				ordered[1].ShouldBeEqualTo("her");
				ordered[2].ShouldBeEqualTo("heath");
			}
			[Test][Retry(2)]
			public void Test_trie_item_in_input__not_found()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("GROG");
				result.Count.ShouldBeEqualTo(0);
			}
		}
		[TestFixture]
		public class Trie_MatchContains_tests
		{
			[Test][Retry(2)]
			public void Test_find_trie_item_in_input__at_start()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "her", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("heather");
				result.Count.ShouldBeEqualTo(2);
				result[0].ShouldBeEqualTo("heath");
				result[1].ShouldBeEqualTo("her");
			}
			[Test][Retry(2)]
			public void Test_find_trie_item_in_input__short_key_matches_multiple_times_return_it_once()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "j", "m" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("jmjm");
				result.Count.ShouldBeEqualTo(2);
				result[0].ShouldBeEqualTo("j");
				result[1].ShouldBeEqualTo("m");
			}
			[Test][Retry(2)]
			public void Test_trie_item_in_input__in_middle()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("eathers");
				result.Count.ShouldBeEqualTo(1);
				result[0].ShouldBeEqualTo("he");
			}
			[Test][Retry(2)]
			public void Test_trie_item_in_input__at_end()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "her", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("eather");
				result.Count.ShouldBeEqualTo(1);
				result[0].ShouldBeEqualTo("her");
			}
			[Test][Retry(2)]
			public void Test_trie_item_in_input__multiple_take_longest()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "heat", "heath", "at", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("heather");
				result.Count.ShouldBeEqualTo(3);
				var ordered = result.OrderBy(x => x.Length).ToList();
				ordered[0].ShouldBeEqualTo("at");
				ordered[1].ShouldBeEqualTo("her");
				ordered[2].ShouldBeEqualTo("heath");
			}
			[Test][Retry(2)]
			public void Test_trie_item_in_input__not_found()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchContains("grog");
				result.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class Trie_MatchStartOf_tests_ignore_case
		{
			[Test][Retry(2)]
			public void Test_find_longest_matching_prefix__input_longer_than_expected_key()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("HEATHER");
				result.ShouldBeEqualTo("heath");
			}

			[Test][Retry(2)]
			public void Test_find_matching_prefix__input_same_length_as_expected_key()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("HER");
				result.ShouldBeEqualTo("her");
			}

			[Test][Retry(2)]
			public void Test_find_matching_prefix__potential_longer_match()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "she", "him", "herd" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("HER");
				result.ShouldBeEqualTo("he");
			}

			[Test][Retry(2)]
			public void Test_find_matching_prefix__no_matches()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("TURTLE");
				result.ShouldBeNull();
			}
		}
		[TestFixture]
		public class Trie_MatchStartOf_tests
		{
			[Test][Retry(2)]
			public void Test_find_longest_matching_prefix__input_longer_than_expected_key()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("heather");
				result.ShouldBeEqualTo("heath");
			}

			[Test][Retry(2)]
			public void Test_find_matching_prefix__input_same_length_as_expected_key()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("her");
				result.ShouldBeEqualTo("her");
			}

			[Test][Retry(2)]
			public void Test_find_matching_prefix__potential_longer_match()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "she", "him", "herd" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("her");
				result.ShouldBeEqualTo("he");
			}

			[Test][Retry(2)]
			public void Test_find_matching_prefix__no_matches()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchStartOf("turtle");
				result.ShouldBeNull();
			}
		}
		[TestFixture]
		public class Trie_MatchExact_tests_ignore_Case
		{
			[Test][Retry(2)]
			public void Test_input_too_long()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("HEATHER");
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Test_match_found()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("HER");
				result.ShouldBeEqualTo("her");
			}

			[Test][Retry(2)]
			public void Test_match__potential_longer_match()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("HE");
				result.ShouldBeEqualTo("he");
			}

			[Test][Retry(2)]
			public void Test_match__too_short()
			{
				var trie = new Trie<string>(ignoreCase:true);
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("H");
				result.ShouldBeNull();
			}
		}
		[TestFixture]
		public class Trie_MatchExact_tests
		{
			[Test][Retry(2)]
			public void Test_input_too_long()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "heat", "heath", "hold" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("heather");
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Test_match_found()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("her");
				result.ShouldBeEqualTo("her");
			}

			[Test][Retry(2)]
			public void Test_match__potential_longer_match()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("he");
				result.ShouldBeEqualTo("he");
			}

			[Test][Retry(2)]
			public void Test_match__too_short()
			{
				var trie = new Trie<string>();
				foreach (var key in new[] { "he", "she", "him", "her" })
				{
					trie.Add(key, key);
				}

				var result = trie.MatchExact("h");
				result.ShouldBeNull();
			}
		}
	}
}