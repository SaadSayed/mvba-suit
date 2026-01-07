import { IncludeTypes } from "../../../pages/reference/CoPlaintiffs/Edit/constants";
import { CoPlaintiffFormData } from "../../../pages/reference/CoPlaintiffs/Edit/interfaces";
import { Request } from "../../../TypeScript/CoPlaintiffsController.Update.request";
import { COUNTY_LIST } from "../../constants/COUNTY_LIST";
import { IListOption } from "../../interfaces/IListOption";
import { addressFormToAPIAddress, addressFormToAPIRequest } from "../address/addressFormToAPIAddress";
import { findListOption } from "../listOption/findListOption";

export function transformCountyListToIdArray(counties: (IListOption | null)[]): string[] {
    const countyIds: string[] = [];
    for(const county of counties) {
        const countyWithId = county ? findListOption(county.label, COUNTY_LIST) : null;
        if (countyWithId) {
            countyIds.push(countyWithId.value);
        }
    }
    return countyIds;
}

export function transformFormDataToRequest(data: CoPlaintiffFormData, id?: string): Request {
    return {
        ...addressFormToAPIRequest<CoPlaintiffFormData>(data),
        Id: id ?? '',
        ScheduleDisplayType: data.ScheduleDisplay,
        CoPlaintiffTypeId: data.CoPlaintiffType,
        ContactPersonName: data.ContactPersonName,
        ContactPersonTitle: data.ContactPersonTitle,
        CountyKeys: data.Counties && data.Counties.length > 0 ? transformCountyListToIdArray(data.Counties) : [],
        IncludeInJudgment: data.Include ? data.Include.includes(IncludeTypes.Judgment) : false,
        IncludeInLetters: data.Include ? data.Include.includes(IncludeTypes.Letters) : false,
        IncludeInPetition: data.Include ? data.Include.includes(IncludeTypes.Petition): false,
        JudgmentLanguage: data.JudgmentLanguage,
        Name: data.Name,
        PetitionLanguage: data.PetitionLanguage,
    }
}