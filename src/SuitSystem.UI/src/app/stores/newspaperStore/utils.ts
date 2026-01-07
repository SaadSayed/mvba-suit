import { Request } from '../../../TypeScript/NewspapersController.Create.request';
import { INewspaperFormData } from '../../../pages/reference/Newspapers/Edit/validation';
import { STATE_LIST } from '../../constants/STATE_LIST';
import { IAddress } from '../../interfaces/IAddress';
import { formatInternationalAddressAsString } from '../../utilities/address/formatAddressAsString';
import { findListOption } from '../../utilities/listOption/findListOption';
import { transformPhoneToAPIPhone } from '../../utilities/phone/transformPhoneToAPIphone';

export function convertFromDataToAddressModel(form: INewspaperFormData): IAddress {
    const street = form.Street;
    const city = form.City;
    const state = form.State ? findListOption(form.State, STATE_LIST) : undefined;
    const zipCode = form.ZipCode;
    const zipPlus = form.ZipPlus;
    return {
        careOf: form.CareOf,
        street,
        city,
        state,
        zipCode,
        zipPlus,
        country: { value: 'us', label: "United States"},
        singleLineAddress: formatInternationalAddressAsString({
            careOf: form.CareOf,
            street,
            city,
            state,
            zipCode,
            zipPlus
        })
    };
}

export function convertNewsPaperFormToRequestAPIModel(
    data: INewspaperFormData
): Request {
    return {
        Address: {
            CareOf: data.CareOf,
            Street: data.Street,
            City: data.City,
            StateKey: data.State,
            ZipCode: data.ZipCode,
            ZipPlus: data.ZipPlus
        },
        County: data.PublicationCounty,
        Fax: transformPhoneToAPIPhone(data.FaxNumber, data.FaxExtension),
        Name: data.Name,
        Comment: data.Comment,
        ContactName: data.ContactName,
        Phone: transformPhoneToAPIPhone(data.PhoneNumber, data.PhoneExtension),
        Email: data.Email,
        PublicationDay: data.PublicationDay
    };
}
 