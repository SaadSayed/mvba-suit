import { observer } from 'mobx-react-lite';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';
import { useStore } from '../../../../app/stores/store';
import { bankruptcyPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import { FormPage } from '../../../../components/FormPage';
import { IPacer } from '../interfaces';
import PacerForm from './PacerForm';
import { createFormDefaults } from './createFormDefaults';
import { IPacerFormData } from './interfaces';
import { pacerValidation } from './validation';
import Title from '../../../../components/layout/Title';

const Edit = () => {
    const { userStore } = useStore();
    const { pacerNameStore } = useBankruptcyReferenceStore();
    const { getPacer, updatePacer, createPacer, deletePacer } = pacerNameStore;
    const editPermissions = bankruptcyPermissions(
        userStore.effectivePermissions
    );
    pacerNameStore.setEditPermission(editPermissions);
    return (
        <>
            <Title
                title={{
                    text: 'PACER Name Corrections'
                }}
            />
            <FormPage<IPacer, IPacerFormData>
                itemName="pacer name"
                data={{
                    getItem: getPacer,
                    create: createPacer,
                    update: updatePacer,
                    delete: deletePacer
                }}
                form={{
                    main: <PacerForm />,
                    defaults: createFormDefaults,
                    validation: pacerValidation
                }}
                view={{
                    isView: pacerNameStore.isView,
                    toggleView: pacerNameStore.toggleView,
                    setView: pacerNameStore.setView,
                    canEdit: editPermissions
                }}
                routing={{
                    broadcastChannel: pacerNameStore.broadcastChannel
                }}
            />
        </>
    );
};
export default observer(Edit);
