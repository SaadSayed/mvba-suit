import { UseFormReturn } from 'react-hook-form';
import { addressLookup } from '../../../../app/api/address/addressLookup';
import { IAddress } from '../../../../app/interfaces/IAddress';
import { TEST } from '../tests/constants';
import Debug from 'debug';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';
import { isNonEmptyString } from '../../../../app/utilities/form/isNotEmptyString';
import { set } from 'date-fns';
const log = Debug('ReactHookForm:Address:handleAddressUpdate');

export interface IAddressUpdate {
    methods: UseFormReturn;
    setFetching: (isFetching: boolean) => void;
    setSuggestedStreet: (suggestion: string | null) => void;
    setSuggestedCity: (suggestion: string | null) => void;
    setAccumailAddress: (address: IAddress) => void;
    setStreetSinceAccumail: (street: string | null) => void;
    setCitySinceAccumail: (city: string | null) => void;
    StreetName: string;
    CityName: string;
    StateName: string;
    ZipCodeName: string;
    ZipPlusName: string;
    CountyName: string;
}

export async function handleAddressUpdate({
    methods,
    setFetching,
    setSuggestedCity,
    setSuggestedStreet,
    setAccumailAddress,
    setStreetSinceAccumail,
    setCitySinceAccumail,
    StreetName = 'Street',
    CountyName = 'County',
    CityName = 'City',
    StateName = 'State',
    ZipCodeName = 'ZipCode',
    ZipPlusName = 'ZipPlus'
}: IAddressUpdate) {
    const { getValues, setValue } = methods;
    setFetching(true);
    // Store form values incase fetch comes up null.

    const street = getValues(StreetName);
    const county = getValues(CountyName);
    const zip = getValues(ZipCodeName);
    const city = getValues(CityName);
    const state: string | null = getValues(StateName);
    const zipPlus = getValues(ZipPlusName);

    // clear the form for fetching. The form will also disable
    setValue(StreetName, '');
    setValue(CountyName, '');
    setValue(CityName, '');
    setValue(StateName, '');
    setValue(ZipPlusName, '');
    setValue(ZipCodeName, '');

    const updatedAddress = await addressLookup({
        Street: street,
        City: city,
        StateKey: state ?? '',
        ZipCode: zip,
        ZipPlus: zipPlus
    });
    log('updatedAddress:', updatedAddress);
    setAccumailAddress(updatedAddress);
    setStreetSinceAccumail(street);
    setCitySinceAccumail(city);

    // Figure out which fields need to be dirty
    const shouldDirtyState = isNonEmptyString(updatedAddress.state?.value) && updatedAddress.state?.value !== state;
    const shouldDirtyZipPlus = isNonEmptyString(updatedAddress.zipPlus) && updatedAddress.zipPlus !== zipPlus;

    // Update the form values with fetch results or reset the previous values if fetch result is null..
    if (street === '' && isNonEmptyString(updatedAddress.street)) {
        setValue(StreetName, updatedAddress.street ?? '', {
            shouldDirty: updatedAddress.street !== ''
        });
    } else {
        setValue(StreetName, street); // repopulate street and display suggested address
        setSuggestedStreet(
            updatedAddress.street && updatedAddress.street !== street
                ? updatedAddress.street
                : null
        );
    }

    // Update City
    if (city === '' && isNonEmptyString(updatedAddress.city)) {
        setValue(CityName, updatedAddress.city ?? '', {
            shouldDirty: true
        });
    } else {
        setValue(CityName, city, { shouldDirty: updatedAddress.city !== '' }); // repopulate city and display suggested address
        setSuggestedCity(
            updatedAddress.city && updatedAddress.city !== city
                ? updatedAddress.city
                : null
        );
    }
    // Update State
    if (isNonEmptyString(updatedAddress.state?.value)) {
        setValue(StateName, updatedAddress.state?.value ?? '', {
            shouldDirty: shouldDirtyState
        });
    } else {
        setValue(StateName, state, {
            shouldDirty: shouldDirtyState
        });
    }

    // Update County
    if (isNonEmptyString(updatedAddress.county)) {
        setValue(CountyName, updatedAddress.county ?? '', {
            shouldDirty: updatedAddress.county !== county
        });
    } else {
        setValue(CountyName, county, {
            shouldDirty: updatedAddress.county !== county
        });
    }

     // Update ZipCode 
     if (isNonEmptyString(updatedAddress.zipCode)) {
        setValue(ZipCodeName, updatedAddress.zipCode ?? '', {
            shouldDirty: updatedAddress.zipCode !== zip
        });
    } else {
        setValue(ZipCodeName, zip, {
            shouldDirty: updatedAddress.zipCode !== zip && updatedAddress.zipCode !== ''
        });
    }
    // Update ZipPlus
    if (isNonEmptyString(updatedAddress.zipPlus)) {
        setValue(ZipPlusName, updatedAddress.zipPlus ?? '', {
            shouldDirty: shouldDirtyZipPlus
        });
    } else {
       setValue(ZipPlusName, zipPlus, {
            shouldDirty: updatedAddress.zipPlus !== zipPlus && updatedAddress.zipPlus !== ''
        });
    }
    setFetching(false);
}
