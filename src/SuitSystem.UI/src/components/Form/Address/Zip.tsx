import { Button } from '@fluentui/react-components';
import { ClearButton } from './ClearButton';
import Input from '../TextBox/InputForm';
import {
    bundleIcon,
    Search12Filled,
    Search12Regular
} from '@fluentui/react-icons';
import { AddressProps } from './interface';
import Wrapper from '../helpers/Wrapper';
import useFormContext from '../../../hooks/useFormContext';
import { useStore } from '../../../app/stores/store';

export interface ZipProps extends AddressProps {
    handleReset: () => void;
    id?: string;
    name?: string;
    idZipPlus?: string;
    idClearButton: string;
    nameZipPlus?: string;
}

function getZipPlusWidth(size: 'small' | 'medium' | 'large'): string {
    switch (size) {
        case 'small':
            return '60px';
        case 'large':
            return '90px';
        default:
            return '70px';
    }
}

function getZipWidth(size: 'small' | 'medium' | 'large'): string {
    switch (size) {
        case 'small':
            return '70px';
        case 'large':
            return '100px';     
        default:
            return '80px';
    }
}


export const Zip = ({
    handleReset,
    onBlur,
    isFetching,
    onKeyPress,
    keyboardKey,
    idClearButton,
    id = 'ZipCode',
    name = 'ZipCode',
    idZipPlus = 'ZipPlus',
    nameZipPlus = 'ZipPlus',
}: ZipProps) => {
    const { layoutStore } = useStore();
    const Icon = bundleIcon(Search12Filled, Search12Regular);
    const { methods,  } = useFormContext();

    const handleOpenUSPS = () => {
        window.open('https://tools.usps.com/zip-code-lookup.htm?byaddress', '_blank');
    }

    const isError =
    typeof methods?.formState?.errors?.[`${nameZipPlus}`] !== 'undefined';
    const zipPlusWidth = getZipPlusWidth(layoutStore.fontSize);
    const zipWidth = getZipWidth(layoutStore.fontSize);
    return (
        <>
            <Wrapper label={'Zip'} name={isError ? nameZipPlus : name} id={name} >
                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'row'
                    }}
                >
                    <div style={{ float: 'left' }}>
                        <Input
                            id={id}
                            name={name}
                            label={'Zip'}
                            formWidth={zipWidth}
                            onKeyPress={onKeyPress}
                            keyboardKey={keyboardKey}
                            onBlur={onBlur}
                            isDisabled={isFetching}
                            placeholder={isFetching ? 'Updating...' : ''}
                        />
                    </div>
                    <div style={{ float: 'left', marginLeft: '4px' }}>
                        <Input
                            label="ZipPlus"
                            id={idZipPlus}
                            name={nameZipPlus}
                            formWidth={zipPlusWidth}
                            isDisabled={isFetching}
                            placeholder={isFetching ? 'Updating...' : ''}
                        />
                    </div>
                    <div
                        style={{
                            float: 'left',
                            marginLeft: '4px',
                            marginTop: '5px'
                        }}
                    >
                        <ClearButton
                            handleReset={handleReset}
                            idPrefix={idClearButton}
                        />
                    </div>
                    <div style={{ float: 'left', marginTop: '5px' }}>
                        <Button
                            size="small"
                            appearance="subtle"
                            onClick={handleOpenUSPS}
                            // href doesn't work with Button component
                            //href="https://tools.usps.com/zip-code-lookup.htm?byaddress"
                            target="_blank"
                            tabIndex={-1}
                            icon={<Icon />}
                        >
                            USPS
                        </Button>
                    </div>
                </div>
            </Wrapper>
        </>
    );
};
