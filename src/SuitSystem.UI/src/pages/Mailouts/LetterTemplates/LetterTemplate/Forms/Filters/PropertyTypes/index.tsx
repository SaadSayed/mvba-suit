
import { useMailoutStore } from '../../../../../../../app/stores/mailoutStore';
import Form from '../../../../../../../components/Form';
import { observer } from 'mobx-react-lite';
import { IPropertyTypesFormNames } from './interface';


const PropertyTypes = () => {
    const { commonStore  } = useMailoutStore();
    return (
        <>
            <Form.ListBuilder<IPropertyTypesFormNames>
                label="Property Types"
                name='PropertyTypes'
                list={commonStore.propertyTypesList}
            />
        </>
    );
};
export default observer(PropertyTypes);
