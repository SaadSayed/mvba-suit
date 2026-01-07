using System;
using System.Linq;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Extensions
{
	public static class DomainEntityUIDescription
	{
		public static string GetFor(Type type)
        {
            return type.GetUiDescription();
		}
	}

    public static class TypeExtensions
    {
        public static string GetUiDescription(this Type type)
        {
            var descriptionAttributes = type
                .GetCustomAttributes(false)
                .Where(x => x is DomainEntityUIDescriptionAttribute)
                .ToList();
            if (descriptionAttributes.Any())
            {
                return descriptionAttributes.First().ToString();
            }
            return type.Name;
        }
    }
}