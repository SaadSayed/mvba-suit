import { IListOption } from '../../app/interfaces/IListOption';
import { KeyboardKey } from '../../app/utilities/keyPress/keyboardKey';

/**
 * FormWidth: Adds static width the form input. 
 */
export enum FormWidth {
    XXSmall = '150px',
    XSmall = '200px',
    Small = '300px',
    Medium = '400px',
    Modal= "525px",
    Large = '650px',
    XLarge = '700px',
    XXLarge = '800px',
    Phone = '140px',
    Ext = '60px',
    Zip = '70px'
}

export interface IRHFBaseProps<T> {
    label: string;
    name: T;
}

export interface IRHFConfigProps {
    viewLabel?: string;
    formWidth?: FormWidth | string;
    placeholder?: string;
    isDisabled?: boolean;
    setIsDisabled?: (isDisabled: boolean) => void;
    tabIndex?: number;
    onKeyPress?: (name: string) => void;
    keyboardKey?: KeyboardKey;
    onBlur?: () => void;
    id?: string;
    info?: React.ReactElement;
    isViewOnly?: boolean;
    forceHorizontal?: boolean;
}

export interface IRHFComponentProps<T> extends IRHFBaseProps<T>, IRHFConfigProps {}

// Common Form Props
export interface IBaseAddressForm {
    CareOf: string;
    Street: string;
    City: string;
    State: IListOption | null;
}
export interface IBasePhysicalAddressForm {
    PhysicalCareOf: string;
    PhysicalStreet: string;
    PhysicalCity: string;
    PhysicalState: IListOption | null;
}

export interface IAddressForm  extends IBaseAddressForm{
    ZipCode?: string;
    ZipPlus?: string;
    PostalCode?: string;
    County?: string; // IListOption | null;
    Country?: IListOption | null;
}
export interface IPhysicalAddressForm extends IBasePhysicalAddressForm {
    PhysicalZipCode?: string;
    PhysicalZipPlus?: string;
    PhysicalPostalCode?: string;
    PhysicalCounty?: string; // IListOption | null;
    PhysicalCountry?: IListOption | null;
}

export interface IEmailForm {
    Email: string;
}