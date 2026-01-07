using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

using Xpertdoc.XDDNDK2.Invoker;

namespace SuitSystem.Core.Common.Xpertdoc
{
	[Serializable]
	public class MvbaIsolatedInvoker
	{
		private readonly Dictionary<string, object> _properties = new Dictionary<string, object>();
		private string[] _licenseInfos;

		public void AddProperty(string key, object value)
		{
			_properties.Add(key, value);
		}

		public void Execute(string templateAssemblyName, string outputFileName, string templateName)
		{
			var assembly = Assembly.LoadFile(templateAssemblyName);
			var type = assembly.GetTypes().FirstOrDefault(type2 => type2.IsClass && type2.Name == templateName);
			if (type?.FullName is null)
			{
				throw new TemplateTypeNotFoundException();
			}
			var template = assembly.CreateInstance(type.FullName);
			SetProperties(template);
			using (var fileStream = new FileStream(outputFileName, FileMode.Create))
			{
				var setOutputStreamMethod = type.GetMethod("SetOutputStream", new[] { typeof(Stream) });
				if (setOutputStreamMethod is null)
				{
					throw new Exception("SetOutputStream is missing from type "+type.FullName);
				}
				setOutputStreamMethod.Invoke(template, new object[] { fileStream });
				if (!(_licenseInfos is null))
				{
					var setLicenseMethod = type.GetMethod("SetLicenseInfo", new[] { typeof(string), typeof(string), typeof(string) });
					if (setLicenseMethod is null)
					{
						throw new Exception("SetLicenseInfo is missing from type " + type.FullName);
					}
					setLicenseMethod.Invoke(template, new object[] { _licenseInfos[0], _licenseInfos[1], _licenseInfos[2] });
				}
				var executeMethod = type.GetMethod("Execute", Type.EmptyTypes);
				if (executeMethod is null)
				{
					throw new Exception("Execute is missing from type " + type.FullName);
				}
				executeMethod.Invoke(template, null);
				fileStream.Flush();
			}
		}

		public void SetLicenseInfo(string name, string company, string key)
		{
			_licenseInfos = new[] { name, company, key };
		}

		private void SetProperties(object template)
		{
			if (_properties.Count != 0)
			{
				foreach (var pair in _properties)
				{
					var property = template.GetType().GetProperty(pair.Key);
					if (property is null)
					{
						throw new ArgumentException($"SetProperties {pair.Key}");
					}
					if (property.PropertyType == typeof(bool) && pair.Value is string value)
					{
						property.SetValue(template, bool.Parse(value), null);
					}
					else
					{
						if (property.PropertyType == typeof(int) && pair.Value is string pairValue)
						{
							property.SetValue(template, int.Parse(pairValue), null);
							continue;
						}
						property.SetValue(template, pair.Value, null);
					}
				}
			}
		}
	}
}