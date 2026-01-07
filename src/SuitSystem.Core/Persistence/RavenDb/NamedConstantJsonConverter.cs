using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;

using MvbaCore;

using Newtonsoft.Json;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Persistence.RavenDb
{
	/// <summary>
	/// see: http://stackoverflow.com/questions/10642184/can-i-make-raven-db-serialize-an-object-as-it-would-a-string-if-i-have-created
	/// </summary>
	public class NamedConstantJsonConverter : JsonConverter
	{
		private static readonly ConcurrentDictionary<Type,MethodInfo> TypeParameterLookup = new ConcurrentDictionary<Type, MethodInfo>();
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			var named = (NamedConstant)value;
            // ReSharper disable once PossibleNullReferenceException
            writer.WriteValue(named.Key);
		}

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
            if (!(reader.Value is string value))
			{
				return null;
			}

			if (!TypeParameterLookup.TryGetValue(objectType, out var getter))
			{
				getter = objectType.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
					.Where(x => x.Name == nameof(PropertyAccountType.GetFor))
					.Where(x =>
					{
						var parameterInfos = x.GetParameters();
						return parameterInfos.Length == 1 && parameterInfos.First().ParameterType == typeof(string);
					})
					.SingleOrDefault();
				if (getter is null)
				{
					return null;
				}

				TypeParameterLookup[objectType] =  getter;
			}

			var deserialized = getter.Invoke(null, new object[] { value });
			return deserialized;
		}

		public override bool CanConvert(Type objectType)
		{
			return typeof(INamedConstant).IsAssignableFrom(objectType);
		}
	}
}