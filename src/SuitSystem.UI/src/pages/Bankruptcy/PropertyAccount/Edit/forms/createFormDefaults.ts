import {
    IBankruptcyPropertyAccount,
    IBankruptcyPropertyAccountWithTaxTableFormData,
    IBankruptcyTaxRecord,
    ITaxRecordFormData,
} from '../../interfaces';

export function createTaxRecordDefaults(taxRecords: IBankruptcyTaxRecord[]) {
    const defaultLists: ITaxRecordFormData[] = [];

    for (let i = 0; i < taxRecords.length; i++) {
        const record = taxRecords[i];
        defaultLists.push({
            BaseTax: record.baseTax ?? '',
            IsEstimate: record.isEstimate ?? false,
            DelinquencyDate: record.delinquencyDate,
            Id: record.id ?? ''
        });
    }
    return defaultLists;
}