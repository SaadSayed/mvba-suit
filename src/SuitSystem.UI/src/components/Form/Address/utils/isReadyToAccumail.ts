import { isNonEmptyString } from '../../../../app/utilities/form/isNotEmptyString';
import { IListOption } from '../../../../app/interfaces/IListOption';
import { IAddress } from '../../../../app/interfaces/IAddress';
import Debug from 'debug';
const log = Debug("components:ReactHookForm:Address:utils:isReadyToAccumail")

interface formAddress {
    Street: string;
    City: string;
    State: IListOption | null;
    ZipCode: string;
}

/**
 * Conditions for updating the address:
 * 1) Street and Zip are not empty and do not match accumail values.
 * 2) Street and (City  State) are not empty and do not match accumail values.
 */
export function isReadyToAccumail(
    address: formAddress,
    accumailAddress: IAddress | undefined,
    streetSinceAccumail: string | null,
    citySinceAccumail: string | null
): boolean {
    const { Street, City, State, ZipCode } = address;

    const canStreet = isNonEmptyString(Street); 
    const canCity = isNonEmptyString(City);
    const canState = isNonEmptyString(State); 
    const canZip = isNonEmptyString(ZipCode)

    log("isAccumailAddress", isNonEmptyString(accumailAddress?.street))
    log("accumailAddress", accumailAddress);
    
    if (accumailAddress) {

        const isStreetNotEqual = canStreet && streetSinceAccumail ? Street !== accumailAddress.street : false;
        const isCityNotEqual = canCity && citySinceAccumail ? City !== accumailAddress.city : false;
        const isStateNotEqual =  canState ?  State !== accumailAddress?.state?.value : false;
        const isZipNotEqual = canZip ? ZipCode !== accumailAddress?.zipCode : false;
        const isDifferent = isStreetNotEqual || isZipNotEqual || isCityNotEqual || isStateNotEqual
        
        log("isStreetNotEqual", isStreetNotEqual);
        log("isCityNotEqual", isCityNotEqual);
        log("isStateNotEqual", isStateNotEqual);
        log("isZipNotEqual", isZipNotEqual);
   
        log('isDifferent', isDifferent);
        return isDifferent && ((canStreet && canZip) || (canStreet && canCity && canState));

    } else {
        // TODO: Remove these logs once QA is complete.
        log("canStreet", canStreet);
        log("canCity", canCity);
        log("canState", canState);
        return (canStreet && canZip) || (canStreet && canCity && canState);
    }
}
