import {
    ICaseTax,
    IPropertyTaxAccount,
    ITaxRecord,
    ITractTax,
    TaxRecordState
} from '../../../../../pages/Bankruptcy/ShowTaxes/interfaces';
import { CaseTaxDisplayReactModel } from '../../../../../TypeScript/CaseTaxDisplayReactModel';
import { PropertyAccountTaxDisplayReactModel } from '../../../../../TypeScript/PropertyAccountTaxDisplayReactModel';
import { TaxRecordTaxDisplayReactModel } from '../../../../../TypeScript/TaxRecordTaxDisplayReactModel';
import { TractTaxDisplayReactModel } from '../../../../../TypeScript/TractTaxDisplayReactModel';
import { AlertType } from '../../../../interfaces/AlertType';
import { APIKeyAndDescriptionToListOption } from '../../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export function APIToTaxRecordState(api: string): TaxRecordState | string {
    switch (api) {
        case 'ChangedInEnterprise':
            return TaxRecordState.Changed;
        case 'AddedFromEnterprise':
            return TaxRecordState.Added;
        case 'RemovedFromEnterprise':
            return TaxRecordState.Removed;
        default:
            console.error(`Unknown TaxRecordState value: ${api}`);
            return api;   
    }
}

export function APIToMessageType(apiModel: string): AlertType {
    switch (apiModel) {
        case 'success':
            return AlertType.Success;
        case 'warning-1':
            return AlertType.Warning;
        case 'warning-2':
            return AlertType.Warning;
        default:
            throw new Error(`Unknown AlertType value: ${apiModel}`);
    }
}

export function APIToTaxRecord(apiModel: TaxRecordTaxDisplayReactModel): ITaxRecord {
    return {
        id: apiModel.Id,
        baseTax: apiModel.BaseTax,
        delinquencyDate: apiModel.DelinquencyDate
            ? new Date(apiModel.DelinquencyDate)
            : '',
        updatedDelequencyDate: apiModel.UpdatedDelinquencyDate
            ? new Date(apiModel.UpdatedDelinquencyDate)
            : '',
        subjurisdiction: APIKeyAndDescriptionToListOption(
            apiModel.Subjurisdiction
        ),
        taxYear: apiModel.TaxYear,
        updatedBaseTax: apiModel.UpdatedBaseTax,
        taxRecordState: APIToTaxRecordState(apiModel.TaxRecordState) as TaxRecordState,
    };
}

export function APIToPropertyTaxAccount(
    apiModel: PropertyAccountTaxDisplayReactModel,
    canUpdateTaxes: boolean
): IPropertyTaxAccount {
    return {
        id: apiModel.Id,
        jurisdiction: APIKeyAndDescriptionToListOption(apiModel.Jurisdiction),
        accountNumber: apiModel.AccountNumber,
        enterpriseAccountNumber: apiModel.EnterpriseAccountNumber,
        dataloadDate: apiModel.DataLoadDate ? new Date(apiModel.DataLoadDate) : '',
        message: {
            message: apiModel.Message.Message,
            messageType: APIToMessageType(apiModel.Message.MessageType)
        },
        taxRecord: canUpdateTaxes ? apiModel.TaxRecords.map(APIToTaxRecord) : []
    };
}

export function APIToTractTax(apiModel: TractTaxDisplayReactModel): ITractTax {
    return {
        id: apiModel.Id,
        accountNumber: apiModel.AccountNumber,
        description: apiModel.Description,
        propertyAccounts:   apiModel.PropertyAccounts.map((pa) =>
            APIToPropertyTaxAccount(pa, apiModel.CanUpdateTaxes)
    ),
        canUpdateTaxes: apiModel.CanUpdateTaxes
    };
}

export function APItoShowTaxes(
    apiModel: CaseTaxDisplayReactModel
): ICaseTax {
    return {
        bankruptcyCaseId: apiModel.BankruptcyCaseId,
        tracts: apiModel.Tracts.map(APIToTractTax),
    };
}
