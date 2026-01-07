import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useParams } from "react-router-dom";
import { FormPage } from '../../../../components/FormPage';
import { IBankruptcyTract, IBankruptcyTractFormData } from '../interfaces';
import { newTractPanelConfig, tractsPanelConfig } from './forms/panelConfig';
import { createTactFormDefaults } from './createFormDefaults';
import { bankruptcyTractValidationSchema } from './validation';
import { useEffect } from 'react';
import { useWhatChanged } from '@simbathesailor/use-what-changed';
import { FormPageLoader } from '../../../../components/Loaders/PageLoader';

const EditTract = () => {
    const { tractStore, propertyAccountStore } =
        useBankruptcyCaseStore();
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const isNew = location.pathname.endsWith('/new');

    useWhatChanged([id, id2]);
    useEffect(() => {
        if (id2 && id) {
            const fetchAccounts = async () => {
                await Promise.all([
                    propertyAccountStore.loadAccounts(id2),
                ]);
            };
            fetchAccounts();
        }
    }, [id, id2]);

    /**
     * This prevents a panel sizing side effect.
     */
    if (!id || propertyAccountStore.loading) {
        return <FormPageLoader />;
    }
    return (
        <>
            <FormPage<IBankruptcyTract, IBankruptcyTractFormData>
                itemName="tract"
                data={{
                    getItem: tractStore.getTract,
                    create: tractStore.createTract,
                    update: tractStore.updateTract,
                    delete: tractStore.deleteTract,
                    canDelete: tractStore.determineCanDelete,
                    deleteTooltip: tractStore.determineDeleteTooltip
                }}
                form={{
                    main: isNew ? newTractPanelConfig : tractsPanelConfig,
                    defaults: createTactFormDefaults,
                    validation: bankruptcyTractValidationSchema
                }}
                view={{
                    isView: tractStore.isView,
                    toggleView: tractStore.toggleView,
                    setView: tractStore.setView,
                    canEdit: tractStore.data.canEdit
                }}
                routing={{
                    broadcastChannel: tractStore.broadcastChannel,
                    useSecondId: true,
                    setListId: tractStore.setListId
                }}
            />
        </>
    );
};
export default observer(EditTract);
