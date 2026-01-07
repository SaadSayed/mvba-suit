using System.Collections.Generic;

using StructureMap;

namespace SuitSystem.Core.Common.InversionOfControl
{
	public class IoCGetWith
	{
		private readonly ExplicitArgsExpression _explicitArgsExpression;

		public IoCGetWith(ExplicitArgsExpression withConcreteParameter)
		{
			_explicitArgsExpression = withConcreteParameter;
		}

		public TInterfaceType GetInstance<TInterfaceType>()
		{
			return _explicitArgsExpression.GetInstance<TInterfaceType>();
		}

		public IEnumerable<TInterfaceType> GetAllInstances<TInterfaceType>()
		{
			return _explicitArgsExpression.GetAllInstances<TInterfaceType>();
		}

		public IoCGetWith With<TK>(TK withConcreteParameter)
		{
			return new IoCGetWith(_explicitArgsExpression.With(withConcreteParameter));
		}
	}
}