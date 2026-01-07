import { ICommonBankruptcyAttorney } from '../interface';
import { ICommonBankruptcyAttorneyFormData } from './interfaces';

import { createAddressFormDefaults } from '../../../../components/Form/Address/createAddressFormDefaults';
import { createPhoneFormDefaults } from '../../../../components/Form/PhoneWithExtension/createPhoneFormDefaults';
import { createFaxFormDefaults } from '../../../../components/Form/FaxWithExtension/createFaxFormDefaults';

export function createFormDefaults(
    attorney: ICommonBankruptcyAttorney | undefined
): ICommonBankruptcyAttorneyFormData {
    return {
        ...createAddressFormDefaults(attorney?.address),
        ...createFaxFormDefaults(attorney?.fax),
        ...createPhoneFormDefaults(attorney?.phone),
        Name: attorney?.name ?? '',
        FirmName: attorney?.firmName ?? '',
        Email: attorney?.email ?? ''
    };
}
