using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    [Serializable]
	public class Owner : IEquatable<Owner>
	{
        [NotNull]
		public string Key
		{
			get
			{
				var s = Name ?? "";
				if (!(Address is null))
				{
					if (!(Address.CareOf is null))
					{
						s += Address.CareOf;
					}

					if (!(Address.Street is null))
					{
						s += Address.Street.Trim();
					}

					if (!(Address.City is null))
					{
						s += Address.City.Trim();
					}

					if (!(Address.State is null))
					{
						s += Address.State.Trim();
					}
				}

				s = s.ToLower();
				var alphaNumerics = Regex.Replace(s, "[^a-z0-9]", "");
				return alphaNumerics;
			}
		}
        [CanBeNull]
		public string Name { get; set; }
        [CanBeNull]
		public Address Address { get; set; }

		public override bool Equals(object obj)
		{
			if (obj is null)
			{
				return false;
			}

			return Equals(obj as Owner);
		}

		public bool Equals(Owner other)
		{
			if (other is null) return false;
			if (ReferenceEquals(this, other)) return true;
			return string.Equals(Name, other.Name, StringComparison.CurrentCultureIgnoreCase) &&
			       (Address is null && other.Address is null || 
			        !(Address is null) && Address.Equals(other.Address));
		}

		public override int GetHashCode()
		{
			return HashString.GetHashCode();
		}

		public int Hash => GetHashCode();

		public static IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder([CanBeNull] Owner owner)
		{
			yield return new Tuple<string, string, string>("Name", "N", !(owner?.Name is null) ? owner.Name.ToUpper() : "");
			foreach (var (item1, item2, item3) in Address.GetHashFieldValuesInOrder(owner?.Address))
			{
				yield return new Tuple<string, string, string>("Address."+item1, "A."+item2, item3);
			}
		}

		private string HashString
		{
			get
			{
				var sb = new StringBuilder();
				foreach (var (_, item2, item3) in GetHashFieldValuesInOrder(this))
				{
					sb.AppendFormat("{0}:{1}\r\n", item2, item3);
				}
				return sb.ToString();
			}
		}

		public override string ToString()
		{
			var sb = new StringBuilder();
			foreach (var field in GetHashFieldValuesInOrder(this))
			{
				sb.AppendLine(field.Item3);
			}
			return sb.ToString();
		}
	}
}