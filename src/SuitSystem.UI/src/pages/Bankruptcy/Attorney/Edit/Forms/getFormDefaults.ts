import { createAddressFormDefaults } from "../../../../../components/Form/Address/createAddressFormDefaults";
import { createFaxFormDefaults } from "../../../../../components/Form/FaxWithExtension/createFaxFormDefaults";
import { createPhoneFormDefaults } from "../../../../../components/Form/PhoneWithExtension/createPhoneFormDefaults";
import { IBankruptcyAttorney, IBankruptcyAttorneyFormData } from "../../interfaces";


export function getFormDefaults(attorney: IBankruptcyAttorney | undefined): IBankruptcyAttorneyFormData {
    return {
        // https://github.com/mvbalaw/mvba-suit/issues/577#issuecomment-2718706828
        CommonAttorney: '',
        Name: attorney?.name ?? '',
        FirmName: attorney?.firmName ?? '',
        ...createPhoneFormDefaults(attorney?.phone),
        ...createFaxFormDefaults(attorney?.fax),
        Email: attorney?.email ?? '',
        ServiceType: attorney?.serviceType.value ?? '',
        ...createAddressFormDefaults(attorney?.address),
        Inactive: attorney?.inactive ?? false,
        LinkedParticipants: attorney?.linkedParticipants ?? [],
    }
}