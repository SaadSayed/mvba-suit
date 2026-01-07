import { Meta, StoryObj } from '@storybook/react-vite';
import Debug from 'debug';
import React from 'react';
import NavBarWrapper from '../NavBarWrapper';
import InputSearch from './InputSearch';
import { SearchTypes } from './interfaces';
import { SearchButton as SearchSelectorButton } from './SearchSelectorButton';

const log = Debug('app:layout:menu:searchBar:InputSearch.stories');

const meta: Meta<typeof InputSearch> = {
    title: 'Components/Menu/SearchBar/InputSearch',
    component: InputSearch
};
export default meta;
type Story = StoryObj<typeof InputSearch>;

export const Primary: Story = {
    render: () => {
        const [searchTerm, setSearchTerm] = React.useState('');
        const [searchType, setSearchType] = React.useState(
            SearchTypes.Bankruptcy
        );

        const handleUpdate = (event: any) => {
            setSearchTerm(event.target.value);
        };

        const handleKeyboardSearch = (event: any) => {
            if (event.key === 'Enter') {
                log('handleKeyBoardSearch', searchTerm);
            }
        };

        return (
            <>
                <NavBarWrapper>
                    <InputSearch
                        handleUpdate={handleUpdate}
                        searchTerm={searchTerm}
                        searchType={searchType}
                        handleKeyboardSearch={handleKeyboardSearch}
                    />
                    <SearchSelectorButton
                        searchType={searchType}
                        updateSearchType={setSearchType}
                        handleSearch={() => log('handleSearch', searchTerm)}
                    />
                </NavBarWrapper>
            </>
        );
    }
};
