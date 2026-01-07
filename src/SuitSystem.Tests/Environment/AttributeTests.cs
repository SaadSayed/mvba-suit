using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

using MediatR;

using MvbaCore;

using Newtonsoft.Json.Serialization;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Paging;
using SuitSystem.Core.DataLoad;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Environment
{
	[TestFixture]
	public class AttributeTests
	{
		private const string AssemblyName = "SuitSystem.Core";

		[TestFixture]
		public class When_checking_mediator_Request_objects
		{
			[Test][Retry(2)]
			public void Given_it_inherits_from_IRequest__Should_have_DebuggerStepThrough_attribute()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => typeof(IBaseRequest).IsAssignableFrom(x))
                    .Where(x=>x.IsClass)
					// ReSharper disable once PossibleNullReferenceException
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					var properties = entity.GetCustomAttributes()
						.Where(x => x is DebuggerStepThroughAttribute)
						.ToList();

					if (!properties.Any())
					{
						result.AppendLine(entity.FullName + " should have ["+nameof(DebuggerStepThroughAttribute)+"] at the class level");
					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
		}

		[TestFixture]
		public class When_checking_mediators
		{
			[Test][Retry(2)]
			public void Given_it_inherits_from_IRequest__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => typeof(IBaseRequest).IsAssignableFrom(x))
                    .Where(x=>x.IsClass)
					// ReSharper disable once PossibleNullReferenceException
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
			[Test][Retry(2)]
			public void Given_it_inherits_from_INotification__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => typeof(INotification).IsAssignableFrom(x))
					// ReSharper disable once PossibleNullReferenceException
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
			[Test][Retry(2)]
			public void Given_it_inherits_from_NotificationHandler__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => null != x.BaseType && x.BaseType.IsGenericType)
					.Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(NotificationHandler<>))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
			[Test][Retry(2)]
			public void Given_it_inherits_from_RequestHandler__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => null != x.BaseType && x.BaseType.IsGenericType)
					.Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<>) ||
					            x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<,>))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
		}

		[TestFixture]
		public class All_constructors
		{
			[Test][Retry(2)]
			public void Should_have_DebuggerStepThrough_attribute()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var types = assembly.GetTypes()
					.Where(x => !(x.BaseType is null))
					.Where(x => !x.BaseType.IsAbstract)
					.Where(x => x.BaseType.IsGenericType)
					.Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<>) || 
					            x.BaseType.GetGenericTypeDefinition() == typeof(NotificationHandler<>) || 
					            x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<,>))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var type in types)
				{
					if (type.FullName is null)
					{
						continue;
					}

					var constructors = type.GetConstructors();

					if (!constructors.Any())
					{
						continue;
					}

					var defaultConstructor = type.GetConstructor(Type.EmptyTypes);
					if (!(defaultConstructor is null))
					{
						continue; // ignore empty (default) constructors
					}

					if (type.FullName.Contains("<") || 
					    type.FullName.Contains("+") || 
					    type.FullName.Contains("`") || 
					    type == typeof(DataloadFileFieldValue) || 
					    type == typeof(DataloadFileLine) || 
					    type == typeof(DataLoadRecord) || 
					    type == typeof(FileDownloadInfo) || 
					    type == typeof(FileNameDetails) || 
					    type == typeof(Identifier) || 
					    type == typeof(IoCGetWith) || 
					    type == typeof(KeyAndDescription) || 
					    type == typeof(PacerDataGroup) || 
					    type == typeof(PagedListBase) || 
					    type == typeof(RateSchedule) || 
					    type == typeof(RollbackPair) || 
					    type == typeof(StringMatchGroup) || 
					    type == typeof(TaxRecordPager) || 
					    typeof(IUIModel).IsAssignableFrom(type) || 
					    typeof(INonQuery).IsAssignableFrom(type) || 
					    typeof(IContractResolver).IsAssignableFrom(type) || 
						type.GetInterfaces().Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IDomainQuery<>)) || 
						type.GetInterfaces().Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IScalarQuery<>)) || 
						type.GetInterfaces().Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IDomainCriterion<>)) || 
                        typeof(IRawSqlQuery).IsAssignableFrom(type) || 
                        type.IsSubclassOf(typeof(SelectableListItem)) || 
                        type.IsSubclassOf(typeof(Attribute)) || 
                        type.IsSubclassOf(typeof(ActionResult)) || 
                        type.IsSubclassOf(typeof(FileDownloadInfo)) || 
                        !(type.BaseType is null) && type.BaseType.IsGenericType && type.BaseType.GetGenericTypeDefinition() == typeof(NamedConstant<>))
					{
						if (constructors.Any(x=>x.GetCustomAttributes().Any(y => y is DebuggerStepThroughAttribute)))
						{
							result.AppendLine("constructor for "+type.FullName + " should NOT have ["+nameof(DebuggerStepThroughAttribute)+"]");
						}
						continue;
					}

					if (constructors.Length > 1)
					{
						// Console.WriteLine(type.FullName+" has multiple constructors");
						continue;
					}
					var constructor = constructors.Single();

					var stepThroughAttributes = constructor.GetCustomAttributes()
						.Where(x => x is DebuggerStepThroughAttribute)
						.ToList();

					if (!stepThroughAttributes.Any())
					{
						result.AppendLine("constructor for "+type.FullName + " should have ["+nameof(DebuggerStepThroughAttribute)+"]");
					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
		}

	}
}