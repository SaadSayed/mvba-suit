using System;
using System.Collections.Generic;
using System.Text;

namespace SuitSystem.Core
{
	public class Route
	{
		private readonly string _routeString;

		[System.Diagnostics.DebuggerStepThrough]
		public Route(string routeString)
		{
			_routeString = routeString;
		}

		public string BuildUrl(Dictionary<string, string> variables = null)
		{
			if (variables is null)
			{
				variables = new Dictionary<string, string>();
			}

			var parts = _routeString.TrimStart('/').Split('/');
			var result = new StringBuilder();
			foreach (var part in parts)
			{
				result.Append('/');
				if (!part.StartsWith(":"))
				{
					result.Append(part);
					continue;
				}

				var key = part.Substring(1);
				if (!variables.TryGetValue(key, out var value))
				{
					throw new ArgumentException("Cannot build route '" + _routeString + "' without key '" + key + "'");
				}

                result.Append(value);
			}

			return "#" + $"{result}";
		}
	}
}