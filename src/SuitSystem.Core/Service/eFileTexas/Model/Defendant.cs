using System;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class Defendant : IDefendant
    {
        public IAttorney Attorney { get; set; }
        public string GivenName { get; set; }
        public bool IsIndividual { get; set; }
        public IAddress MailingAddress { get; set; }
        public string MiddleName { get; set; }
        public string NameSuffix { get; set; }
        public string RoleCode { get; set; }
        public string Surname { get; set; }
        public string Guid { get; private set; }
        public string Label { get; set; }
        public string OrganizationName { get; set; }
    }
}