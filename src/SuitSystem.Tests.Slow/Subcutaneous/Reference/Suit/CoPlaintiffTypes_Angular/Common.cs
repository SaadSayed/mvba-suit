using System;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(CoPlaintiffTypeAngularModel model)
        {
            model.Name = GetRandomName();
        }

        public static string GetRandomName()
        {
            var value = Guid.NewGuid().ToString();
            if (value.Length <= CoPlaintiffTypeMap.NameMaxLength)
            {
                return value;
            }

            return value.Substring(0, CoPlaintiffTypeMap.NameMaxLength);
        }
    }
}