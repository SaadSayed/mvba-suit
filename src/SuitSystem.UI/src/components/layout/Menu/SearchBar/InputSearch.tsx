import React from 'react';
import { SearchTypes } from './interfaces';
import { convertSearchTypeToPlaceholder } from './utils';
import { Input } from '@fluentui/react-components';

interface InputSearchProps {
    searchType: SearchTypes;
    searchTerm: string;
    handleUpdate: (event: React.ChangeEvent<HTMLInputElement>) => void;
    handleKeyboardSearch: (
        event: React.KeyboardEvent<HTMLInputElement>
    ) => void;
}

const InputSearch = ({
    searchType,
    searchTerm,
    handleUpdate,
    handleKeyboardSearch
}: InputSearchProps) => {

    const placeholder = convertSearchTypeToPlaceholder(searchType);
    return (
        <>
            <Input
                placeholder={placeholder}
                value={searchTerm}
                onChange={handleUpdate}
                onKeyDown={handleKeyboardSearch}
                style={{
                    width:'204px'
                }}
            />
        </>
    );
};
export default InputSearch;
