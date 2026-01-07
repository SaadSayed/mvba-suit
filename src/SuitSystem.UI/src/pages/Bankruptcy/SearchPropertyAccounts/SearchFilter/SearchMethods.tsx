import { observer } from 'mobx-react-lite';
import { Button, makeStyles, Spinner } from '@fluentui/react-components';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import Form from '../../../../components/Form';
import { AddIcon, SearchIcon } from '../../../../components/icons';
import { IBankruptcySearchPropertyAccountsFormData } from '../interfaces';
import { searchPropertyAccountsValidationSchema } from '../validation';
import SearchForm from './SearchForm';
import { useNavigate, useParams } from "react-router-dom";
import { useState } from 'react';
import search from '../../../../app/api/bankruptcy/search';
import { set } from 'date-fns';
import { useKeyPress } from '../../../../app/utilities/keyPress/useKeyDown';
import { KeyboardKey } from '../../../../app/utilities/keyPress/keyboardKey';

interface IOwnProps {
    addAccounts: () => Promise<void>;
    tractOrPropertyAccount: 'tract' | 'propertyAccount';
    disabled: boolean;
    isSaving: boolean;
}
const useStyles = makeStyles({
    button: {
        marginLeft: '8px'
    }
});

/**
 * This is search if for creating new tracts or adding new property accounts to a tract
 * @param props
 * @returns
 */
const SearchMethods = (props: IOwnProps) => {
    const { searchPropertyAccountsStore, tractStore, propertyAccountStore } =
        useBankruptcyCaseStore();
    const styles = useStyles();

    // This function need to be called if the user hits the 'enter' key
    // It will submit the search form and trigger the search
    const handleOnSubmit = async (
        data: IBankruptcySearchPropertyAccountsFormData
    ) => {
        searchPropertyAccountsStore.setSearch(data);
    };

    return (
        <div
            style={{
                marginLeft: '246px'
            }}
        >
            <Form.SaveButton
                onSubmit={handleOnSubmit}
                icon={<SearchIcon />}
                text="Search"
                appearance="outline"
                keyboardShortcut={KeyboardKey.enter}
                isLoading={searchPropertyAccountsStore.isLoading}
            />

            <Button
                className={styles.button}
                appearance="primary"
                onClick={props.addAccounts}
                disabled={props.disabled}
                icon={props.isSaving ? <Spinner size="extra-tiny" /> : <AddIcon />}
            >
                {props.tractOrPropertyAccount === 'tract'
                    ? 'Create Tract(s)'
                    : 'Create Property Account(s)'}
            </Button>
        </div>
    );
};
export default observer(SearchMethods);
