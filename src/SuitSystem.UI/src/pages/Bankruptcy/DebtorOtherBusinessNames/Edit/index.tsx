import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { FormPage } from '../../../../components/FormPage';
import { useParams } from "react-router-dom";
import { DebtorForm } from './Form';
import { getFormDefaults } from './getFormDefaults';
import { validationSchema } from './validation';
import { IDebtorOtherBusinessNames, IDebtorOtherBusinessNamesFormData } from '../interfaces';

const DebtorOtherBusinessNames = () => {
    const { debtorsOtherBusinessNamesStore } = useBankruptcyCaseStore();
    const { id } = useParams<{ id: string }>();
    debtorsOtherBusinessNamesStore.setView(false);
    return (<>
        <FormPage<IDebtorOtherBusinessNames, IDebtorOtherBusinessNamesFormData>
            itemName="other business name"
            data={{
                getItem: debtorsOtherBusinessNamesStore.getDebtorOtherBusinessNames,
                create: debtorsOtherBusinessNamesStore.createItem,
                update: debtorsOtherBusinessNamesStore.updateDebtorOtherBusinessNames
            }}
            form={{
                main: <DebtorForm />,
                panelTitle: 'Other Business Names',
                defaults: getFormDefaults,
                validation: validationSchema
            }}
            view={{
                isView: debtorsOtherBusinessNamesStore.isView,
                toggleView: debtorsOtherBusinessNamesStore.toggleView,
                setView: debtorsOtherBusinessNamesStore.setView,
                canEdit: debtorsOtherBusinessNamesStore.data.canEdit
            }}
            routing={{
                broadcastChannel: debtorsOtherBusinessNamesStore.broadcastChannel,
                onCreateRoute: `/bankruptcy/${id}`,
                onUpdateRoute: `/bankruptcy/${id}`
            }}
        />
</> );
}
export default observer(DebtorOtherBusinessNames);