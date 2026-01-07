import { getFileExtension } from './utils';
import {FileIcon as Icon} from '../../icons';

export interface IOwnProps {
    file: File;
}

const FileIcon = (props: IOwnProps) => {
    // Get the file extension
    const ext = getFileExtension(props.file);
    return <Icon extension={ext} />;
};
export default FileIcon;
