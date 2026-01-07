import { observer } from 'mobx-react-lite';
import { Button, Input, Spinner } from '@fluentui/react-components';
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import { useState } from 'react';
import { SearchIcon } from '../../../components/icons';
import { useNavigate } from "react-router-dom";
import PageLink from '../../../components/layout/SideNav/Menu/PageLink';

const LandingPage = () => {
    const navigate = useNavigate();
    const { searchStore } = useBankruptcyCaseStore();
    const [searchTerm, setSearchTerm] = useState('');

    const handleChange = (
        event: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
    ) => {
        const value = event.currentTarget.value;
        setSearchTerm(value);
    };

    const handleSearch = async () => {
        if (!searchTerm || searchTerm.trim() === '') {
            return;
        }
        await searchStore.setSearchTerm(searchTerm);
        if (!searchStore.isLoading && searchStore.pagination.totalItems > 0) {
            navigate(`/bankruptcy/search`);
            return;
        }
    };

    const handleClick = async (event: React.MouseEvent<HTMLButtonElement>) => {
        event.preventDefault();
        await handleSearch();
    };

    return (
        <div style={{ padding: '16px' }}>
            <Input
                name="Search"
                onChange={handleChange}
                type="text"
                value={searchTerm}
                onKeyDown={async (e) => {
                    if (e.key === 'Enter') {
                        await handleSearch();
                    }
                }}
                placeholder="Search Bankruptcy"
                size={'medium'}
            />
            <Button
                icon={
                    searchStore.isLoading ? (
                        <Spinner size="tiny" />
                    ) : (
                        <SearchIcon />
                    )
                }
                appearance="subtle"
                onClick={handleClick}
            />
            <br />
            <span style={{ marginLeft: '8px', marginTop: '8px' }}>
                <PageLink to={'/bankruptcy/advanced-search'}>
                    Advanced Search
                </PageLink>
            </span>

            <br />
        </div>
    );
};
export default observer(LandingPage);
