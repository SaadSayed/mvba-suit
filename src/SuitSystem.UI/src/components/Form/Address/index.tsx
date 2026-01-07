import { AddressForm } from './AddressForm';
import { AddressHeader } from './AddressHeader';
import { AddressComponentProps } from './interface';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { AddressView } from './AddressView';
import { unionToString } from '../../../app/utilities/types/unionToString';

export const Address = <T, >({
    formEscapeField,
    isMailAddress = false,
    isPropertyAddress = false,
    isPhysicalAddress = false,
    addressViewLabel = '',
    CareOfName = 'CareOf',
    StreetName = 'Street',
    CityName = 'City',
    StateName = 'State',
    ZipCodeName = 'ZipCode',
    ZipPlusName = 'ZipPlus',
    CountyName = 'County',
    addCounty = false,
    hasSecondaryAddressLine = false,
    name = ''
}: AddressComponentProps<T>) => {
    const { isView } = useGlobalFormContext();
    const escape = formEscapeField ? unionToString(formEscapeField) : undefined;
    return (
        <>
            <AddressHeader
                isMailAddress={isMailAddress}
                isPhysicalAddress={isPhysicalAddress}
                isPropertyAddress={isPropertyAddress}
            />
            {isView ? (
                <>
                    <AddressView
                        addressViewLabel={addressViewLabel}
                        CareOfName={CareOfName}
                        StreetName={StreetName}
                        CityName={CityName}
                        StateName={StateName}
                        ZipCodeName={ZipCodeName}
                        ZipPlusName={ZipPlusName}
                    />
                </>
            ) : (
                <AddressForm
                    formEscapeField={escape}
                    isPhysicalAddress={isPhysicalAddress}
                    CareOfName={`${name}${CareOfName}`}
                    StreetName={`${name}${StreetName}`}
                    CityName={`${name}${CityName}`}
                    StateName={`${name}${StateName}`}
                    ZipCodeName={`${name}${ZipCodeName}`}
                    ZipPlusName={`${name}${ZipPlusName}`}
                    CountyName={`${name}${CountyName}`}
                    addCounty={addCounty}
                    hasSecondaryAddressLine={hasSecondaryAddressLine}
                />
            )}
        </>
    );
};
