using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Dataload
{
	/// <summary>
	/// code in this file adapted from https://dotnetfiddle.net/TBAfay
	/// </summary>


	public class Trie<TValue>
		where TValue : IEquatable<TValue>
	{
		private readonly bool _reverse;
		private readonly bool _ignoreCase;

		#region Trie<T,V> interface implementation

		private TrieNode Root { get; set; }

		private int _count;

		private class TrieNode
		{
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			// ReSharper disable once UnusedAutoPropertyAccessor.Local
			private TrieNode Parent { get; }

            [CanBeNull]
			public IDictionary<char, TrieNode> Children { get; set; }

			public TValue Value { get; set; }

			public bool HasValue { get; set; }

			// we store the full key for nodes that have values; this is necessary to implement the c# dictionary interface in a generic, but would be more space-efficient if we only stored the last letter
			public string FullKey { get; set; }

			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			// ReSharper disable once UnusedAutoPropertyAccessor.Local
			// ReSharper disable once MemberCanBePrivate.Local
			public char LastLetter { get; }

			public TrieNode(TrieNode parent, char lastLetter)
				: this()
			{
				Parent = parent;
				LastLetter = lastLetter;
			}

			public TrieNode()
			{
				HasValue = false;
			}
		}

		public Trie(bool reverse=false, bool ignoreCase=false)
		{
			_reverse = reverse;
			_ignoreCase = ignoreCase;
			Root = new TrieNode();
			_count = 0;
		}

		private bool FindClosestNodeByKey(string input, out TrieNode result)
		{
			return FindClosestNodeByKey(input, Root, out result);
		}

		private static string Reverse(string s)
		{
			return new string( s.Reverse().ToArray() );
		}

		// loops through tree and finds the closest result (ie longest matching prefix); also returns how many indices were matched (so we dont have to repeat the comparison)		
		// O(k) where k is the number of characters in the key
		private bool FindClosestNodeByKey(string input, TrieNode startNode, [CanBeNull] out TrieNode result)
		{
			var currentNode = startNode;
			TrieNode lastMatchingNode = null;
			foreach (var letter in input)
			{
				if (currentNode.Children is null)
				{
					break;
				}

				TrieNode childNode;
				if (_ignoreCase && char.IsLetter(letter))
				{
					if (!currentNode.Children.TryGetValue(char.ToLower(letter), out childNode))
					{
						break;
					}
				}
				else if (!currentNode.Children.TryGetValue(letter, out childNode))
				{
					break;
				}

				currentNode = childNode;
				if (currentNode.HasValue)
				{
					lastMatchingNode = currentNode;
				}
			}

			result = currentNode.HasValue ? currentNode : lastMatchingNode;
			return !(result is null);
		}

		private void BuildNodesForKeyValue(string key, TValue val, bool allowReplace = true, int startIndex = 0)
		{
			BuildNodesForKeyValue(key, val, Root, allowReplace, startIndex);
		}

		private void BuildNodesForKeyValue(string key, TValue val, TrieNode startNode, bool allowReplace, int startIndex)
		{
			var currentNode = startNode;
			var currentIndex = 0;
			foreach (var letter in key)
			{
				if (currentIndex < startIndex) // skip characters until our start index  - this is inefficient but only costs us 2x the length of the key
				{
					currentIndex++;
					continue;
				}

				if (currentNode.Children is null)
					currentNode.Children = new Dictionary<char, TrieNode>();
				var searchLetter = _ignoreCase && char.IsLetter(letter) ? char.ToLower(letter) : letter;
				if (!currentNode.Children.TryGetValue(searchLetter, out var newNode))
				{
					newNode = new TrieNode(currentNode, searchLetter);
					currentNode.Children.Add(searchLetter, newNode);
				}
				currentNode = newNode;
				currentIndex++;
			}

			if (!allowReplace && currentNode.HasValue)
			{
//				if (EnvironmentExtensions.IsProgrammerBox())
//				{
//					throw new ArgumentException("tried to add duplicate key to trie -- '" + currentNode.FullKey + "' vs '" + key + "'");
//				}
				return;
			}

			currentNode.Value = val;
			currentNode.HasValue = true;
			currentNode.FullKey = key;
			_count++;
		}

		#endregion

		#region Comparable, ICloneable,  IDictionary<T, V>, IEquatable<Trie<T,V>> interfaces implementations

		public void Add(string key, TValue val)
		{
			var k = _reverse ? Reverse(key) : key;
			BuildNodesForKeyValue(k, val, false);
		}

		public void Clear()
		{
			Root = new TrieNode();
			// garbage collection will handle the rest			
		}

		public int Count => _count;

		public bool IsReadOnly => false;

		#endregion

		public TValue MatchExact(string input)
		{
			var toMatch = _reverse ? Reverse(input) : input;
			if (FindClosestNodeByKey(toMatch, out var result))
			{
				return result.FullKey.Length == toMatch.Length ? result.Value : default(TValue);
			}
			return default(TValue);
		}

		public TValue MatchStartOf(string input)
		{
			if (FindClosestNodeByKey(input, out var result))
			{
				return result.Value;
			}

			return default(TValue);
		}
		public TValue MatchEndOf(string input)
		{
			var toMatchEndOf = _reverse ? Reverse(input) : input;
			if (FindClosestNodeByKey(toMatchEndOf, out var result))
			{
				return result.Value;
			}

			return default(TValue);
		}

		[NotNull]
		public IList<TValue> MatchContains([CanBeNull] string input)
		{
			if (input is null)
			{
				return new List<TValue>();
			}

			var nodes = new Queue<TrieNode>();
			var result = new HashSet<TValue>();
			var toMatchWithin = _reverse ? Reverse(input) : input;
			// check all keys for all positions
			foreach (var letter in toMatchWithin)
			{
				nodes.Enqueue(Root);
				var numNodesToTry = nodes.Count;
				for(var i = 0; i < numNodesToTry; i++)
				{
					var currentNode = nodes.Dequeue();
					if (currentNode.Children is null ||
					    !currentNode.Children.TryGetValue(_ignoreCase && char.IsLetter(letter) ? char.ToLower(letter) : letter, out var childNode))
					{
						if (currentNode.HasValue)
						{
							result.Add(currentNode.Value);
						}
						continue;
					}

					nodes.Enqueue(childNode);
				}
			}

			foreach (var currentNode in nodes)
			{
				if (currentNode.HasValue)
				{
					result.Add(currentNode.Value);
				}
			}

			return result.ToList();
		}
	}
}
