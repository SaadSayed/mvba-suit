import { Subtitle2 } from '@fluentui/react-components';

import { IFile } from '../../../../app/interfaces/IFile';
import { FileIcon } from '../../../../components/icons';
export interface IFileHeaderProps {
    file: IFile;
}

const FileHeader = ({ file }: IFileHeaderProps) => {
    return (
        <>
            <Subtitle2>{file?.name}</Subtitle2>
            {file && <FileIcon extension={file?.extension} />}
        </>
    );
};
export default FileHeader;
