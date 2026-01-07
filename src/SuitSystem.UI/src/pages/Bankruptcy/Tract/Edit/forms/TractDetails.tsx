import { observer } from 'mobx-react-lite';
import Form from '../../../../../components/Form';
import { IBankruptcyTractFormNames } from '../../interfaces';
import { useStore } from '../../../../../app/stores/store';

const TractDetails = () => {
        const { commonStore  } = useStore();
        return (<>
            <Form.Span<IBankruptcyTractFormNames>
                label="Tract Number"
                name='TractNumber'
            />
            <Form.Input<IBankruptcyTractFormNames>
                label="Account Number"
                name='AccountNumber'
            />
            <Form.TextArea<IBankruptcyTractFormNames>
                label="Property Description"
                name='PropertyDescription'
            />
            <Form.TextArea<IBankruptcyTractFormNames>
                label="Assessed Name"
                name='AssessedName'
            />
            <Form.Select<IBankruptcyTractFormNames>
                label="Property Type"
                name='PropertyType'
                list={commonStore.propertyTypesList}
            />
        </>)
}
export default observer(TractDetails);