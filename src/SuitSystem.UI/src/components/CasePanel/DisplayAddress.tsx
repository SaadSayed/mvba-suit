import { IAddress } from '../../app/interfaces/IAddress';
import {
    printState,
    printZipCode
} from '../../app/utilities/address/formatAddressAsString';
import { DisplayText } from './DisplayText';

export const DisplayAddress = ({
    address,
    printSingleLine = false
}: {
    address?: IAddress;
    printSingleLine?: boolean;
}) => {

    if (!address) return <></>;

    if (printSingleLine) {
        return <DisplayText text={address.singleLineAddress} />;
    }
    const CareOf = () =>
        address.careOf ? <DisplayText text={address.careOf} /> : <></>;
    const Street = () =>
        address.street ? (
            <>
                <DisplayText text={address.street} />
            </>
        ) : (
            <></>
        );
    const CityState = () => {
        const city = address.city ? `${address.city}, ` : '';
        const state = `${printState(address.state)} ${printZipCode(
            address.zipCode,
            address.zipPlus
        )}`;
        return <DisplayText text={`${city}${state}`} />;
    };

    return (
        <>
            <CareOf />
            <Street />
            <CityState />
        </>
    );
};
