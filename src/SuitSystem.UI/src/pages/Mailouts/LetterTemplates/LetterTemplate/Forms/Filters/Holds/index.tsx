import { useMailoutStore } from '../../../../../../../app/stores/mailoutStore';
import Form from '../../../../../../../components/Form';
import { observer } from 'mobx-react-lite';
import { IHoldsFormNames } from './interfaces';

const Holds = () => {
    const { commonStore  } = useMailoutStore();
    return (
        <>
            <Form.ListBuilder<IHoldsFormNames>
                label=""
                name="Holds"
                list={commonStore.holdsList}
            />
        </>
    );
};
export default observer(Holds);
