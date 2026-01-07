import { TextBox } from '../TextBox';
import { PostalCode } from './PostalCode';
import { Province } from './Province';
import { IInternationalSubFormProps } from './interfaces';

export const Form = <T, >(props: IInternationalSubFormProps<T>) => {
    // TODO: Refactor this to be a common id gen function.
    const idPrefix = props.isPhysicalAddress
        ? 'Physical'
        : '';

    const CareOfName = props.CareOfName ?? 'CareOf';
    const StreetName = props.StreetName ?? 'Street';
    const CityName = props.CityName ?? 'City';
    const StateName = props.StateName ?? 'State';
    const PostalCodeName = props.PostalCodeName ?? 'PostalCode';
    return (
        <>
            <TextBox
                name={CareOfName}
                id={`${CareOfName}`}
                label="Care Of"
            />
            <TextBox
                name={StreetName}
                id={`${StreetName}`}
                label="Street"
            />
            <TextBox
                name={CityName}
                id={`${CityName}`}
                label="City"
            />
            <Province
                name={StateName}
                id={`${StateName}`}  
                countryCode={props.countryCode}
            />
            <PostalCode
                name={PostalCodeName}
                id={`${PostalCodeName}`}
                handleReset={props.handleReset}
                idClearButton={idPrefix}
            />
        </>
    );
};
