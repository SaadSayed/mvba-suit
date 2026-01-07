namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveBankruptcyCertificateOfService
	{
		string DebtorServiceLanguage { get; set; }
		string PartiesForCertificateOfService { get; set; }
		string ServiceTypes { get; set; }
	}
}