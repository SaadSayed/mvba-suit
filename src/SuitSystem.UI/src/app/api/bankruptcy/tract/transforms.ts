import {
    IBankruptcyTract,
    IBankruptcyTractFormData
} from '../../../../pages/Bankruptcy/Tract/interfaces';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { APIToAddress } from '../../../utilities/address/conversionUtils';
import { Request as UpdateRequest } from '../../../../TypeScript/BankruptcyTractsReactController.Update.request';
import { Request as CreateRequest } from '../../../../TypeScript/BankruptcyTractsReactController.Create.request';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export function APIToTract(tract: BankruptcyTractReactModel): IBankruptcyTract {
    return {
        id: tract.Id,
        bankruptcyCaseId: tract.BankruptcyCaseId,
        jurisdictions: tract.Jurisdictions.map(APIKeyAndDescriptionToListOption),
        accountNumber: tract.AccountNumber,
        assessedName: tract.AssessedName,
        propertyDescription: tract.PropertyDescription,
        situsAddress: APIToAddress(tract.SitusAddress),
        isActive: tract.IsActive,
        displayOrderNumber: tract.DisplayOrderNumber,
        propertyType: APIKeyAndDescriptionToListOption(tract.PropertyType),
        propertyAccounts: tract.PropertyAccounts,
        bankruptcyClaims: tract.BankruptcyClaims,
        baseTax: tract.BaseTax,
        totalTax: tract.TotalTax,
        dateOfLastClaim: tract.DateOfLastClaim ? new Date(tract.DateOfLastClaim) : null,
        yearsDue: tract.YearsDue,
        hasClaims: tract.HasClaims
    };
}

function createRequst(data: IBankruptcyTractFormData) {
    return {
        AccountNumber: data.AccountNumber,
        PropertyTypeKey: data.PropertyType,
        AssessedName: data.AssessedName,
        PropertyDescription: data.PropertyDescription,
        SitusAddress: {
            CareOf: data.CareOf,
            City: data.City,
            StateKey: data.State,
            Street: data.Street,
            ZipCode: data.ZipCode,
            ZipPlus: data.ZipPlus
        },
        DisplayOrderNumber: parseFloat(data.TractNumber)
    };
}

export function formDataToAPIUpdateRequest(
    data: IBankruptcyTractFormData,
    tractId: string
): UpdateRequest {
    return {
        Id: tractId,
        ...createRequst(data)
    };
}

export function formDataToAPICreateRequest(
    data: IBankruptcyTractFormData,
    bankruptcyCaseId: string
): CreateRequest {
    return {
        BankruptcyCaseId: bankruptcyCaseId,
        // https://github.com/mvbalaw/mvba-suit/issues/602#issuecomment-2734786365
        EnterprisePropertyAccountId: null, // TODO: Remove this.
        ...createRequst(data)
    };
}
