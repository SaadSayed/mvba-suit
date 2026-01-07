import Debug from 'debug';
import { useEffect, useState } from 'react';
import { isNonEmptyString } from '../../../app/utilities/form/isNotEmptyString';
import { Address } from '../Address';
import {
    PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES,
    PhysicalAddressFormProps
} from '../Address/interface';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { Checkbox } from '@fluentui/react-components';
import { unionToString } from '../../../app/utilities/types/unionToString';
const log = Debug('components:ReactHookForm:PhysicalAddress');

export const PhysicalAddress = <T, >({
    formEscapeField,
    CareOfName = PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalCareOf,
    StreetName = PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalStreet,
    CityName = PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalCity,
    StateName = PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalState,
    ZipCodeName = PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalZipCode,
    ZipPlusName = PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalZipPlus,
    CountyName = PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalCounty,
    addCounty = true
}: PhysicalAddressFormProps<T>) => {
    const { methods } = useGlobalFormContext();
    const escape = formEscapeField? unionToString(formEscapeField): PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalZipPlus;
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    const typeGuard = (value: any): boolean =>
        value ? isNonEmptyString(value) : false;
    const hasPhysicalAddress =
        typeGuard(methods.getValues(StreetName)) ||
        typeGuard(methods.getValues(CityName)) ||
        typeGuard(methods.getValues(ZipCodeName)) ||
        typeGuard(methods.getValues(ZipPlusName));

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

        if (
            !formState.isDirty &&
            (careOfIsTouched ||
                streetIsTouched ||
                cityIsTouched ||
                stateIsTouched ||
                zipCodeIsTouched ||
                zipPlusIsTouched ||
                countyIsTouched)
        ) {
            log('Reset form');
            setVisibility(hasPhysicalAddress);
            setCheckVisility(false);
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
                            'Add physical address if different from mailing address.'
                        }
                    />
                
            )}
            <div className={`isVisible-${isVisible}`}>
                <Address
                    formEscapeField={escape}
                    isPhysicalAddress
                    CareOfName={CareOfName}
                    StreetName={StreetName}
                    CityName={CityName}
                    StateName={StateName}
                    ZipCodeName={ZipCodeName}
                    ZipPlusName={ZipPlusName}
                    CountyName={CountyName}
                    addCounty={addCounty}
                />
            </div>
        </>
    );
};
