using System;
using System.Linq;
using System.Web.Mvc;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Extensions
{
    public static class ActionExecutingContextExtensions
    {
        public static int GetIntId(this ActionExecutingContext filterContext)
        {
            var key = filterContext.ActionParameters.FirstOrDefault().Key;
            if (key != "id")
            {
                key += ".Id";
            }
            return filterContext.GetIntId(key);
        }
        public static int GetIntIdForCase(this ActionExecutingContext filterContext)
        {
            return filterContext.GetIntId(filterContext.ActionParameters.FirstOrDefault().Key + "." + "Id", true);
        }

        /// <param name="filterContext">controller action context (provided to certain overridden methods in classes inheriting from ActionFilterAttribute)</param>
        /// <param name="objectPathToId">e.g. 'model.Id' or 'id', use null if the bankruptcy case id is unavailable</param>
        /// <param name="fallbackToControlNumber"></param>
        public static int GetIntId(this ActionExecutingContext filterContext, [CanBeNull] string objectPathToId, bool fallbackToControlNumber=false)
        {
            if (objectPathToId is null)
            {
                return 0;
            }

            var id = TryGetPropertyValue(filterContext, objectPathToId, fallbackToControlNumber);

            if (!(id is Identifier identifier))
            {
                if (int.TryParse((string)id, out var intId))
                {
                    return intId;
                }

                if (fallbackToControlNumber)
                {
                    var (@case, _) = IoCUtility.GetInstance<IMediator>().TryGetCaseOrAlert((string)id);
                    if (!(@case is null))
                    {
                        return @case.Id;
                    }
                }

                return 0;
            }

            if (identifier.HasId && identifier.Id > 0)
            {
                return identifier.Id;
            }

            return 0;
        }

        [CanBeNull]
        private static dynamic TryGetPropertyValue(ActionExecutingContext filterContext, string objectPathToId, bool fallbackToControlNumber)
        {
            var parts = objectPathToId.Split('.');
            dynamic id = filterContext.ActionParameters[parts[0]];
            for (var i = 1; i < parts.Length; i++)
            {
                Type type = id.GetType();
                var property = type.GetProperties().FirstOrDefault(x=>x.Name == parts[i]);
                if (property is null)
                {
                    id = null;
                    break;
                }
                id = property.GetValue(id, null);
            }

            if (id is null && fallbackToControlNumber && objectPathToId.EndsWith(".Id"))
            {
                var controlNumber = TryGetPropertyValue(filterContext, objectPathToId.Replace(".Id", ".ControlNumber"), false);
                if (!(controlNumber is null))
                {
                    id = controlNumber;
                }
            }

            return id;
        }

        /// <param name="filterContext">controller action context (provided to certain overridden methods in classes inheriting from ActionFilterAttribute)</param>
        /// <param name="objectPathToId">e.g. 'model.Id' or 'id', use null if the bankruptcy case id is unavailable</param>
        public static string GetStringId(this ActionExecutingContext filterContext, [NotNull] string objectPathToId)
        {
            if (objectPathToId is null)
            {
                throw new ArgumentNullException(nameof(objectPathToId));
            }

            var parts = objectPathToId.Split('.');
            dynamic id = filterContext.ActionParameters[parts[0]];
            for (var i = 1; i < parts.Length; i++)
            {
                var type = id.GetType();
                var property = type.GetProperty(parts[i]);
                var value = property.GetValue(id, null);
                id = value;
            }

            if (id is RavenControlNumber ravenControlNumber)
            {
                return ravenControlNumber.ToString();
            }

            if (id is string)
            {
                return id;
            }

            if (id is int)
            {
                return id.ToString();
            }

            return id; //  throw new ArgumentException("path does not result in a non-null string identifier", nameof(objectPathToId));
        }
    }
}