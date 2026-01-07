import { log } from 'debug';
import { useEffect, useState } from 'react';
import { IAddress } from '../../../app/interfaces/IAddress';
import { isNonEmptyString } from '../../../app/utilities/form/isNotEmptyString';
import { KeyboardKey } from '../../../app/utilities/keyPress/keyboardKey';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { TextBox } from '../TextBox';
import AddressSuggestion from './AddressSuggestion';
import { City } from './City';
import SecondaryAddressLine from './SecondaryAddressLine';
import { State } from './State';
import { Street } from './Street';
import { Zip } from './Zip';
import { AddressComponentProps } from './interface';
import { handleAddressUpdate } from './utils/handleAddressUpdate';
import { isReadyToAccumail } from './utils/isReadyToAccumail';
import { setFocus } from './utils/setFocus';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { FormWidth } from '../interfaces';
import { useStore } from '../../../app/stores/store';

export const AddressForm = <T,>({
    formEscapeField,
    isPhysicalAddress = false,
    CareOfName = 'CareOf',
    StreetName = 'Street',
    SecondaryAddressName = 'Secondary',
    CityName = 'City',
    StateName = 'State',
    ZipCodeName = 'ZipCode',
    ZipPlusName = 'ZipPlus',
    CountyName = 'County',
    addCounty = false,
    hasSecondaryAddressLine = false
}: AddressComponentProps<T>) => {
    const { layoutStore } = useStore();
    const [isFetching, setFetching] = useState(false);
    const [accumailJustFired, setAccumailJustFired] = useState(false);
    const [suggestedCity, setSuggestedCity] = useState<string | null>(null);
    const [suggestedStreet, setSuggestedStreet] = useState<string | null>(null);
    const [accumailAddress, setAccumailAddress] = useState<
        IAddress | undefined
    >(undefined);
    const [streetSinceAccumail, setStreetSinceAccumail] = useState<
        string | null
    >(null);
    const [citySinceAccumail, setCitySinceAccumail] = useState<string | null>(
        null
    );
    const escape = unionToString(formEscapeField);

    const { methods, defaultValues } = useGlobalFormContext();
    if (!methods)
        throw new Error('AddressForm must be used within a Form Context');

    useEffect(() => {
        const street = defaultValues?.[StreetName];
        const city = defaultValues?.[CityName];
        const state = defaultValues?.[StateName];
        const zipCode = defaultValues?.[ZipCodeName];

        // If the form has an adddress as it's default values
        // Then accumail has already run. Set the accumail address.
        if (street && city && state && zipCode && !accumailAddress) {
            setAccumailAddress({
                street,
                city,
                state,
                zipCode,
                zipPlus: defaultValues?.[ZipPlusName],
                singleLineAddress: '' // we don't need this.
            });
            setStreetSinceAccumail(street);
            setCitySinceAccumail(city);
        }
    }, [accumailAddress]);

    useEffect(() => {
        if (accumailJustFired && isFetching) {
            methods.setFocus(escape ?? ZipPlusName);

            // Escape if the form is filled. Otherwise choose the first non empty field.
        } else if (accumailJustFired && !isFetching) {
            const Street = methods.getValues(StreetName);
            const City = methods.getValues(CityName);
            const State = methods.getValues(StateName);
            const ZipCode = methods.getValues(ZipCodeName);

            if (
                isNonEmptyString(Street) &&
                isNonEmptyString(City) &&
                isNonEmptyString(State?.value) &&
                isNonEmptyString(ZipCode)
            ) {
                methods.setFocus(escape ?? ZipPlusName);
                setAccumailJustFired(false);
            } else {
                setFocus({
                    methods: methods,
                    fieldName: StreetName,
                    escapeField: escape || ZipPlusName,
                    StreetName,
                    CityName,
                    StateName,
                    ZipCodeName,
                    ZipPlusName
                });
                setAccumailJustFired(false);
            }
        }
        // NOTE: this fires only on a change. If the user ignores these fields we will not change the focus.
    }, [suggestedStreet, suggestedCity, accumailJustFired, isFetching]);

    const handleFocus = (name: string) => {
        log('handleFocus: ', name);
        setFocus({
            methods: methods,
            fieldName: name,
            escapeField: escape || ZipPlusName,
            StreetName,
            CityName,
            StateName,
            ZipCodeName,
            ZipPlusName
        });
    };

    const handleSuggestedCityUpdate = () => {
        log(' handleSuggestedCityUpdate: ');
        const City = methods.getValues(CityName);
        methods.setValue(CityName, suggestedCity ?? '', {
            shouldDirty: suggestedCity !== City
        });
        setCitySinceAccumail(suggestedCity);
        setSuggestedCity(null);
        if (!suggestedStreet) {
            handleFocus(CityName);
        }
    };

    const handleSuggestedStreetUpdate = () => {
        log('handleSuggestedStreetUpdate: ');
        const Street = methods.getValues(StreetName);
        methods.setValue(StreetName, suggestedStreet ?? '', {
            shouldDirty: suggestedStreet !== Street
        });
        setStreetSinceAccumail(suggestedStreet);
        setSuggestedStreet(null);
        if (!suggestedCity) {
            handleFocus(StreetName);
        }
    };

    const handleReset = () => {
        const { setValue, clearErrors } = methods;
        // reset the address fields.
        setValue(CareOfName, '', { shouldDirty: true });
        setValue(ZipCodeName, '', { shouldDirty: true });
        setValue(ZipPlusName, '', { shouldDirty: true });
        setValue(CityName, '', { shouldDirty: true });
        setValue(StateName, '', { shouldDirty: true });
        setValue(StreetName, '', { shouldDirty: true });
        setValue(CountyName, '', { shouldDirty: true });
        setValue(SecondaryAddressName, '', { shouldDirty: true });

        // clear errors if there are any.
        clearErrors(StreetName);
        clearErrors(CityName);
        clearErrors(StateName);
        clearErrors(ZipCodeName);
        clearErrors(ZipPlusName);
        clearErrors(CountyName);
        clearErrors(SecondaryAddressName);

        // reset the accumail state.
        setSuggestedStreet(null), { shouldDirty: true };
        setSuggestedCity(null), { shouldDirty: true };
        setStreetSinceAccumail(null), { shouldDirty: true };
        setCitySinceAccumail(null);
        setAccumailAddress(undefined);
        methods.setFocus(StreetName);
    };

    const handleCheckAddress = () => {
        setAccumailJustFired(true);
        handleAddressUpdate({
            methods: methods,
            setFetching,
            setSuggestedStreet,
            setSuggestedCity,
            setAccumailAddress,
            setCitySinceAccumail,
            setStreetSinceAccumail,
            StreetName,
            CountyName,
            CityName,
            StateName,
            ZipCodeName,
            ZipPlusName
        });
    };

    const handleTabEvent = (name: string) => {
        const { getValues } = methods;
        const Street = getValues(StreetName);
        const City = getValues(CityName);
        const State = getValues(StateName);
        const ZipCode = getValues(ZipCodeName);

        const isReady = isReadyToAccumail(
            { Street, City, State, ZipCode },
            accumailAddress,
            streetSinceAccumail,
            citySinceAccumail
        );
        log('handleTabEvent:isReady to Accumail', isReady);
        if (isReady) {
            setAccumailJustFired(true);
            handleCheckAddress();
            return;
        }
        handleFocus(name);
        setAccumailJustFired(false);
    };

 
    return (
        <>
            <TextBox
                name={CareOfName}
                label="Care Of"
                formWidth={layoutStore.fontSize === 'large' ? undefined : FormWidth.Medium}
                id={CareOfName}
            />
            <Street
                name={StreetName}
                id={StreetName}
                isFetching={isFetching}
                onKeyPress={handleTabEvent}
                keyboardKey={KeyboardKey.tab}
            />
            <AddressSuggestion
                handleUpdate={handleSuggestedStreetUpdate}
                suggestedAddress={suggestedStreet}
                id="AccumailedStreet"
                idPrefix={isPhysicalAddress ? 'Physical' : ''}
                isDirty={methods.formState.isDirty}
            />
            {hasSecondaryAddressLine && (
                <SecondaryAddressLine name={SecondaryAddressName} />
            )}
            <City
                name={CityName}
                id={CityName}
                isFetching={isFetching}
                onKeyPress={handleTabEvent}
                keyboardKey={KeyboardKey.tab}
            />
            <AddressSuggestion
                handleUpdate={handleSuggestedCityUpdate}
                suggestedAddress={suggestedCity}
                id="AccumailedCity"
                idPrefix={isPhysicalAddress ? 'Physical' : ''}
                isDirty={methods.formState.isDirty}
            />
            {addCounty && (
                <TextBox
                    name={CountyName}
                    label="County"
                    id={CountyName}
                    isDisabled={isFetching}
                    placeholder={isFetching ? 'Updating...' : ''}
                />
            )}
            <State
                name={StateName}
                id={StateName}
                isFetching={isFetching}
                onKeyPress={handleTabEvent}
                keyboardKey={KeyboardKey.tab}
            />
            <Zip
                name={ZipCodeName}
                id={ZipCodeName}
                nameZipPlus={ZipPlusName}
                idZipPlus={ZipPlusName}
                idClearButton={isPhysicalAddress ? 'Physical' : ''}
                onKeyPress={handleTabEvent}
                isFetching={isFetching}
                handleReset={handleReset}
                keyboardKey={KeyboardKey.tab}
            />

        </>
    );
};
