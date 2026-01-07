using System.Collections;
using System.Collections.Generic;
using System.Dynamic;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	/// <summary>
	///   from: http://theburningmonk.com/2011/05/idictionarystring-object-to-expandoobject-extension-method/
	/// </summary>
	public static class DictionaryExtensions
	{
		/// <summary>
		///   Extension method that turns a dictionary of string and object to an ExpandoObject
		/// </summary>
// ReSharper disable ParameterTypeCanBeEnumerable.Global
		public static ExpandoObject ToExpando(this IDictionary<string, object> dictionary)
// ReSharper restore ParameterTypeCanBeEnumerable.Global
		{
			var expando = new ExpandoObject();
			var expandoDic = (IDictionary<string, object>)expando;

			// go through the items in the dictionary and copy over the key value pairs)
			foreach (var kvp in dictionary)
			{
				// if the value can also be turned into an ExpandoObject, then do it!
				if (kvp.Value is IDictionary<string, object> value)
				{
					var expandoValue = value.ToExpando();
					expandoDic.Add(kvp.Key, expandoValue);
				}
				else
				{
					if (kvp.Value is ICollection items)
					{
						// iterate through the collection and convert any string-object dictionaries
						// along the way into expando objects
						var itemList = new List<object>();
						foreach (var item in items)
						{
							if (item is IDictionary<string, object> objects)
							{
								var expandoItem = objects.ToExpando();
								itemList.Add(expandoItem);
							}
							else
							{
								itemList.Add(item);
							}
						}

						expandoDic.Add(kvp.Key, itemList);
					}
					else
					{
						expandoDic.Add(kvp);
					}
				}
			}

			return expando;
		}
	}
}