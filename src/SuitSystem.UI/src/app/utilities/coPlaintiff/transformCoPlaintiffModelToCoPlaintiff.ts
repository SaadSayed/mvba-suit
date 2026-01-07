import { CoPlaintiffAmountTypeModel } from '../../../TypeScript/CoPlaintiffAmountTypeModel';
import { CommonCoPlaintiffModel } from '../../../TypeScript/CommonCoPlaintiffModel';
import { validateAndAlert } from '../../api/mailout/workOrders/transforms/validateAndAlert';
import { COUNTY_LIST } from '../../constants/COUNTY_LIST';
import { CO_PLAINTIFF_SCHEDULE_DISPLAY_LIST } from '../../constants/CO_PLAINTIFF_SCHEDULE_DISPLAY_LIST';
import {
    ICoPlaintiff,
    ICoPlaintiffAmountType
} from '../../interfaces/ICoPlaintiff';
import { IListOption } from '../../interfaces/IListOption';
import { APIToAddress } from '../address/conversionUtils';
import { APIKeyAndDescriptionToListOption } from '../listOption/APIKeyAndDescriptionToListOption';
import { APIListItemToIListOption } from '../listOption/convertListITemToIListOption';
import { findListOption } from '../listOption/findListOption';
import { printListOptions } from '../listOption/printListOptions';

export function getSelectedCountyList(countyIds: string[]): IListOption[] {
    const countyList = [];
    for (let i = 0; i < countyIds.length; i++) {
        const county = findListOption(countyIds[i], COUNTY_LIST);
        if (county) {
            countyList.push(county);
        }
    }
    return countyList;
}

export function tranformCoPlaintiffAmountTypeAmountType(
    model: CoPlaintiffAmountTypeModel | null
): ICoPlaintiffAmountType {
    if (!model) {
        return {
            id: '',
            coPlaintiffId: '',
            description: '',
            fee: '',
            inactive: false
        };
    }

    return {
        id: `${model.Id}`,
        coPlaintiffId: `${model.CoPlaintiffId}`,
        description: model.Description,
        fee: `${model.Fee}`,
        inactive: model.Inactive
    };
}

export function tranformCoPlaintiffModelToCoPlaintiff(
    model: CommonCoPlaintiffModel | null
): ICoPlaintiff {
    validateAndAlert(model ?? {}, 'Co-Plaintiff');

    if (!model) {
        return {
            id: '',
            name: '',
            address: APIToAddress(null),
            amountTypes: [],
            coPlaintiffType: { label: '', value: '' },
            contactPersonName: '',
            contactPersonTitle: '',
            counties: [],
            includeInJudgment: false,
            includeInLetters: false,
            includeInPetition: false,
            judgmentLanguage: '',
            petitionLanguage: '',
            scheduleDisplayType: APIKeyAndDescriptionToListOption(),
            canDownloadLabel: false,
            isListCoPlaintiff: false,
        };
    }
    const countyList = getSelectedCountyList(model.CountyIds);
    const formattedCountyList = printListOptions(countyList);
    return {
        id: model.Id,
        name: model.Name,
        address: APIToAddress(model.Address),
        amountTypes: model.AmountTypes.map(
            tranformCoPlaintiffAmountTypeAmountType
        ),
        coPlaintiffType: APIListItemToIListOption(model.CoPlaintiffType),
        contactPersonName: model.ContactPersonName,
        contactPersonTitle: model.ContactPersonTitle,
        counties: countyList,
        includeInJudgment: model.IncludeInJudgment,
        includeInLetters: model.IncludeInLetters,
        includeInPetition: model.IncludeInPetition,
        judgmentLanguage: model.JudgmentLanguage,
        petitionLanguage: model.PetitionLanguage,
        scheduleDisplayType: APIKeyAndDescriptionToListOption(model.ScheduleDisplay),
        canDownloadLabel: model.CanDownloadLabel,
        // This will flip the flag on the co-plaintiff object
        // if a list co-plaintiff with the same id exists in the store.
        isListCoPlaintiff: false // <-- This is not a list co-plaintiff.
    };
}
