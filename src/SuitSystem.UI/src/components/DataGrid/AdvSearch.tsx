import React, { useEffect, useState } from 'react';
import { CSSProperties } from 'react';
import { Button, Input, Textarea } from '@fluentui/react-components';
import { SearchIcon } from '../icons';
import { calculateRows } from '../Form/TextArea/Form';
import { FormWidth } from '../Form/interfaces';
import { useStore } from '../../app/stores/store';

interface ISearchBoxProps {
    onClick: (search: string) => void;
    defaultSearchTerm?: string;
    useLargeSearchBox?: boolean;
    placeholder?: string;
    float?: Exclude<CSSProperties['float'], undefined>;
    id?: string;
    isLoading?: boolean;
}

const AdvSearch = ({
    id,
    onClick,
    defaultSearchTerm,
    placeholder,
    useLargeSearchBox = false,
    float = 'left'
}: ISearchBoxProps) => {
    const { layoutStore } = useStore();
    const [searchTerm, setSearchTerm] = useState('');

    useEffect(() => {
        setSearchTerm(defaultSearchTerm ?? '');
    }, [defaultSearchTerm]);

    const handleChange = (
        event: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
    ) => {
        const value = event.currentTarget.value;
        setSearchTerm(value);
    };

    const handleClick = (event: React.MouseEvent<HTMLButtonElement>) => {
        event.preventDefault();
        onClick(searchTerm);
    };

    if (useLargeSearchBox) {
        const WIDTH = 600;
        const rows = calculateRows(searchTerm, WIDTH);
        return (
            <>
                <div style={{ float, marginLeft: '8px' }}>
                    <Textarea
                        name="Search"
                        id={id ? id : 'listSearch'}
                        size={layoutStore.fontSize}
                        resize="both"
                        rows={rows}
                        aria-label={placeholder ? `${placeholder}` : 'Search'}
                        placeholder={
                            placeholder ? `${placeholder}` : 'Search ...'
                        }
                        value={searchTerm}
                        
                        onChange={handleChange}
                        style={{ width: `${WIDTH}px` }}
                        className="search-menu-box"
                    />
                    <Button
                        icon={<SearchIcon />}
                        style={
                            useLargeSearchBox
                                ? {
                                      marginTop: '4px',
                                      marginLeft: '8px'
                                  }
                                : {}
                        }
                        appearance={'subtle'}
                        onClick={handleClick}
                    ></Button>
                </div>
            </>
        );
    }

    return (
        <>
            <span style={{ float, marginLeft: '8px' }}>
                <Input
                    name="Search"
                    id={id ? id : 'listSearch'}
                    type="text"
                    aria-label={placeholder ? `${placeholder}` : 'Search'}
                    placeholder={placeholder ? `${placeholder}` : 'Search ...'}
                    value={searchTerm}
                    onChange={handleChange}
                    style={{
                        width: FormWidth.Medium,
                    }}
                    onKeyDown={(e) => {
                        if (e.key === 'Enter') {
                            onClick(searchTerm);
                        }
                    }}
                    className="search-menu-box"
                />
                <Button
                    icon={<SearchIcon />}
                    appearance="subtle"
                    onClick={handleClick}
                />
            </span>
        </>
    );
};
export default AdvSearch;
