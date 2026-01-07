using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrders
{
    public static class Common
    {
        public static string GetRandomDate()
        {
            var year = int.Parse(GetRandomYear());
            var month = int.Parse(GetRandomMonth());
            var day = new Random().Next(1, 28);
            return new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Local).ToString().Split(' ')[0];
        }

        public static string GetRandomYear()
        {
            return new Random().Next(SuitSystem.Core.Constants.Years.MinDateYear, SuitSystem.Core.Constants.Years.MaxDateYear).ToString();
        }

        public static string GetRandomMonth()
        {
            return GetRandomFrom(IoCUtility.GetInstance<IMediator>().Send(new GetMonths.Request()).Result.Select(x => x.MonthNumber.ToString()).ToList());
        }

        public static SuitSystem.Core.Web.Models.JSON.ListItem GetRandomFrom(IList<SuitSystem.Core.Web.Models.JSON.ListItem> options)
        {
            return options[new Random().Next(options.Count)];
        }

        public static string GetRandomFrom(IReadOnlyList<string> options)
        {
            return options[new Random().Next(options.Count)];
        }

        public static string GetRandomFrom<T>() where T : NamedConstant<T>
        {
            return GetRandomEnum<T>().Key;
        }

        public static T GetRandomEnum<T>() where T : NamedConstant<T>
        {
            var methodInfos = typeof(T).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            var method = methodInfos.First(x => x.Name == "GetAll");
            // ReSharper disable once PossibleNullReferenceException
            var result = method.Invoke(null, new object[] { });
            var options = ((IEnumerable<T>)result).ToList();
            return options[new Random().Next(options.Count)];
        }

    }
}