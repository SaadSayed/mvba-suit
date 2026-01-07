using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class User : KeyEntity<User>
	{
		private IList<UserSelectedCase> _selectedCases;
		private IPersistentList<UserSelectedCase> _wrappedSelectedCases;
		private IList<Jurisdiction> _dataloadNotificationJurisdictions;
		private IPersistentList<Jurisdiction> _wrappedDataloadNotificationJurisdictions;
		private IPersistentList<Jurisdiction> _wrappedSummaryReportJurisdictions;
		private IList<Jurisdiction> _summaryReportJurisdictions;

		public virtual bool Active { get; set; }

		public virtual bool HasFieldsNeededToFileCase => !string.IsNullOrEmpty(EFileTexasEmail) && !string.IsNullOrEmpty(EFileTexasPassword);
		[NotNull]
		public virtual string DisplayName => BuildDisplayName(FirstName, MiddleName, LastName);

        public static string BuildDisplayName([CanBeNull] string firstName, [CanBeNull] string middleName, [NotNull] string lastName)
        {
            if (!string.IsNullOrEmpty(firstName))
            {
                return firstName + " " + lastName;
            }
            if (!string.IsNullOrEmpty(middleName))
            {
                return middleName + " " + lastName;
            }
            return lastName;
        }

        [TrimmedValueMaxLength(UserMap.EFileTexasPasswordMaxLength)]
		public virtual string EFileTexasPassword { get; set; }

		[TrimmedValueMaxLength(UserMap.EmailMaxLength)]
		public virtual string Email { get; set; }

		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(UserMap.FirstNameMaxLength)]
        [NotNull]
        public virtual string FirstName { get; set; }
		[TrimmedValueMaxLength(UserMap.InitialsMaxLength)]
		public virtual string Initials { get; set; }
        [TrimmedValueMaxLength(UserMap.LastNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string LastName { get; set; } = "Unknown"; // not null in the db

		[NaturalKey]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(UserMap.LoginNameMaxLength)]
        [NotNull]
        public virtual string LoginName { get; set; }
		[TrimmedValueMaxLength(UserMap.MiddleNameMaxLength)]
		public virtual string MiddleName { get; set; }
		[TrimmedValueMaxLength(UserMap.PreferredNameMaxLength)]
		public virtual string PreferredName { get; set; }
		[TrimmedValueMaxLength(UserMap.EFileTexasEmailMaxLength)]
		public virtual string EFileTexasEmail { get; set; }

		[NotNull]
		public virtual IList<Jurisdiction> DataloadNotificationJurisdictions => (_wrappedDataloadNotificationJurisdictions ?? (_wrappedDataloadNotificationJurisdictions = _dataloadNotificationJurisdictions.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_dataloadNotificationJurisdictions = _dataloadNotificationJurisdictions ?? new List<Jurisdiction>());

		public virtual IList<UserSelectedCase> SelectedCases => (_wrappedSelectedCases ?? (_wrappedSelectedCases = SetupBeforeAndAfterActions(_selectedCases)))
			.SetInternalList(_selectedCases = _selectedCases ?? new List<UserSelectedCase>());

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
			where T : class, ICanHaveNaturalKeys, ICanSetUser
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.User = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.User = null);
		}

		public override string Key { get; set; }
		[TrimmedValueMaxLength(UserMap.AliasMaxLength)]
		public virtual string Alias { get; set; }
		public virtual int EnterpriseId { get; set; }
		public virtual Phone Phone { get; set; }
		[RequiresNonNullValueForPersistence]
		[NotNull]
		public virtual Office Office { get; set; }
		[TrimmedValueMaxLength(UserMap.CourtesyTitleMaxLength)]
		public virtual string CourtesyTitle { get; set; }
		[TrimmedValueMaxLength(UserMap.NameSuffixMaxLength)]
		public virtual string NameSuffix { get; set; }
		[TrimmedValueMaxLength(UserMap.TitleMaxLength)]
		public virtual string Title { get; set; }

		[TrimmedValueMaxLength(UserMap.BarNumberMaxLength)]
		public virtual string BarNumber { get; set; }
		public virtual DateTime? NotaryExpiration { get; set; }

		[TrimmedValueMaxLength(UserMap.SignatureNameMaxLength)]
		public virtual string SignatureName { get; set; }

		[TrimmedValueMaxLength(UserMap.SignatureFontLetterMaxLength)]
		public virtual string SignatureFontLetter { get; set; }
		public virtual IList<Jurisdiction> SummaryReportJurisdictions => (_wrappedSummaryReportJurisdictions ?? (_wrappedSummaryReportJurisdictions = _summaryReportJurisdictions.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_summaryReportJurisdictions = _summaryReportJurisdictions ?? new List<Jurisdiction>());


		#region Permissions - these should not be accessed except by GetUserPermissions, UpdateUser, and SaveNewUser
		
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool IsAdmin { get; set; }

		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanEditAccountTaxes { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanChangeOtherUserComments { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanSendLastAction { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanImpersonatePermissions { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanChangeBankruptcies { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanChangeFilingStatus { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanChangeLookupData { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanChangeBankruptcyLookupData { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanDeleteFile { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanDeactivateCase { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanRequestMassMail { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanManageDataloads { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanImportHolds { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanSeeOthersEFilingsInTheMasterList { get; set; }
		[Obsolete("use _mediator.CurrentUserPermissions() to get permissions")]
		public virtual bool CanChangeTEAData { get; set; }
        public virtual bool IsLitigationLegalAssistant { get; set; }

        #endregion

        public static string CreateKey(string loginName)
        {
            return loginName.ToLower();
        }
        [JsonIgnore]
        public virtual bool SavedToRavenDb { get; set; }
    }
}