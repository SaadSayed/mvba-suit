using JetBrains.Annotations;

namespace SuitSystem.Core.Service.eFileTexas
{
    public class DocumentTypeInfo : IEFileTexasCode
    {
        [CanBeNull]
        public string Code { get; set; }
        public string Name { get; set; }
    }
}