import { ICommonBankruptcyTrusteeFormData } from './interfaces';
import { createAddressFormDefaults } from '../../../../components/Form/Address/createAddressFormDefaults';
import { createPhoneFormDefaults } from '../../../../components/Form/PhoneWithExtension/createPhoneFormDefaults';
import { createFaxFormDefaults } from '../../../../components/Form/FaxWithExtension/createFaxFormDefaults';
import { ICommonBankruptcyTrustee } from '../interfaces';

export function createFormDefaults(
    trustee: ICommonBankruptcyTrustee | undefined
): ICommonBankruptcyTrusteeFormData {
    return {
        ...createAddressFormDefaults(trustee?.address),
        ...createFaxFormDefaults(trustee?.fax),
        ...createPhoneFormDefaults(trustee?.phone),
        Name: trustee?.name ?? '',
        Email: trustee?.email ?? ''
    };
}
