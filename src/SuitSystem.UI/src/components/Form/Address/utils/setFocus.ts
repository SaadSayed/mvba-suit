import Debug from 'debug';
import { UseFormReturn } from 'react-hook-form';
import { isNonEmptyString } from '../../../../app/utilities/form/isNotEmptyString';
const log = Debug('components:ReactHookForm:Address:utils:setFocus');

interface SetFocus {
    methods: UseFormReturn;
    fieldName: string;
    escapeField: string;
    StreetName: string;
    CityName: string;
    StateName: string;
    ZipCodeName: string;
    ZipPlusName: string;
}

export function setFocus({
    methods,
    fieldName,
    StreetName = 'Street',
    CityName = 'City',
    StateName = 'State',
    ZipCodeName = 'ZipCode',
    ZipPlusName = 'ZipPlus',
    escapeField
}: SetFocus) {
    log('decide focus given tab event from fieldName: ', fieldName);

    const { setFocus } = methods;
    const street = isNonEmptyString(methods.getValues(StreetName));
    const city = isNonEmptyString(methods.getValues(CityName));
    const state = isNonEmptyString(methods.getValues(StateName));
    const zip = isNonEmptyString(methods.getValues(ZipCodeName));

    if (fieldName === StreetName) {
        log(`Street: street: ${street}, city: ${city}, state: ${state}, zip: ${zip}`);
        if (!street && !city && !state && !zip) setFocus(escapeField);
        else if (!city && !state && !zip) {
            log("setFocus to ZipCode", ZipCodeName);
            setFocus(ZipCodeName);
        }
        else if (street && city && state && zip) setFocus(CityName);
        else if (!city) setFocus(CityName);
        else if (!state) setFocus(StateName);
        else setFocus(escapeField);
    } else if (fieldName === CityName) {
        log(`City: street: ${street}, city: ${city}, state: ${state}, zip: ${zip}`);
        if (!state) setFocus(StateName);
        else if (!zip) setFocus(ZipCodeName);
        else if (!street) setFocus(StreetName);
        else setFocus(StateName);
    } else if (fieldName === StateName) {
        log(`State: street: ${street}, city: ${city}, state: ${state}, zip: ${zip}`);
        if (!zip) setFocus(ZipCodeName);
        else if (!street) setFocus(StreetName);
        else if (!city) setFocus(CityName);
        else setFocus(ZipCodeName);
    } else if (fieldName === ZipCodeName) {
        log(`Zip: street: ${street}, city: ${city}, state: ${state}, zip: ${zip}`);
        if (!zip && street && !city) setFocus(CityName);
        else if (!zip && street && city && !state) setFocus(StateName);
        else if (zip && !street) setFocus(StreetName);
        else if (zip && !city) setFocus(CityName);
        else if (zip && !state) setFocus(StateName);
        else setFocus(ZipPlusName);
    }
    // Should we setFocus to the escape field if setFocus is called on an invalid field?
}
