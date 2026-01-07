import React from 'react';
import { SearchTypes } from './interfaces';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import {
    Menu,
    MenuButtonProps,
    MenuItemRadio,
    MenuList,
    MenuPopover,
    MenuProps,
    MenuTrigger,
    SplitButton,
    Tooltip,
} from '@fluentui/react-components';
import { SearchRegular } from '@fluentui/react-icons';


interface SearchSelectorButtonProps {
    searchType: SearchTypes;
    updateSearchType: (searchType: SearchTypes) => void;
    handleSearch: () => void;
}

interface ButtonProps extends SearchSelectorButtonProps {
}

export const SearchButton = ({
    searchType,
    updateSearchType,
    handleSearch,
 
}: ButtonProps) => {
    const [primaryActionButtonRef, setPrimaryActionButtonRef] = React.useState<
        HTMLButtonElement | HTMLAnchorElement | null
    >(null);
    const [checkedValues, setCheckedValues] = React.useState<
        Record<string, string[]>
    >({ searchType: [searchType] });

    const onChange: MenuProps['onCheckedValueChange'] = (
        e,
        { name, checkedItems }
    ) => {
        setCheckedValues((s) => ({ ...s, [name]: checkedItems }));
    };

    const searchDefault = searchType.toString();
    const defaultValues: Record<string, string[]> = {
        searchType: [searchDefault]
    };
    return (
        <>
            <Menu
                positioning="below-end"
                defaultCheckedValues={defaultValues}
                checkedValues={checkedValues}
                onCheckedValueChange={onChange}
            >
                <MenuTrigger disableButtonEnhancement>
                    {(triggerProps: MenuButtonProps) => (
                        <Tooltip
                            content="Search type"
                            positioning={{ target: primaryActionButtonRef }}
                            relationship="inaccessible"
                        >
                            <SplitButton
                                menuButton={triggerProps}
                                primaryActionButton={{
                                    ref: setPrimaryActionButtonRef,
                                    'aria-label': 'search icon button',
                                }}
                                onClick={handleSearch}
                                shape="square"
                                appearance='subtle'
                                icon={<SearchRegular />}
                                size="medium"
                                
                            />
                        </Tooltip>
                    )}
                </MenuTrigger>
                <MenuPopover>
                    <MenuList>
                        <MenuItemRadio
                            onClick={() => updateSearchType(SearchTypes.Suit)}
                            name="searchType"
                            value={SearchTypes.Suit}
                        >
                            Search Suits
                        </MenuItemRadio>
                        <MenuItemRadio
                            onClick={() =>
                                updateSearchType(SearchTypes.Bankruptcy)
                            }
                            name="searchType"
                            value={SearchTypes.Bankruptcy}
                        >
                            Search Bankruptcies
                        </MenuItemRadio>
                        <MenuItemRadio
                            onClick={() => updateSearchType(SearchTypes.Sale)}
                            name="searchType"
                            value={SearchTypes.Sale}
                        >
                            Search Sales
                        </MenuItemRadio>
                        <MenuItemRadio
                            onClick={() => updateSearchType(SearchTypes.Setting)}
                            name="searchType"
                            value={SearchTypes.Setting}
                        >
                            Search Settings
                        </MenuItemRadio>
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};

const SearchSelectorButton = (props: SearchSelectorButtonProps) => {
    return (
        <SearchButton
            {...props}
         
        />
    );
};
export default observer(SearchSelectorButton);
