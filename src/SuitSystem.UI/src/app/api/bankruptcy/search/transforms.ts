import { BankruptcyCaseListingReactModel } from '../../../../TypeScript/BankruptcyCaseListingReactModel';
import { APIKeyAndDescriptionToListOptionWithId } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';
import { IBankruptcySearch } from './interface';
import { Request } from '../../../../TypeScript/BankruptcySearchReactController.AdvancedSearch.request';
import { IBankruptcyAdvancedSearchFormData } from '../../../../pages/Bankruptcy/AdvancedSearch/interfaces';
import { formatCurrency } from '../../../../components/Form/Currency/CurrencyInput';

export function APIToSearch(
    api: BankruptcyCaseListingReactModel
): IBankruptcySearch {
    return {
        baseTax: formatCurrency(api.BaseTax),
        totalDue: formatCurrency(api.TotalDue),
        totalClaimed: api.TotalClaimed,
        dateFiled: api.DateFiled,
        caseNumber: api.CaseNumber,
        id: api.Id,
        caseStatus: APIKeyAndDescriptionToListOptionWithId(api.CaseStatus),
        court: api.Court,
        dateCreated: api.DateCreated,
        claimants: api.Claimants,
        debtors: api.Debtors,
        chapterType: api.ChapterType,
        claims: api.Claims.map((claim) => ({
            date: new Date(claim.Date),
            description: claim.Description
        })),
        objections: api.Objections.map((objection) => ({
            date: new Date(objection.Date),
            description: objection.Description
        })),
        caseAlert: api.CaseAlert
    };
}

export function formDataToAPIRequest({
    data,
    pageNumber, pageSize
}:    {data: IBankruptcyAdvancedSearchFormData,
    pageNumber: number,
    pageSize: number} ): Request {
    return {
        PageSize: pageSize,
        PageNumber: pageNumber,
        ClaimantType: data.ClaimantType,
        Claimants: data.Claimants,
        ChapterTypes: data.ChapterTypes,
        Courts: data.Courts,
        BankruptcyStatusTypes: data.BankruptcyStatusTypes,
        ActivityTypes: data.ActivityTypes,
        FilingDateFrom: data.FilingDateFrom
            ? data.FilingDateFrom.toISOString()
            : '',
        FilingDateTo: data.FilingDateTo
            ? data.FilingDateTo.toISOString()
            : '',
        StatusDateFrom: data.StatusDateFrom
            ? data.StatusDateFrom.toISOString()
            : '',
        StatusDateTo: data.StatusDateTo
            ? data.StatusDateTo.toISOString()
            : '',
        ActivityDateFrom: data.ActivityDateFrom
            ? data.ActivityDateFrom.toISOString()
            : '',
        ActivityDateTo: data.ActivityDateTo
            ? data.ActivityDateTo.toISOString()
            : '',
        ExcludeCasesWithNoAccounts: data.ExcludeCasesWithNoAccounts,
        AssetTypes: data.AssetTypes,
        SortBy: data.SortBy
    };
}
