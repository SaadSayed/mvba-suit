import React from 'react';
import {
    DefaultExtensionType,
    defaultStyles,
    FileIcon as FI
} from 'react-file-icon';

export interface IOwnProps {
    extension: string;
    width?: string;
}

export const FileIcon = ({ extension, width = '30px' }: IOwnProps) => {
    // Get the default styles for the correct file type.
    const property: keyof typeof defaultStyles =
        extension as DefaultExtensionType;
    const styles = defaultStyles[property];
    return (
        <span className="file-icon" style={{ width }}>
            <FI extension={extension} {...styles} />
        </span>
    );
};
