import React from 'react';
import PhoneInput from '../Phone/PhoneInput';
import ExtInput from '../TextBox/InputForm';
import { FormWidth } from '../interfaces';
import { PHONE_NAMES } from './constants';
import { IPhoneProps } from './interfaces';
import Wrapper from '../helpers/Wrapper';
import useFormContext from '../../../hooks/useFormContext';
import { Link, Text } from '@fluentui/react-components';
import { fixSpanLabelAlignment, useSpanStyles } from '../Span';
import { formatPhoneNumber } from '../../../app/utilities/phone/formatPhoneNumber';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { DisplayText } from '../../CasePanel';
import { ThemeContext } from '../../../contexts/themeContext';
import { useStore } from '../../../app/stores/store';

function getPhoneExtensionWidth(size: 'small' | 'medium' | 'large'): string {
    switch (size) {
        case 'small':
            return '50px';
        case 'large':
            return '80px';
        default:
            return '60px';
    }
}

export const PhoneWithExtension = <T,>(props: IPhoneProps<T>) => {
    const { layoutStore } = useStore();
    const extStyles: React.CSSProperties = {
        paddingTop: '5px',
        paddingRight: '5px',
        paddingLeft: '10px',
        textAlign: 'right',
        float: 'left'
    };
    const styles = useSpanStyles();
    const { methods, currentValues, isView } = useFormContext();
    const { verticalFormAlignment } = React.useContext(ThemeContext);
    const name = props.name ? unionToString(props.name) : PHONE_NAMES.name;
    const extId = props.id ? `${props.id}_ext` : `${name}_ext`;
    const label = props.label ?? PHONE_NAMES.label;
    const extensionName = props.extensionName
        ? unionToString(props.extensionName)
        : PHONE_NAMES.extensionName;
    const extensionLabel = props.extensionLabel ?? 'Ext';

    const PhoneNumber = currentValues[name];
    const Extension = currentValues[extensionName];

    const isError =
        typeof methods?.formState?.errors?.[`${extensionName}`] !== 'undefined';

    if (isView && verticalFormAlignment) {
        return (
            <>
                <DisplayText
                    label={label}
                    boldLabel
                    isForm
                    text={
                        <Link
                            className={styles.span}
                            href={`tel:${PhoneNumber}`}
                        >
                            {formatPhoneNumber(PhoneNumber)}
                            {Extension && ` ${extensionLabel} ${Extension}`}
                        </Link>
                    }
                />
            </>
        );
    }
    else if (isView && !verticalFormAlignment) {
        return (<>
           <Wrapper label={label} name={name} id={name} info={props.info}>
            <div style={{ paddingTop: fixSpanLabelAlignment(layoutStore.fontSize) }}>
                 <DisplayText
                    label={''}   
                    isForm 
                    text={
                        <Link
                            className={styles.span}
                            href={`tel:${PhoneNumber}`}    >
                            {formatPhoneNumber(PhoneNumber)}
                            {Extension && ` ${extensionLabel} ${Extension}`}
                        </Link>
                    }
                />
            </div>

           </Wrapper>
        </>)
    }

    const extensionWidth = getPhoneExtensionWidth(layoutStore.fontSize);
    return (
        <Wrapper label={label} name={isError ? extensionName : name} id={name} info={props.info}>
            <div
                style={{
                    display: 'flex',
                    flexDirection: 'row'
                }}
            >
                <div style={{ float: 'left' }}>
                    <PhoneInput
                        id={props.id ?? name}
                        formWidth={FormWidth.XSmall}
                        name={name}
                        label={label}
                    />
                </div>

                <>
                    <div style={extStyles} id={extId}>
                        {extensionLabel}
                    </div>
                    <div>
                        <ExtInput
                            formWidth={extensionWidth}
                            name={extensionName}
                            label={''}
                            id={extId}
                        />
                    </div>
                </>
            </div>
        </Wrapper>
    );
};
