import { observer } from 'mobx-react-lite';
import BankrtuptyTitle from '../../controls/BankruptcyTitle';
import List from './List';
import { CommonActionButtons } from '../../controls/CommonActionButtons';

const NewClaimant = () => {
    return (
        <>
            <List />
        </>
    );
};
export default observer(NewClaimant);
