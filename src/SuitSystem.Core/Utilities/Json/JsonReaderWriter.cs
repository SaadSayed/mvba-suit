using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

using MediatR;

using MvbaCore.Services;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Utilities.Json
{
	public class JsonReaderWriter
	{
		public JsonReaderWriter()
		{
			Converters = new List<JsonConverter>
			{
				new IsoDateTimeConverter()
			};
			TypeNameHandling = TypeNameHandling.Auto;
			UseTypePropertyToMapConcreteObjects = false;
			Formatting = Formatting.Indented;
			ReferenceLoopHandling = ReferenceLoopHandling.Serialize;
			SerializePrivateFields = false;
			UsePrivateSetters = false;
		}

		public bool UseTypePropertyToMapConcreteObjects
		{
			set => TypeNameHandling = value ? TypeNameHandling.Auto : TypeNameHandling.None;
		}
		public IList<JsonConverter> Converters { get; set; }

		public PreserveReferencesHandling PreserveReferencesHandling { get; set; }

		public ReferenceLoopHandling ReferenceLoopHandling { get; set; }

		public Formatting Formatting { get; set; }

		public TypeNameHandling TypeNameHandling { get; set; }

		public bool UsePrivateSetters { get; set; }

		public bool SerializePrivateFields { get; }

		public static object Deserialize(string serialized, Type type)
		{
			return new JsonReaderWriter().DeserializeFromString(serialized, type);
		}

		public static T DeserializeFromJsonFile<T>(string filePath)
		{
			return (T)new JsonReaderWriter().DeserializeFromJsonFile(filePath, typeof(T));
		}
		
		public static object DeserializeFromJsonStream(Stream stream, Type type)
		{
			return new JsonReaderWriter().DeserializeFromStream(stream, type);
		}

		public static T DeserializeFromJsonStream<T>(Stream stream)
		{
			return (T)new JsonReaderWriter().DeserializeFromStream(stream, typeof(T));
		}

		public static T DeserializeFromJsonString<T>(string json)
		{
			return (T)new JsonReaderWriter().DeserializeFromString(json, typeof(T));
		}

		public static string SerializeForComparison<T>(T obj)
		{
			return new JsonReaderWriter
			{
				TypeNameHandling = TypeNameHandling.None,
				Formatting = Formatting.Indented,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				Converters = new List<JsonConverter>
				{
					new IsoDateTimeConverter(),
                    new NamedConstantJsonConverter()
                }
			}.SerializeObject(obj);
		}

		public static string SerializeForWebRequest<T>(T obj)
		{
			return new JsonReaderWriter
			{
				Formatting = Formatting.Indented,
				TypeNameHandling = TypeNameHandling.All
			}.SerializeObject(obj);
		}

		public static void SerializeToFile<T>(T obj, string filePath)
		{
			new JsonReaderWriter
			{
				TypeNameHandling = TypeNameHandling.All,
				Formatting = Formatting.Indented
			}.SerializeToJsonFile(obj, filePath);
		}

		public static void SerializeToStream<T>(T obj, TextWriter fileStream)
		{
			new JsonReaderWriter
			{
				TypeNameHandling = TypeNameHandling.All,
				PreserveReferencesHandling = PreserveReferencesHandling.Objects,
				Formatting = Formatting.Indented
			}.SerializeToJsonStream(obj, fileStream);
		}

		public T DeserializeFromFile<T>(string filePath)
		{
			return (T)DeserializeFromJsonFile(filePath, typeof(T));
		}

		public object DeserializeFromJsonFile(string filePath, Type type)
		{
			var serializer = JsonSerializer.Create(GetJsonSerializerSettings());
			var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
			using (var reader = new StreamReader(fileSystemService.OpenRead(filePath)))
			{
				return serializer.Deserialize(reader, type);
			}
		}

		public object DeserializeFromStream(Stream stream, Type type)
		{
			var serializer = JsonSerializer.Create(GetJsonSerializerSettings());
			using (var reader = new StreamReader(stream))
			{
				return serializer.Deserialize(reader, type);
			}
		}

		public T DeserializeFromString<T>(string serialized)
		{
			return JsonConvert.DeserializeObject<T>(serialized, GetJsonSerializerSettings());
		}

		public object DeserializeFromString(string serialized, Type type)
		{
			return JsonConvert.DeserializeObject(serialized, type, GetJsonSerializerSettings());
		}

		public string SerializeObject(object obj)
		{
			return JsonConvert.SerializeObject(obj, Formatting, GetJsonSerializerSettings());
		}

		public void SerializeToJsonFile<T>(T obj, string filePath)
		{
			var serializer = JsonSerializer.Create(GetJsonSerializerSettings());
			var mediator = IoCUtility.GetInstance<IMediator>();
			var streamWriter = mediator.Send(new CreateFile.Request(filePath)).Result;
			{
				using (var jsonTextWriter = new JsonTextWriter(streamWriter))
				{
					serializer.Serialize(jsonTextWriter, obj);
					jsonTextWriter.Flush();
				}
			}
		}

		public void SerializeToJsonStream(object obj, TextWriter fileStream)
		{
			var serializer = JsonSerializer.Create(GetJsonSerializerSettings());
			var streamWriter = fileStream;
			{
				using (var writer = new JsonTextWriter(streamWriter))
				{
					serializer.Serialize(writer, obj);
					writer.Flush();
				}
			}
		}

		public JsonReaderWriter WithConverter(JsonConverter converter)
		{
			Converters.Add(converter);
			return this;
		}

		public JsonReaderWriter WithNamedConstantSupport()
		{
			return WithConverter(new NamedConstantJsonConverter());
		}

        private static readonly ConcurrentDictionary<(bool, bool), ConfigurableContractResolver> Resolvers =
            new ConcurrentDictionary<(bool, bool), ConfigurableContractResolver>();

        public static ConfigurableContractResolver GetResolver(bool serializePrivateFields, bool usePrivateSetters)
        {
            // Get or create the resolver for the specific configuration.
            // The tuple (serializePrivateFields, usePrivateSetters) acts as a unique key.
            return Resolvers.GetOrAdd((serializePrivateFields, usePrivateSetters),
                key => new ConfigurableContractResolver(key.Item1, key.Item2));
        }

        private JsonSerializerSettings GetJsonSerializerSettings()
		{
            var resolver = GetResolver(SerializePrivateFields, UsePrivateSetters);
            var settings = new JsonSerializerSettings
			{
				ContractResolver = resolver,
				ObjectCreationHandling = ObjectCreationHandling.Auto,
				Formatting = Formatting,
				PreserveReferencesHandling = PreserveReferencesHandling,
				ReferenceLoopHandling = ReferenceLoopHandling,
				TypeNameHandling = TypeNameHandling
			};
			if (!(Converters is null || Converters.Count == 0))
			{
				foreach (var converter in Converters)
				{
					settings.Converters.Add(converter);
				}
			}
			return settings;
		}
	}

    public class ConfigurableContractResolver : DefaultContractResolver
    {
        private readonly bool _serializePrivateFields;
        private readonly bool _usePrivateSetters;

        // Use ConcurrentDictionary for thread-safe caching of member info
        private static readonly ConcurrentDictionary<(Type, bool), List<MemberInfo>> SerializableMembersCache = new ConcurrentDictionary<(Type, bool), List<MemberInfo>>();

        public ConfigurableContractResolver(bool serializePrivateFields = false, bool usePrivateSetters = false)
        {
            _serializePrivateFields = serializePrivateFields;
            _usePrivateSetters = usePrivateSetters;
        }

        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var prop = base.CreateProperty(member, memberSerialization);

            if (_usePrivateSetters)
            {
                if (!prop.Writable && member is PropertyInfo property)
                {
                    var hasPrivateSetter = !(property.GetSetMethod(true) is null);
                    prop.Writable = hasPrivateSetter;
                }
            }
            return prop;
        }

        protected override List<MemberInfo> GetSerializableMembers(Type type)
        {
            // Cache based on the type and whether private fields should be serialized
            var cacheKey = (type, _serializePrivateFields);

            return SerializableMembersCache.GetOrAdd(cacheKey, key =>
            {
                var bindingFlags = BindingFlags.Instance | BindingFlags.Public;
                if (key.Item2) // Corresponds to _serializePrivateFields
                {
                    bindingFlags |= BindingFlags.NonPublic;
                }

                var members = new List<MemberInfo>();
                members.AddRange(key.Item1.GetProperties(bindingFlags));
                members.AddRange(key.Item1.GetFields(bindingFlags));

                return members;
            });
        }
    }
}