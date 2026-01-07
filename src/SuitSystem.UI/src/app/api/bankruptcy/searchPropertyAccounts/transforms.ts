import { PropertyAccountSearchResultReactModel } from "../../../../TypeScript/PropertyAccountSearchResultReactModel";
import { APIKeyAndDescriptionToListOption } from "../../../utilities/listOption/APIKeyAndDescriptionToListOption";
import { IBankruptcySearchPropertyAccounts } from "./interfaces";

export function APIToSearch(
    item: PropertyAccountSearchResultReactModel
): IBankruptcySearchPropertyAccounts {
    return {
        id: item.EnterprisePropertyAccountId,
        geoNumber: item.GeoNumber,
        ownerKey: item.OwnerKey,
        propertyDescription: item.PropertyDescription,
        address: item.Address,
        jurisdiction: APIKeyAndDescriptionToListOption(item.Jurisdiction),
        subjurisdiction: APIKeyAndDescriptionToListOption(item.Subjurisdiction),
        baseTax: item.BaseTax,
        holds: item.Holds.map(APIKeyAndDescriptionToListOption),
        existingCases: item.ExistingCases.map(APIKeyAndDescriptionToListOption),
        causeNumber: item.CauseNumber,
        bankruptcyCaseNumber: item.BankruptcyCaseNumber,
        lastWorksheet: item.LastWorksheet,
        lastUserComment: item.LastUserComment,
        returnDate: item.ReturnDate ?? new Date(item.ReturnDate),
        yearsDue: item.YearsDue,
        judgmentDate: item.JudgmentDate ?? new Date(item.JudgmentDate),
        dateFiled: item.DateFiled ?? new Date(item.DateFiled),
        lastAction: item.LastAction,
        accountNumber: item.AccountNumber,
        ownerName: item.OwnerName,
        totalDue: item.TotalDue,
        dataLoadDate: item.DataLoadDate ?? new Date(item.DataLoadDate),
        dataLoadFileName: item.DataLoadFileName
    };
}