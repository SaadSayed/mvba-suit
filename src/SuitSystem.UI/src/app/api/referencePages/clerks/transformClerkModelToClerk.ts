import { ClerkModel } from "../../../../TypeScript/ClerkModel";
import { IClerk } from "../../../interfaces/IClerk";
import { APIToAddress } from "../../../utilities/address/conversionUtils";
import { APIToPhone } from "../../../utilities/phone/conversionUtils";
import { validateAndAlert } from "../../mailout/workOrders/transforms/validateAndAlert";
import { APIKeyAndDescriptionToListOption } from "../../../utilities/listOption/APIKeyAndDescriptionToListOption";

const propertiesOkayForNull = [
    "CourtesyTitleTypeIdentifier"
]

export function transformClerkModelToClerk(model: ClerkModel | null): IClerk {
    validateAndAlert(model ?? {}, "Clerk", propertiesOkayForNull);
    
    if (!model) {
        return {
            address: APIToAddress(null),
            canDownloadLabel: false,
            clerkType: { label: "", value: "" },
            county: { label: "", value: "" },
            courtesyTitle: undefined,
            dateLastUpdated: undefined,
            fax: APIToPhone(null),
            id: '',
            name: '',
            phone: APIToPhone(null),
            lastUpdatedBy: { label: "", value: "" }
        }
    }
    return {
        address: APIToAddress(model.Address),
        canDownloadLabel: model.CanDownloadLabel,
        clerkType: APIKeyAndDescriptionToListOption(model.ClerkType),
        county: APIKeyAndDescriptionToListOption(model.County),
        courtesyTitle: APIKeyAndDescriptionToListOption(model.CourtesyTitleType),
        dateLastUpdated: model.DateLastUpdated ? new Date(model.DateLastUpdated) : undefined,
        fax: APIToPhone(model.Fax),
        id: model.Id,
        name: model.Name,
        phone: APIToPhone(model.Phone),
        lastUpdatedBy: APIKeyAndDescriptionToListOption(model.LastUpdatedBy)
    }
}

export function transformClerkModelArrayToClerkArray(model: ClerkModel[]): IClerk[] {
    const clerkList = [];
    for( let i = 0, length = model.length; i < length; i++) {
        clerkList.push(transformClerkModelToClerk(model[i]))
    }
    return clerkList;
}