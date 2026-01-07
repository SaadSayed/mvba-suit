using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Web.Tests.Service.ControllerService
{
	[UsedImplicitly]
	internal class TempDataWrapperFake : ITempDataWrapper
	{
		private readonly Dictionary<string,object> _tempData = new Dictionary<string, object>();
		public object this[string key]
		{
			get => _tempData[key];
			set => _tempData[key] = value;
		}
		public object ModelData { get; set; }
		public bool ContainsKey(string key)
		{
			return _tempData.ContainsKey(key);
		}

		public void Remove(string key)
		{
			_tempData.Remove(key);
		}
	}
}