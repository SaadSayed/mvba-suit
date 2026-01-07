using MvbaCore;

namespace SuitSystem.Core.Service.Mediator
{
    public class MassMailFileFormat : NamedConstant<MassMailFileFormat>
    {
        public static readonly MassMailFileFormat Csg = new MassMailFileFormat("csg", "CSG"); // formerly Business Ink
        [DefaultKey]
        public static readonly MassMailFileFormat Renkim = new MassMailFileFormat("renkim", "Renkim");
        public static readonly MassMailFileFormat RenkimIncludeSpanish = new MassMailFileFormat("renkim-include-spanish", "Renkim include Spanish");

        private MassMailFileFormat(string key, string description)
        {
            Add(key, this);

            Description = description;
        }

        public string Description { get; set; }
    }
}