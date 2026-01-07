import { IPhone } from "../../../app/interfaces/IPhone";
import { IFaxWithExtensionFormData } from "../PhoneWithExtension/interfaces";

export function createFaxFormDefaults(fax: IPhone | undefined): IFaxWithExtensionFormData {
    return {
        FaxNumber: fax?.number ?? '',
        FaxExtension: fax?.extension ?? '',
    };
}