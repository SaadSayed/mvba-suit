import { Meta, StoryObj } from '@storybook/react-vite';
import Debug from 'debug';
import React from 'react';
import ComboBoxSearch from './ComboBoxSearch';
import InputSearch from './InputSearch';
import { SearchTypes } from './interfaces';

const log = Debug('app:layout:menu:searchBar:InputSearch.stories');

const meta: Meta<typeof ComboBoxSearch> = {
    title: 'Components/Menu/SearchBar/InputComparision',
    component: ComboBoxSearch
};
export default meta;
type Story = StoryObj<typeof ComboBoxSearch>;

export const Primary: Story = {
    render: () => {
        const [searchTerms, setSearchTerms] = React.useState([]);
        const [searchTerm, setSearchTerm] = React.useState('');
        const [selections, setSelections] = React.useState<string[]>([]);

        const handleKeyboardSearch = (event: any) => {
            if (event.key === 'Enter') {
                log('handleKeyBoardSearch', searchTerms);
            }
        };

        const handleUpdate = (event: any) => {
            setSearchTerm(event.target.value);
        };

        return (
            <>
                <InputSearch
                    handleUpdate={handleUpdate}
                    searchTerm={searchTerm}
                    searchType={SearchTypes.Bankruptcy}
                    handleKeyboardSearch={handleKeyboardSearch}
                />
                <ComboBoxSearch
                    handleUpdate={setSelections}
                    searchTerms={searchTerms}
                    searchType={SearchTypes.Bankruptcy}
                    handleKeyboardSearch={handleKeyboardSearch}
                    selections={selections}
                    id="search-bar"
                />
            </>
        );
    }
};
