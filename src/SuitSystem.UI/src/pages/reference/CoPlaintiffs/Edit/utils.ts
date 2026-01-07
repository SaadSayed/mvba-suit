import Debug from 'debug';
import { IAddress } from '../../../../app/interfaces/IAddress';
import { ICoPlaintiff } from '../../../../app/interfaces/ICoPlaintiff';
import { isNonEmptyString } from '../../../../app/utilities/form/isNotEmptyString';
import { IncludeTypes } from './constants';
import { CoPlaintiffFormData } from './interfaces';
import { NEW_FORM_DEFAULTS } from './validation';
const log = Debug('pages:reference:CoPlaintiffs:Edit:utils');

function createIncludesList(coPlaintiff: ICoPlaintiff): string[] {
    const includes = [];
    if (coPlaintiff.includeInPetition) includes.push(IncludeTypes.Petition);
    if (coPlaintiff.includeInJudgment) includes.push(IncludeTypes.Judgment);
    if (coPlaintiff.includeInLetters) includes.push(IncludeTypes.Letters);
    return includes;
}

export function getDefaults(coPlaintiff: ICoPlaintiff | undefined): CoPlaintiffFormData {
    if (!coPlaintiff) {
        return NEW_FORM_DEFAULTS;
    }
    log('getDefaults: ', coPlaintiff);
    return {
        Name: coPlaintiff.name ?? '',
        CoPlaintiffType: coPlaintiff.coPlaintiffType?.value ?? '', // IListOption
        ContactPersonName: coPlaintiff.contactPersonName ?? '',
        ContactPersonTitle: coPlaintiff.contactPersonTitle ?? '',
        Include: createIncludesList(coPlaintiff), // CheckMarks
        ScheduleDisplay: coPlaintiff.scheduleDisplayType.value ?? '', // RadioButtons
        Counties: coPlaintiff.counties, // Multi-Select
        PetitionLanguage: coPlaintiff.petitionLanguage ?? '',
        JudgmentLanguage: coPlaintiff.judgmentLanguage ?? '',

        // AddressFormData
        CareOf: coPlaintiff.address.careOf ?? '',
        Street: coPlaintiff.address.street ?? '',
        City: coPlaintiff.address.city ?? '',
        State: coPlaintiff.address.state?.value ?? '',
        ZipCode: coPlaintiff.address.zipCode ?? '',
        ZipPlus: coPlaintiff.address.zipPlus ?? ''
    };
}

export function canDownloadLabel(address: IAddress) {
    const { street, zipCode, city, state } = address;
    const hasStreet = isNonEmptyString(street);
    const hasCity = isNonEmptyString(city);
    const hasState = isNonEmptyString(state?.value);
    const hasZip = isNonEmptyString(zipCode);

    return hasStreet && hasCity && hasState && hasZip;
}
