using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using StructureMap;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
// ReSharper disable PossibleNullReferenceException

namespace SuitSystem.Core.Common.InversionOfControl
{
	public static class IoCUtility
    {    // The main, application-lifetime container (set once at service startup).
        [CanBeNull]
        public static IContainer MainContainer { get; private set; }

        // Use AsyncLocal<IContainer> to hold the CURRENT container for the executing asynchronous flow.
        // This will be the NESTED container during a service operation.
        private static readonly AsyncLocal<IContainer> _nestedContainer = new AsyncLocal<IContainer>();

        public static bool HasNestedContainer => !(_nestedContainer.Value is null);

        // Public property to safely get the correct container for the current execution context.
        public static IContainer Container
        {
            get
            {
                // If we are within a thread-local scope (nested container is set), use it.
                if (HasNestedContainer)
                {
                    return _nestedContainer.Value;
                }

                // Otherwise, fall back to the main container.
                if (!(MainContainer is null))
                {
                    return MainContainer;
                }

                throw new InvalidOperationException("StructureMap container has not been initialized or is null.");
            }
        }

        public static void SetMainContainer(IContainer container)
        {
            if (!(MainContainer is null))
                throw new InvalidOperationException("MainContainer is already set.");
            MainContainer = container;
        }

        public static void SetNestedContainer(IContainer container)
        {
            // For nested containers, use the thread-local storage.
            _nestedContainer.Value = container;
        }

        public static void AssertConfigurationIsValid()
		{
			if (!"CheckedConfigurationIsValid".TryGetBoolFromSessionStorage(true))
			{
				try
				{
					Container.AssertConfigurationIsValid();
				}
				catch (Exception ex)
				{
					var logger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
					logger.Error(ex.Message, ex);
					throw;
				}

				if (!MapIsConfigured())
				{
					throw new Exception("The IoC container should have mappings.");
				}
			}
		}

		public static void EjectAllInstancesOf<T>()
		{
			Container.EjectAllInstancesOf<T>();
		}

		
		public static IList<TInterfaceType> GetAllInstances<TInterfaceType>()
		{
			return Container.GetAllInstances<TInterfaceType>().ToList();
		}

		
		public static object GetInstance(Type interfaceType)
		{
			return Container.GetInstance(interfaceType);
		}

		
		public static TInterfaceType GetInstance<TInterfaceType>(Type interfaceType)
		{
			return (TInterfaceType)Container.GetInstance(interfaceType);
		}

		
		[DebuggerStepThrough]
		public static TInterfaceType GetInstance<TInterfaceType>()
		{
			return Container.GetInstance<TInterfaceType>();
		}

		
		public static TInterfaceType GetInstance<TInterfaceType>(string name)
		{
			return Container.GetInstance<TInterfaceType>(name);
		}

		public static void Inject<TInterfaceType>(TInterfaceType concrete)
		{
			Container.Inject(typeof(TInterfaceType), concrete);
		}

		private static bool MapIsConfigured()
		{
			var versionLocation = Container.WhatDoIHave().IndexOf("Version=", StringComparison.CurrentCulture);
			return versionLocation != -1;
		}

		public static void ReplaceAllInstances<TInterfaceType>(params TInterfaceType[] replacements)
		{
			Container.EjectAllInstancesOf<TInterfaceType>();
			foreach (var interfaceType in replacements)
			{
				Container.Inject(typeof(TInterfaceType), interfaceType);
			}
		}

		public static string WhatDoIHave()
		{
			var whatDoIHave = Container.WhatDoIHave();
			Debug.WriteLine(whatDoIHave);
			return whatDoIHave;
		}

		
		public static IoCGetWith With<T>(T withConcreteParameter)
		{
			return new IoCGetWith(Container.With(withConcreteParameter));
		}
	}
}