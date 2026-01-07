import { observer } from 'mobx-react-lite';
import LandingPage from './LandingPage';
import BankruptcySearchHistory from './Case/SearchHistory';
import { createFaviconLink } from '../../app/utilities/constants';

const BankruptcyHome = () => {
    createFaviconLink('bankruptcy_favicon.png');
    return (
        <>
            <LandingPage />
            <BankruptcySearchHistory />
        </>
    );
};
export default observer(BankruptcyHome);
