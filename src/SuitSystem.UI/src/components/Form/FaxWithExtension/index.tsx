import { unionToString } from "../../../app/utilities/types/unionToString";
import { PhoneWithExtension } from "../PhoneWithExtension";
import { IPhoneProps } from "../PhoneWithExtension/interfaces";

export const FaxWithExtension = <T, >(props: IPhoneProps<T>) => {
    const extension = props.extensionName ? unionToString(props.extensionName) : 'FaxExtension';
    const name = props.name ? unionToString(props.name) : 'FaxNumber';
    return <PhoneWithExtension
        name={name}
        extensionName={extension}
        extensionLabel={props.extensionLabel ?? 'Ext'}
        id={props.id ?? 'Fax'}
        label={props.label ?? 'Fax'}
        placeholder={props.placeholder ?? ''}
        onBlur={props.onBlur}
        onKeyPress={props.onKeyPress}
        keyboardKey={props.keyboardKey}
        tabIndex={props.tabIndex}
        info={props.info}
    />
}