import React, { useEffect, useState } from 'react';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { SearchTypes } from './interfaces';
import InputSearch from './InputSearch';
import ComboBoxSearch from './ComboBoxSearch';
import SearchSelectorButton from './SearchSelectorButton';
import { makeStyles } from '@fluentui/react-components';
import { isUndefinedOrNullOrEmpty } from '../../../../app/utilities/utils';
import { BASEURL } from '../../../../app/utilities/constants';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useNavigate } from "react-router-dom";

const useStyles = makeStyles({
    search: {
        marginTop: '1px'
    }
});

function isDisabled(
    searchType: SearchTypes,
    searchTerm: string,
    selections: string[]
) {
    if (
        searchType === SearchTypes.Suit ||
        searchType === SearchTypes.Bankruptcy
    ) {
        return isUndefinedOrNullOrEmpty(searchTerm);
    } else if (
        searchType === SearchTypes.Sale ||
        searchType === SearchTypes.Setting
    ) {
        return selections.length === 0;
    }
    return false;
}

const SearchBar = () => {
    const [searchType, setSearchType] = useState(SearchTypes.Suit);
    const [searchTerm, setSearchTerm] = useState<string>('');
    const [searchTerms, setSearchTerms] = useState<string[]>([]);
    const [selections, setSelections] = useState<string[]>([]);
    const styles = useStyles();

    // TODO: Move Local storage control to Mobx store
    const defaultSearchKey = 'defaultSearch';

    const { systemStore } = useStore();
    const { searchStore } = useBankruptcyCaseStore(); 
    const navigate = useNavigate();

    const { saleSearchHelpList, settingSearchHelpList } = systemStore;

    // Does this need to be a useEffect?
    useEffect(() => {
        const searchKey = localStorage.getItem(defaultSearchKey);

        if (!searchKey) {
            localStorage.setItem(defaultSearchKey, searchType);
        } else {
            setSearchType(searchKey as SearchTypes);

            if (searchKey === SearchTypes.Setting) {
                setSearchTerms(settingSearchHelpList);
            }
            if (searchKey === SearchTypes.Sale) {
                setSearchTerms(saleSearchHelpList);
            }
        }
    }, [defaultSearchKey]);

    const handleSearch = () => {
        // These are Angular routes. Add '#' to the url.
        let url = `${BASEURL()}#`;
        const disabled = isDisabled(searchType, searchTerm, selections);
        if (disabled) {
            return;
        } else if (searchType === SearchTypes.Bankruptcy) {
            searchStore.setSearchTerm(searchTerm);
            setSearchTerm('');
            navigate('/bankruptcy/search');
            return;
        } 
        // These searches thunk over the old Angular iMPACT app.
        else if (searchType === SearchTypes.Setting) {
            url = `${url}/settings/${selections.map((s) => s.replace(/ /g, '_')).join(',')}`;
        } else if (searchType === SearchTypes.Sale) {
            url = `${url}/sales/${selections.map((s) => s.replace(/ /g, '_')).join(',')}`;
        } else {
            url = `${url}/caseSearch/${searchTerm}`;
        }
        window.location.assign(url);
    };

    const handleKeyboardSearch = (e: React.KeyboardEvent<HTMLInputElement>) => {
        if (e.key === 'Enter') {
            handleSearch();
        }
    };

    const onUpdate = (e: React.ChangeEvent<HTMLInputElement>) => {
        setSearchTerm(e.target.value);
    };

    const updateSearchType = (searchType: SearchTypes) => {
        setSearchType(searchType);
        localStorage.setItem(defaultSearchKey, searchType);
        if (searchType === SearchTypes.Sale) {
            setSearchTerms(saleSearchHelpList);
        }
        if (searchType === SearchTypes.Setting) {
            setSearchTerms(settingSearchHelpList);
        }
    };

    return (
        <div className={styles.search}>
            {(searchType === SearchTypes.Suit ||
                searchType === SearchTypes.Bankruptcy) && (
                <>
                    <InputSearch
                        searchType={searchType}
                        searchTerm={searchTerm}
                        handleKeyboardSearch={handleKeyboardSearch}
                        handleUpdate={onUpdate}
                    />
                </>
            )}
            {(searchType === SearchTypes.Sale ||
                searchType === SearchTypes.Setting) && (
                <>
                    <ComboBoxSearch
                        id="search_menu_box"
                        handleUpdate={setSelections}
                        searchTerms={searchTerms}
                        searchType={searchType}
                        selections={selections}
                        handleKeyboardSearch={handleKeyboardSearch}
                    />
                </>
            )}

            <SearchSelectorButton
                searchType={searchType}
                handleSearch={handleSearch}
                updateSearchType={updateSearchType}
            />
        </div>
    );
};
export default observer(SearchBar);
