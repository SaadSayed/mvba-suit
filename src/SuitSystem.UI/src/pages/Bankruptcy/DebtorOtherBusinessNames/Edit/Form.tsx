import Form from '../../../../components/Form';
import { IDebtorOtherBusinessNamesFormNames } from '../interfaces';

export const DebtorForm = () => {
    return (<>
        <Form.TextArea<IDebtorOtherBusinessNamesFormNames>
            name="DBAs"
            label="DBAs (one per line)"
           
        />
        <Form.TextArea<IDebtorOtherBusinessNamesFormNames>
            name="FDBAs"
            label="FDBAs (one per line)"
        />
    </>)
}