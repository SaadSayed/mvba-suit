import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { FormPage } from '../../../../components/FormPage';
import { bankruptcyPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import { IBankruptcyCourt } from '../interfaces';
import { IBankruptcyCourtFormData } from './interfaces';
import { bankruptcyCourtValidation } from './validation';
import { createFormDefaults } from './createFormDefaults';
import CourtForm from './CourtForm';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { userStore } = useStore();
    const { bankruptcyCourtStore } = useBankruptcyReferenceStore();
    const { getCourt, updateCourt, createCourt, deleteCourt, loading } =
        bankruptcyCourtStore;
    const editPermissions = bankruptcyPermissions(
        userStore.effectivePermissions
    );
    bankruptcyCourtStore.setEditPermission(editPermissions);
    return (
        <>
            <Title
                title={{
                    text: 'Bankruptcy Courts'
                }}
            />
            <FormPage<IBankruptcyCourt, IBankruptcyCourtFormData>
                itemName="court"
                data={{
                    getItem: getCourt,
                    create: createCourt,
                    update: updateCourt,
                    delete: deleteCourt
                }}
                form={{
                    main: <CourtForm />,
                    defaults: createFormDefaults,
                    validation: bankruptcyCourtValidation
                }}
                view={{
                    isView: bankruptcyCourtStore.isView,
                    toggleView: bankruptcyCourtStore.toggleView,
                    setView: bankruptcyCourtStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: bankruptcyCourtStore.broadcastChannel
                }}
            />
        </>
    );
};
export default observer(Edit);
