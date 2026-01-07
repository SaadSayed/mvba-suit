using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAngularPhoneModel : RequestHandler<ConvertToAngularPhoneModel.Request, AngularPhoneModel>
    {
        private static AngularPhoneModel Convert([CanBeNull] RavenPhone source)
        {
            var phoneModel = new AngularPhoneModel();
            Populate(source, phoneModel);
            return phoneModel;
        }

        private static AngularPhoneModel Convert([CanBeNull] Phone source)
        {
            var phoneModel = new AngularPhoneModel();
            Populate(source, phoneModel);
            return phoneModel;
        }

        private static AngularPhoneModel Convert(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return new AngularPhoneModel();
            }

            string extension = null;

            var idx = phoneNumber.IndexOf(" or ", StringComparison.CurrentCulture);
            if (idx != -1)
            {
                phoneNumber = phoneNumber.Substring(0, idx).TrimEnd();
            }

            // (512) 555 1212 ext 42 -> 5125551212xxx42
            var numbersOrX = new string(phoneNumber.Where(char.IsLetterOrDigit).Select(x=>char.IsDigit(x) ? x : 'x').ToArray());
            var parts = numbersOrX.Split('x'); // ["5125551212",,,"42"]

            if (parts.Length == 0)
            {
                return new AngularPhoneModel();
            }
            if (parts[0].Length < 10)
            {
                return new AngularPhoneModel();
            }

            var phoneModel = new AngularPhoneModel
            {
                Number = parts[0]
            };

            if (parts.Length > 1)
            {
                extension = parts.Last();
            }

            if (!string.IsNullOrEmpty(extension))
            {
                phoneModel.Extension = extension;
                if (extension.Length >= 4)
                {
                    phoneModel.Extension = extension.Substring(0, 4);
                }
            }

            return phoneModel;
        }

        private static void Populate([CanBeNull] Phone source, AngularPhoneModel model)
        {
            model.Number = source?.Number;
            model.FormattedNumber = source?.ToString();
            model.Extension = source?.Extension;
        }

        private static void Populate([CanBeNull] RavenPhone source, AngularPhoneModel model)
        {
            model.Number = source?.Number;
            model.FormattedNumber = source?.ToString();
            model.Extension = source?.Extension;
        }

        protected override AngularPhoneModel Handle(Request request)
        {
            if (request.HavePhoneNumber)
            {
                return Convert(request.PhoneNumber);
            }

            if (request.HavePhone)
            {
                return Convert(request.Phone);
            }

            if (request.HaveRavenPhone)
            {
                return Convert(request.RavenPhone);
            }

            throw new NotImplementedException(nameof(ConvertToAngularPhoneModel) + " not implemented for this type");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularPhoneModel>
        {
            // ReSharper disable once NotNullMemberIsNotInitialized
            public Request([CanBeNull] RavenPhone phone)
            {
                RavenPhone = phone;
                HaveRavenPhone = true;
            }

            // ReSharper disable once NotNullMemberIsNotInitialized
            public Request([CanBeNull] Phone phone)
            {
                Phone = phone;
                HavePhone = true;
            }

            public Request([NotNull] string phoneNumber)
            {
                PhoneNumber = phoneNumber;
                HavePhoneNumber = true;
            }

            public bool HaveRavenPhone { get; }

            public bool HavePhone { get; }

            public bool HavePhoneNumber { get; }

            [CanBeNull]
            public RavenPhone RavenPhone { get; }

            [CanBeNull]
            public Phone Phone { get; }

            [NotNull]
            public string PhoneNumber { get; }
        }
    }
}