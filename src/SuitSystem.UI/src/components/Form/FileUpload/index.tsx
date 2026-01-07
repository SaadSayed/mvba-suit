import DropZone from 'react-dropzone';
import { Controller, useFormContext } from 'react-hook-form';
import { makeStyles, Text } from '@fluentui/react-components';
import DropZoneUI from './DropZoneUI';
import Wrapper from '../helpers/Wrapper';
import { SUPPORTED_FILE_TYPES } from './constants';

export interface IOwnProps {
    name: string;
}

const useStyles = makeStyles({
    info: {
       // width: '500px',
        zIndex: 1000,
    }
});

const FileTypeList = () => {
    return (
        <>
            {SUPPORTED_FILE_TYPES.map((fileType, index) => {
                return (
                    <>
                        <span key={fileType.ext}>.{fileType.ext} </span>
                        {(index + 1) % 6 === 0 && <br />}
                    </>
                );
            })}
        </>
    );
};

export const FileUpload = (props: IOwnProps) => {
    const { control } = useFormContext();
    const styles = useStyles();
    return (
        <>
            <Wrapper
                label="Upload File"
                name={props.name}
                info={
                    <div className={styles.info}>
                        <Text >
                            <b>Supported formats include</b><br /> <FileTypeList />
                        </Text>
                    </div>
                }
            >
                <Controller
                    name={props.name}
                    defaultValue={{}}
                    control={control}
                    render={({ field: { onChange, value, onBlur } }) => (
                        <>
                            <DropZone onDrop={onChange}>
                                {({ getRootProps, getInputProps }) => (
                                    <DropZoneUI
                                        values={value}
                                        onBlur={onBlur}
                                        getRootProps={getRootProps}
                                        getInputProps={getInputProps}
                                        name={props.name}
                                    />
                                )}
                            </DropZone>
                        </>
                    )}
                />
            </Wrapper>
        </>
    );
};
