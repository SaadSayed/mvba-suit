using FluentAssert;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Extensions
{
    public static class AngularPhoneModelExtensions
    {
        public static AngularPhoneModel ShouldBeEqualToPhone(this AngularPhoneModel item, AngularPhoneModel modelPhone)
        {
            item.ShouldNotBeNull();
            item.Number.ShouldBeEqualTo(modelPhone.Number);
            item.Extension.ShouldBeEqualTo(modelPhone.Extension);
            return item;
        }
    }
    public static class ReactPhoneModelExtensions
    {
        public static ReactPhoneModel ShouldBeEqualToPhone(this ReactPhoneModel item, Phone phone)
        {
            item.ShouldNotBeNull();
            item.Number.ShouldBeEqualTo(phone.Number);
            item.Extension.ShouldBeEqualTo(phone.Extension);
            return item;
        }
        public static ReactPhoneModel ShouldBeEqualToPhone(this ReactPhoneModel item, ReactPhoneModel modelPhone)
        {
            item.ShouldNotBeNull();
            item.Number.ShouldBeEqualTo(modelPhone.Number);
            item.Extension.ShouldBeEqualTo(modelPhone.Extension);
            return item;
        }
        public static ReactPhoneModel ShouldBeEqualToPhone(this ReactPhoneModel item, RequestPhoneModel modelPhone)
        {
            item.ShouldNotBeNull();
            item.Number.ShouldBeEqualTo(modelPhone.Number);
            item.Extension.ShouldBeEqualTo(modelPhone.Extension);
            return item;
        }
    }
}