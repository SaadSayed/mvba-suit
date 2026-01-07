import {
    IBankruptcyPropertyAccount,
    IBankruptcyPropertyAccountFormData,
    IBankruptcyTaxRecord
} from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';
import { IPropertyType } from '../../../../pages/Mailouts/LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypes/interface';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { BankruptcyTaxRecordReactModel } from '../../../../TypeScript/BankruptcyTaxRecordReactModel';
import { APIToAddress } from '../../../utilities/address/conversionUtils';
import { Request as CreateRequest } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Create.request';
import { Request as UpdateRequest } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Update.request';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';
import { stripDecimalForCurrency } from '../../../utilities/strings/stripDecimalForCurrency';

export function APIToTaxRecord(
    taxRecord: BankruptcyTaxRecordReactModel
): IBankruptcyTaxRecord {
    return {
        id: taxRecord.Id,
        //Key? 
        subjurisdiction: APIKeyAndDescriptionToListOption(taxRecord.Subjurisdiction),
        baseTax: taxRecord.BaseTax,
        maintenanceOperationsTax: taxRecord.MaintenanceOperationsTax,
        interestSinkingTax: taxRecord.InterestSinkingTax,
        delinquencyDate: taxRecord.DelinquencyDate,
        feeDue: taxRecord.FeeDue,
        interestDue: taxRecord.InterestDue,
        penaltyDue: taxRecord.PenaltyDue,
        taxYear: taxRecord.TaxYear,
        totalDue: taxRecord.TotalDue,
        isSubTotal: taxRecord.IsSubTotal,
        isTotal: taxRecord.IsTotal,
        totalDescription: taxRecord.TotalDescription,
        isEstimate: taxRecord.IsEstimate
    };
}

export function APIToPropertyAccount(
    account: BankruptcyPropertyAccountReactModel
): IBankruptcyPropertyAccount {
    return {
        id: account.Id,
        accountNumber: account.AccountNumber,
        geoNumber: account.GeoNumber,
        isActive: account.IsActive,
        showMOIS: account.ShowMOIS,
        propertyDescription: account.PropertyDescription,
        propertyType: APIKeyAndDescriptionToListOption(account.PropertyType),
        isTractActive: account.IsTractActive,
        tractId: account.TractId,
        enterprisePropertyAccountId: account.EnterprisePropertyAccountId,
        jurisdiction: APIKeyAndDescriptionToListOption(account.Jurisdiction),
        situsAddress: APIToAddress(account.SitusAddress),
        taxRecords: account.TaxRecords.map(APIToTaxRecord)
    };
}

function formDataToRequest(data: IBankruptcyPropertyAccountFormData) {
    return {
        AccountNumber: data.AccountNumber,
        GeoNumber: data.GeoNumber,
        JurisdictionKey: data.Jurisdiction,
        PropertyTypeKey: data.PropertyType
    };
}

export function formDataToAPICreateRequest(
    data: IBankruptcyPropertyAccountFormData,
    tractId: string
): CreateRequest {
    return {
        ...formDataToRequest(data),
        TractId: tractId,
        EnterprisePropertyAccountId: null
    };
}

export function formDataToAPIUpdateRequest(
    data: IBankruptcyPropertyAccountFormData,
    propertyAccountId: string
): UpdateRequest {
    return {
        ...formDataToRequest(data),
        Id: propertyAccountId
    };
}