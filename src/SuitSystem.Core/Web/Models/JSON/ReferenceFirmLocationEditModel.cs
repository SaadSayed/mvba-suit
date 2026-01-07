using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Web.Models.JSON
{
    public interface IReferenceFirmLocationModel
    {
        AngularPhoneModel Phone { get; set; }
        AngularPhoneModel Fax { get; set; }
        string ControlNumber { get; set; }
        bool Inactive { get; set; }
        string LocationName { get; set; }
    }

    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ReferenceFirmLocationEditModel : BaseJsonEditModel, IReferenceFirmLocationModel
    {
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();

        public IList<ChangeHistory> ChangeHistory { get; set; } = new List<ChangeHistory>();

        public string ReferenceFirmControlNumber { get; set; }
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
        public string ControlNumber { get; set; }
        public bool Inactive { get; set; }
        public string LocationName { get; set; }
    }
}