import { observer } from 'mobx-react-lite';
import NewBankruptcyCard from './Card';

const NewBankruptcy = () => {
    return (
        <>
            <NewBankruptcyCard />
        </>
    );
};
export default observer(NewBankruptcy);
