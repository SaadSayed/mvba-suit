import { Meta, StoryObj } from '@storybook/react-vite';
import React from 'react';
import ComboBoxSearch from './ComboBoxSearch';
import { SearchButton as SearchSelectorButton } from './SearchSelectorButton';
import NavBarWrapper from '../NavBarWrapper';
import { SearchTypes } from './interfaces';

const meta: Meta<typeof ComboBoxSearch> = {
    title: 'Components/Menu/SearchBar/ComboBoxSearch',
    component: ComboBoxSearch
};
export default meta;
type Story = StoryObj<typeof ComboBoxSearch>;

export const Primary: Story = {
    render: () => {
        const [selections, setSelections] = React.useState<string[]>([]);
        const [searchType, setSearchType] = React.useState(SearchTypes.Sale);
        const searchTerms = ['anderson', 'baker', 'public'];

        return (
            <>
                <NavBarWrapper>
                    <ComboBoxSearch
                        handleUpdate={setSelections}
                        searchTerms={searchTerms}
                        searchType={searchType}
                        handleKeyboardSearch={() => {}}
                        selections={selections}
                        id="search-bar"
                    />
                    <SearchSelectorButton
                        searchType={searchType}
                        updateSearchType={setSearchType}
                        handleSearch={() => {}}
                    />
                </NavBarWrapper>
            </>
        );
    }
};
