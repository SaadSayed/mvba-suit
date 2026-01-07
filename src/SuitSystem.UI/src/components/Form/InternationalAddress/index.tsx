import Debug from 'debug';
import { useEffect, useState } from 'react';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { AddressForm } from '../Address/AddressForm';
import { AddressHeader } from '../Address/AddressHeader';
import { Country } from '../Address/Country';
import { Form } from './Form';
import { InternationalAddressComponentProps } from './interfaces';

const log = Debug('components:ReactHookForm:InternationalAddress');

export const InternationalAddress = <T, >({
    formEscapeField,
    isMailAddress = false,
    isPhysicalAddress = false,
    isPropertyAddress = false,
    CareOfName = 'CareOf',
    StreetName = 'Street',
    CityName = 'City',
    StateName = 'State',
    ZipCodeName = 'ZipCode',
    ZipPlusName = 'ZipPlus',
    CountryName = 'Country',
    PostalCodeName = 'PostalCode',
    CountyName = 'County',
    addCounty = false,
}: InternationalAddressComponentProps<T>) => {
    const [countryCode, setCountryCode] = useState<string | undefined>(
        undefined
    );
    const [ isLoading, setIsLoading ] = useState(true);
    const { methods } = useGlobalFormContext();

    const handleReset = () => {
        const { setValue, clearErrors } = methods;
        setValue(CareOfName, '');
        setValue(StreetName, '');
        setValue(CityName, '');
        setValue(StateName, null);
        setValue(PostalCodeName, '');
        setValue(ZipCodeName, '');
        setValue(ZipPlusName, '');

        // clear errors
        clearErrors(StreetName);
        clearErrors(CityName);
        clearErrors(StateName);
        clearErrors(PostalCodeName);
        clearErrors(ZipCodeName);
        clearErrors(ZipPlusName);
        clearErrors(CountyName);
    }

    // Run only one time when the form loads.
    useEffect(() => {
        const { defaultValues } = methods.formState;
        if (defaultValues?.[CountryName]) {
            log("Set Default Values when form loads");
            setCountryCode(defaultValues?.[CountryName].value);
            setIsLoading(false);
        }
        else {
            setIsLoading(false);
        }
    }, []);

    // Reset the form when the country changes.
    useEffect(() => {
        log("countryCode changed: ", countryCode);
        if (!countryCode && !isLoading) {
            handleReset();
            methods.setValue(CountryName, null);
        }
    }, [countryCode, isLoading]);

    // Watch for changes to the country.
    const { watch } = methods;
    useEffect(() => {
        const subscription = watch((data) => {
            log('watch country: ', data?.[CountryName]);
            if (data?.[CountryName]) {
                log("Country Changed ", data?.[CountryName].label)
                setCountryCode(data?.[CountryName].value);
            } 
            else if (!data?.[CountryName]) {
                log("We don't have a country. Resetting countryCode to undefined");
                setCountryCode(undefined);         
            }
        });
        return () => {
            subscription.unsubscribe();
        };
    }, [watch]);

    if (isLoading) return <></>
    return (
        <>
            <AddressHeader 
                isMailAddress={isMailAddress}
                isPhysicalAddress={isPhysicalAddress}
                isPropertyAddress={isPropertyAddress}
            />
            <Country name={CountryName} id={CountryName} />
            {countryCode && countryCode === 'us' ? (
                <AddressForm
                    formEscapeField={formEscapeField}
                    isMailAddress={isMailAddress}
                    isPhysicalAddress={isPhysicalAddress}
                    isPropertyAddress={isPropertyAddress}
                    CareOfName={CareOfName}
                    StreetName={StreetName}
                    CityName={CityName}
                    CountyName={CountyName}
                    StateName={StateName}
                    ZipCodeName={ZipCodeName}
                    ZipPlusName={ZipPlusName}
                    addCounty={addCounty}
                />
            ) : (
                <Form
                    isMailAddress={isMailAddress}
                    isPhysicalAddress={isPhysicalAddress}
                    isPropertyAddress={isPropertyAddress}
                    CountryName={CountryName}
                    CareOfName={CareOfName}
                    StreetName={StreetName}
                    CityName={CityName}
                    StateName={StateName}
                    ZipCodeName={ZipCodeName}
                    ZipPlusName={ZipPlusName}
                    PostalCodeName={PostalCodeName}
                    countryCode={countryCode}
                    handleReset={handleReset}
                />
            )}
        </>
    );
};
