import BankrtuptyTitle from '../../controls/BankruptcyTitle';
import GenerateDocumentButton from '../../controls/GenerateDocumentButton';
import AddNewButton from '../../controls/AddNewButtton';
import { observer } from 'mobx-react-lite';
import List from './List';
import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';

const LinkedSuitsSearch = () => {
    const { linkedSuitsStore } = useBankruptcyCaseStore();

    const { id } = useParams<{ id: string }>();
    linkedSuitsStore.setListId(id || '');
    return (
        <>
           <List />
        </>
    );
};
export default observer(LinkedSuitsSearch);
