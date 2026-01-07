using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ServicePartyType : NamedConstant<ServicePartyType>, IHaveDescription
	{
		public static readonly ServicePartyType Attorney = new ServicePartyType(
			"attorney",
			"Attorney",
			"Attorney");
		public static readonly ServicePartyType BranchManager = new ServicePartyType(
			"branchmanager",
			"Branch Manager",
			"Branch Manager");
		public static readonly ServicePartyType Director = new ServicePartyType(
			"director",
			"Director",
			"Director");
		public static readonly ServicePartyType Executor = new ServicePartyType(
			"executor",
			"Executor",
			"Executor");
		public static readonly ServicePartyType FormerOfficer = new ServicePartyType(
			"formerofficer",
			"Former Officer",
			"Former Officer");
		public static readonly ServicePartyType LegalCounsel = new ServicePartyType(
			"legalcounsel",
			"Legal Counsel",
			"Legal Counsel");
		public static readonly ServicePartyType Manager = new ServicePartyType(
			"manager",
			"Manager",
			"Manager");
		public static readonly ServicePartyType Member = new ServicePartyType(
			"member",
			"Member",
			"Member");
		public static readonly ServicePartyType None = new ServicePartyType(
			"none",
			"None",
			"");
		public static readonly ServicePartyType Officer = new ServicePartyType(
			"officer",
			"Officer",
			"Officer");
		public static readonly ServicePartyType Partner = new ServicePartyType(
			"partner",
			"General Partner",
			"General Partner");
		public static readonly ServicePartyType President = new ServicePartyType(
			"president",
			"President",
			"President");
		public static readonly ServicePartyType PresidentOrAnyVicePresident = new ServicePartyType(
			"presidentoranyvicepresident",
			"President or Any Vice President",
			"President or Any Vice President");
		public static readonly ServicePartyType PresidentOrBranchManager = new ServicePartyType(
			"presidentorbranchmanager",
			"President or Branch Manager",
			"President or Branch Manager");
		[DefaultKey]
		public static readonly ServicePartyType RegisteredAgent = new ServicePartyType(
			"registered agent",
			"Registered Agent",
			"Registered Agent");
		public static readonly ServicePartyType Trustee = new ServicePartyType(
			"trustee",
			"Trustee",
			"Trustee");
		public static readonly ServicePartyType VicePresident = new ServicePartyType(
			"vicepresident",
			"Vice President",
			"Vice President");

		private ServicePartyType(string key, string description, string templateText)
		{
			Description = description;
			TemplateText = templateText;
			Add(key, this);
		}

		public string TemplateText { get; }
		public string Description { get; }
	}
}