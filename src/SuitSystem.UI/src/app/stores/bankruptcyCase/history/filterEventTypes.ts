import {
    BankruptcyCaseEventFilterType,
    BankruptcyCaseEventType,
    IBankruptcyCaseHistory
} from '../../../../pages/Bankruptcy/CaseHistory/interface';

/**
 * Filters the event types based on the selected filter types.
 * @param filterType List of selected filter types
 * @param list List of event types to filter
 * @returns Filtered list of event types
 */
export function filterEventTypes(
    filterType: BankruptcyCaseEventFilterType[],
    caseHistory: IBankruptcyCaseHistory[]
): IBankruptcyCaseHistory[] {
    const eventTypeMap: Record<
        BankruptcyCaseEventFilterType,
        BankruptcyCaseEventType[]
    > = {
        [BankruptcyCaseEventFilterType.CaseStatus]: [
            BankruptcyCaseEventType.CaseRemoved,
            BankruptcyCaseEventType.ChapterChanged,
            BankruptcyCaseEventType.StatusChanged
        ],
        [BankruptcyCaseEventFilterType.Claimants]: [
            BankruptcyCaseEventType.ClaimantEvent
        ],
        [BankruptcyCaseEventFilterType.Comments]: [
            BankruptcyCaseEventType.Comment
        ],
        [BankruptcyCaseEventFilterType.Documents]: [
            BankruptcyCaseEventType.DocumentCreated
        ],
        [BankruptcyCaseEventFilterType.Files]: [
            BankruptcyCaseEventType.FileDelete,
            BankruptcyCaseEventType.FileEdit,
            BankruptcyCaseEventType.FileUpload
        ],
        [BankruptcyCaseEventFilterType.AccountsTracts]: [
            BankruptcyCaseEventType.PropertyAdded,
            BankruptcyCaseEventType.PropertyDeactivated,
            BankruptcyCaseEventType.PropertyReactivated,
            BankruptcyCaseEventType.PropertyRemoved,
            BankruptcyCaseEventType.TractAdded,
            BankruptcyCaseEventType.TractDeactivated,
            BankruptcyCaseEventType.TractReactivated,
            BankruptcyCaseEventType.TractRemoved
        ],
        [BankruptcyCaseEventFilterType.LinkedSuits]: [
            BankruptcyCaseEventType.SuitFlagRemoved,
            BankruptcyCaseEventType.SuitFlagged,
            BankruptcyCaseEventType.SuitsSearched
        ]
    };
    if (filterType.length === 0) {
        return caseHistory;
    }

    const allowedTypes = filterType.flatMap((type) => eventTypeMap[type] || []);
    const allowedSet = new Set(allowedTypes);

    const filteredList = Array.isArray(caseHistory)
        ? caseHistory.filter((item) => allowedSet.has(item.eventCategory.value))
        : [];

    return filteredList;
}
