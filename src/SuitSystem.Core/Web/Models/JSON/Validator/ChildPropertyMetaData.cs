using System;
using System.Collections.Generic;
using System.Reflection;

using MvbaCore.Interfaces;

namespace SuitSystem.Core.Web.Models.JSON.Validator
{
    public class ChildPropertyMetaData : IPropertyMetaData
    {
        public void Combine(IPropertyMetaData parentMetaData)
        {
            throw new NotImplementedException();
        }

        public IList<string> DependsOnProperty { get; set; }
        public bool IsRequired { get; set; }
        public int? MaxLength { get; set; }
        public int? MaxValue { get; set; }
        public int? MinLength { get; set; }
        public int? MinValue { get; set; }
        public string Name { get; set; }
        public PropertyInfo PropertyInfo { get; set; }
        public Type ReturnType { get; set; }
        public string ValidationType { get; set; }
    }
}