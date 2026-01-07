using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyEntityModel
    {
        public BankruptcyEntityModel()
        {
            Descriptions = new List<LabelValueAngularModel>();
        }

        public BankruptcyEntityModel(int id, string name)
        {
            Id = id;
            Name = name;
            Descriptions = new List<LabelValueAngularModel>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public bool Disabled { get; set; }
        public List<LabelValueAngularModel> Descriptions { get; set; }
    }
}