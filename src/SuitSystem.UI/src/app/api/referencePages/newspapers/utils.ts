import { NewspaperModel } from "../../../../TypeScript/NewspaperModel";
import { COUNTY_LIST } from "../../../constants/COUNTY_LIST";
import { INewspaper } from "../../../../pages/reference/Newspapers/INewspaper";
import { APIToAddress } from "../../../utilities/address/conversionUtils";
import { findListOption } from '../../../utilities/listOption/findListOption';
import { APIToPhone } from "../../../utilities/phone/conversionUtils";
import { validateAndAlert } from "../../mailout/workOrders/transforms/validateAndAlert";
import { APIKeyAndDescriptionToListOption } from "../../../utilities/listOption/APIKeyAndDescriptionToListOption";

const propertiesOkayForNull = [
    "Address",
    "Comment",
    "ContactName",
    "Email",
    "Fax",
    "Phone",
    "PublicationDay",
]

export function transformNewspaperModelToNewspaper(newspaperModel: NewspaperModel | null): INewspaper {
    validateAndAlert(newspaperModel ?? {}, "Newspaper", propertiesOkayForNull);
    
    if (!newspaperModel) {
        return {
            id: '',
            address: APIToAddress(null),
            comment: '',
            contactName: '',
            county: { label: "", value: "" },
            email: '',
            fax: APIToPhone(null),
            name: '',
            phone: APIToPhone(null),
            publicationDay: '',
            canDownloadLabel: false,
        }
    }
    return {
        id: newspaperModel.Id,
        address: APIToAddress(newspaperModel.Address),
        comment: newspaperModel.Comment ?? '',
        contactName: newspaperModel.ContactName ?? '',
        county: APIKeyAndDescriptionToListOption(
            newspaperModel.County),
        email: newspaperModel.Email ?? '',
        fax: APIToPhone(newspaperModel.Fax),
        name: newspaperModel.Name ?? '',
        phone: APIToPhone(newspaperModel.Phone),
        publicationDay: newspaperModel.PublicationDay ?? '',
        canDownloadLabel: newspaperModel.CanDownloadLabel,
    }
}

export function transformNewspaperModelArraytoNewspaperArray(newspaperModel: NewspaperModel[]): INewspaper[] {
    const newspapers = [];
    for( let i = 0, length = newspaperModel.length; i < length; i++) {
        newspapers.push(transformNewspaperModelToNewspaper(newspaperModel[i]))
    }
    return newspapers;
}