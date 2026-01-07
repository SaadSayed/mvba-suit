using System.Collections.Generic;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ServiceType : NamedConstant<ServiceType>, IHaveDescription
	{
		public const string SecretaryOfStateExecutionCounty = "Travis";

		public static readonly ServiceType CertifiedMail = new ServiceType(
			"certified",
			"Certified Mail", new List<string>
				                  {
					                  "personal",
					                  "certified"
				                  });

		public static readonly ServiceType CitationByPosting = new ServiceType(
			"citationByPosting",
			"Citation by Posting", new List<string>
				                       {
					                       "personal"
				                       });

		public static readonly ServiceType CitationByPublication = new ServiceType(
			"citationByPublication",
			"Citation by Publication", new List<string>
				                           {
					                           "personal"
				                           });

		public static readonly ServiceType NoService = new ServiceType(
			"noService",
			"No Service", new List<string>());

		[DefaultKey]
		public static readonly ServiceType PersonalService = new ServiceType(
			"personal",
			"Personal Service", new List<string>
				                    {
					                    "personal"
				                    });

		public static readonly ServiceType PrivateProcessServer = new ServiceType(
			"private",
			"Private Process Server", new List<string>
				                          {
					                          "personal"
				                          });

		public static readonly ServiceType Rule106 = new ServiceType(
			"rule106",
			"Rule 106", new List<string>
				            {
					            "rule106"
				            });

		public static readonly ServiceType SecretaryOfState = new ServiceType(
			"secretary",
			"Secretary of State", new List<string>
				                      {
					                      "personal"
				                      });


		private ServiceType(string key, string description, List<string> serviceBlockTypes)
		{
			Description = description;
			ServiceBlockTypes = serviceBlockTypes;
			Add(key, this);
		}

		public List<string> ServiceBlockTypes { get; }
		public string Description { get; }
	}

	public static class ServiceTypeExtensions
	{
		public static string GetCitationType(this ServiceType serviceType)
		{
			if (serviceType == ServiceType.CitationByPosting)
			{
				return "posting";
			}
			return serviceType == ServiceType.CitationByPublication ? "publication" : "";
		}
	}
}