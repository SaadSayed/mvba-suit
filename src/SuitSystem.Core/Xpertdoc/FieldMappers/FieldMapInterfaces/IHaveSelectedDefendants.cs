using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveSelectedDefendants
	{
		bool HasSelectedDefendants { get; set; }
		IList<string> SelectedDefendantDescriptionsWithCapacity { get; set; }
		IList<string> SelectedDefendantNames { get; set; }
		IList<DefendantModelForTemplates> SelectedDefendants { get; set; }
		IList<string> SelectedDefendantDescriptions { get; set; }
	}

	public interface IHaveLetterDefendants
	{
		bool HasSelectedDefendants { get; set; }
		IList<LetterDefendantModelForTemplates> SelectedDefendants { get; set; }
	}

	public interface IHaveWaiverOfServiceDefendants
	{
		bool HasWaiverOfServiceDefendants { get; set; }
		IList<LetterDefendantModelForTemplates> WaiverOfServiceDefendants { get; set; }
	}

	public interface IHaveCoverLetterForPetitionDefendants
	{
		IList<LetterDefendantModelForTemplates> CoverLetterForPetitionDefendants { get; set; }
	}

	public interface IHaveRequestForDisclosureItems
	{
		IList<RequestForDisclosureModelForTemplates> RequestForDisclosureItems { get; set; }
	}

	public interface IHaveNoticeOfSaleCoverLetterDefendants
	{
		bool HasSelectedDefendants { get; set; }
		IList<DefendantModelForNoticeOfSaleCoverLetter> SelectedDefendants { get; set; }
	}

	public interface IHaveNoticeOfSaleCoverLetterAttorneys
	{
		bool HasSelectedAnswers { get; set; }
		IList<AttorneyModelForNoticeOfSaleCoverLetter> SelectedAttorneys { get; set; }
	}

	public interface IHaveCertifiedMailFor
	{
		IList<CertifiedMailModelForTemplates> CertifiedMailFor { get; set; }
	}

	public interface IHaveLetterAttorneys
	{
		bool HasSelectedAttorneys { get; set; }
		IList<LetterAttorneyModelForTemplates> SelectedAttorneys { get; set; }
	}
}