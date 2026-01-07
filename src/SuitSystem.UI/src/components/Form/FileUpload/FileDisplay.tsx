import { filesize } from 'filesize';
import React from 'react';

import FileIcon from './FileIcon';
import { Caption1, makeStyles } from '@fluentui/react-components';

interface IFileDisplayProps {
    file: File;
    children?: React.ReactNode;
}
export const useFileStyles = makeStyles({
    fileIcon: {
        display: 'flex',
        fontSize: '1.5rem'
    },
    container: {
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center'
    },
    fileName: {
       fontWeight: 'bold'
    }
});

const FileDisplay = (props: IFileDisplayProps) => {
    const styles = useFileStyles();
    return (
        <>
         <div className={styles.container}>
            {props.children}
         </div>
            <div className={styles.container}>
                <div className={styles.fileIcon}>
                    <FileIcon file={props.file} />
                
                </div>
            </div>

            <div className={styles.container}>
                <Caption1
                    className={styles.fileName}
                >{props.file.name} </Caption1>
            </div>
            <div className={styles.container}>
                <Caption1>{`${filesize(props.file.size)}`}</Caption1>
            </div>
        </>
    );
};
export default FileDisplay;
