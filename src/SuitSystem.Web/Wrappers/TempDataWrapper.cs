using System.Web.Mvc;

using JetBrains.Annotations;

using log4net;

using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Web.Wrappers
{
    public class TempDataWrapper : ITempDataWrapper
    {
        private const string ModelDataKey = "modelData";
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly TempDataDictionary _tempData;

        [System.Diagnostics.DebuggerStepThrough]
        public TempDataWrapper(TempDataDictionary tempData)
        {
            _tempData = tempData;
        }

        public object this[string key]
        {
            [CanBeNull]
            get
            {
                try
                {
                    return _tempData[key];
                }
                catch
                {
                    aeridyAndDeveloperLogger.Error("The TempData doesn't contain a key named '" + key + "' -- get");
                    return null;
                }
            }
            [NotNull] set => _tempData[key] = value;
        }
        public object ModelData
        {
            [CanBeNull] get => this[ModelDataKey];
            set => this[ModelDataKey] = value;
        }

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