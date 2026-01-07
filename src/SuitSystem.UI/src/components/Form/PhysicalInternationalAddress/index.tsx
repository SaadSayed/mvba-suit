import Debug from 'debug';
import { useEffect, useState } from 'react';
import { isNonEmptyString } from '../../../app/utilities/form/isNotEmptyString';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { InternationalAddress } from '../InternationalAddress';
import { PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES } from './constants';
import { IInternationalPhysicalAddressComponentProps } from './interfaces';
import { Checkbox } from '@fluentui/react-components';
import { unionToString } from '../../../app/utilities/types/unionToString';

const log = Debug('components:ReactHookForm:PhysicalInternationalAddress');

export const PhysicalInternationalAddress = <T,>({
    formEscapeField,
    CountryName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCountry,
    CareOfName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCareOf,
    StreetName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalStreet,
    CityName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCity,
    StateName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalState,
    ZipCodeName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalZipCode,
    ZipPlusName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalZipPlus,
    PostalCodeName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalPostalCode,
    CountyName = PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalCounty,
    addCounty = true
}: IInternationalPhysicalAddressComponentProps<T>) => {
    const { methods } = useGlobalFormContext();
    const escape = formEscapeField ? unionToString(formEscapeField) : PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES.PhysicalZipPlus;

    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    const typeGuard = (value: any): string =>
        isNonEmptyString(value) ? value : '';
    const hasPhysicalAddress =
        typeGuard(methods.getValues(StreetName)).length > 0 ||
        typeGuard(methods.getValues(CityName)).length > 0 ||
        typeGuard(methods.getValues(ZipCodeName)).length > 0 ||
        typeGuard(methods.getValues(ZipPlusName)).length > 0;

    const [isVisible, setVisibility] = useState(hasPhysicalAddress);
    const [showCheck, setCheckVisility] = useState(true);

    useEffect(() => {
        if (hasPhysicalAddress) {
            setCheckVisility(false);
        }
    }, []);
    useEffect(() => {
        log('useEffect: ', methods.formState.isDirty);
        const { formState, getFieldState } = methods;
        const careOfIsTouched = getFieldState(CareOfName)?.isTouched;
        const streetIsTouched = getFieldState(StreetName)?.isTouched;
        const cityIsTouched = getFieldState(CityName)?.isTouched;
        const stateIsTouched = getFieldState(StateName)?.isTouched;
        const zipCodeIsTouched = getFieldState(ZipCodeName)?.isTouched;
        const zipPlusIsTouched = getFieldState(ZipPlusName)?.isTouched;
        const countyIsTouched = getFieldState(CountyName)?.isTouched;
        const postalCodeIsTouched = getFieldState(PostalCodeName)?.isTouched;

        if (
            !formState.isDirty &&
            (careOfIsTouched ||
                streetIsTouched ||
                cityIsTouched ||
                stateIsTouched ||
                zipCodeIsTouched ||
                zipPlusIsTouched ||
                countyIsTouched ||
                postalCodeIsTouched)
        ) {
            log('Reset form');
            setVisibility(hasPhysicalAddress);
        }
    }, [methods.formState.isDirty]);

    return (
        <>
            {showCheck && (
                <Checkbox
                    name="HasPhysicalAddress"
                    onChange={() => setVisibility(!isVisible)}
                    checked={isVisible}
                    label={
                        ' Add physical address if different from mailing address.'
                    }
                />
            )}
            <div className={`isVisible-${isVisible}`}>
                <InternationalAddress
                    formEscapeField={escape}
                    isPhysicalAddress
                    CountryName={CountryName}
                    CareOfName={CareOfName}
                    StreetName={StreetName}
                    CityName={CityName}
                    StateName={StateName}
                    ZipCodeName={ZipCodeName}
                    ZipPlusName={ZipPlusName}
                    PostalCodeName={PostalCodeName}
                    CountyName={CountyName}
                    addCounty={addCounty}
                />
            </div>
        </>
    );
};
