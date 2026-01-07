using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public static class DataSanitizer
    {
        private static readonly Type _dropDownListType = typeof(DropDownListModel);
        private static readonly Type _semanticDropDownListType = typeof(SemanticDropDownListModel);
        private static readonly Type _radioButtonListType = typeof(RadioButtonListModel);
        private static readonly Type _semanticRadioButtonListType = typeof(SemanticRadioButtonListModel);
        private static readonly Type _validationType = typeof(ValidationModel);
        private static readonly Type _propertyAccountHoldListModelType = typeof(PropertyAccountHoldListModel);

        private static bool IsComplexType(Type type)
        {
            // Skip primitives, strings, and value types (structs, int, etc.)
            return !(type is null) &&
                   type != typeof(string) &&
                   !type.IsPrimitive &&
                   !type.IsValueType &&
                   type.IsClass;
        }

        private static Type GetCollectionItemType(Type collectionType)
        {
            if (collectionType.IsArray) return collectionType.GetElementType();
            if (collectionType.IsGenericType)
            {
                var genericArgs = collectionType.GetGenericArguments();
                if (genericArgs.Length == 1) return genericArgs[0];
            }

            return typeof(object);
        }
        
        /// <summary>
        /// Clears the contents of an ICollection property via reflection if it is not null.
        /// </summary>
        /// <param name="targetObject">The object containing the list property (e.g., RadioButtonListModel).</param>
        /// <param name="listProperty">The PropertyInfo for the ICollection property (e.g., 'Values' or 'UnAssignedHolds').</param>
        private static void ClearList(object targetObject, PropertyInfo listProperty)
        {
            if (listProperty.CanWrite)
            {
                var listValue = listProperty.GetValue(targetObject) as ICollection;

                if (listValue is IList list)
                {
                    // If it is an IList (like List<T>), we can use Clear()
                    list.Clear();
                }
                // For other ICollections that don't implement IList or ISet<T>, clearing via reflection 
                // is not straightforward without assuming a specific implementation (like List<T>).
                // Since the original code was setting it to null, we'll focus on clearing if possible,
                // or conservatively leave it alone if it doesn't support a standard 'Clear' method.
                // If the collection is guaranteed to implement IList (like List<T>), this is sufficient.
            }
        }

        private static bool IsCollection(Type type)
        {
            if (type == typeof(string))
            {
                return false;
            }

            return type.GetInterfaces().Any(i => i == typeof(IEnumerable));
        }

        public static void RemoveLookupsAndValidation(object rootObject)
        {
            if (rootObject is null) return;

            var stack = new Stack<object>();
            var visited = new HashSet<object>();

            stack.Push(rootObject);

            while (stack.Count > 0)
            {
                var currentObject = stack.Pop();

                // Check for null or if we've already processed this instance
                if (currentObject is null || !visited.Add(currentObject))
                {
                    continue;
                }

                var objectType = currentObject.GetType();

                if (IsCollection(objectType))
                {
                    var itemType = GetCollectionItemType(objectType);

                    // If it is a collection AND the item type is NOT complex (i.e., a simple type like int, string, etc.), skip processing the collection itself.
                    // This handles cases like List<int>, int[], or IEnumerable<string>.
                    if (itemType is null)
                    {
                        continue;
                    }

                    if (!IsComplexType(itemType))
                    {
                        continue;
                    }
                }
                // Skip non-complex or anonymous types we can't reflect well
                else if (!IsComplexType(objectType))
                {
                    continue;
                }

                var properties = objectType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var prop in properties)
                {
                    if (!prop.CanWrite)
                    {
                        continue;
                    }

                    var propType = prop.PropertyType;

                    if (propType == _validationType)
                    {
                        ClearList(currentObject, prop);
                        continue; // Skip further processing for this property
                    }

                    var propValue = prop.GetValue(currentObject);

                    if (propValue is null)
                    {
                        continue;
                    }
                    
                    if (propType == _dropDownListType || 
                        propType == _radioButtonListType ||
                        propType == _semanticDropDownListType ||
                        propType == _semanticRadioButtonListType)
                    {

                        // Get the 'Values' property information from the target object's type
                        var valuesProp = propType.GetProperty(nameof(RadioButtonListModel.Values), BindingFlags.Public | BindingFlags.Instance);

                        if (valuesProp is null)
                        {
                            continue;
                        }

                        if (!valuesProp.CanWrite)
                        {
                            continue;
                        }

                        // clear the property on the actual propValue object (the DDL model).
                        ClearList(propValue, valuesProp);

                        continue;
                    }
                    
                    if (propType == _propertyAccountHoldListModelType)
                    {

                        // Get the 'UnAssignedHolds' property information from the target object's type
                        var unassignedHoldsProp = propType.GetProperty(nameof(PropertyAccountHoldListModel.UnAssignedHolds), BindingFlags.Public | BindingFlags.Instance);

                        if (unassignedHoldsProp is null)
                        {
                            continue;
                        }

                        if (!unassignedHoldsProp.CanWrite)
                        {
                            continue;
                        }

                        // clear the property on the actual propValue object (the DDL model).
                        unassignedHoldsProp.SetValue(propValue, null);
                        ClearList(propValue, unassignedHoldsProp);

                        continue;
                    }

                    if (propValue is IEnumerable collection && propType != typeof(string))
                    {
                        var itemType = GetCollectionItemType(propType);

                        if (IsComplexType(itemType))
                        {
                            foreach (var item in collection)
                            {
                                if (!(item is null))
                                {
                                    stack.Push(item);
                                }
                            }
                        }
                    }
                    else if (IsComplexType(propType))
                    {
                        stack.Push(propValue);
                    }
                }
            }
        }
    }
}