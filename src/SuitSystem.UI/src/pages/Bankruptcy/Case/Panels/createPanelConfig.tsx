import { userPermissionStorage } from '../../../../app/stores/storage/storage';
import NavLocationButton from '../../../../components/buttons/NavLocationButton';
import { EditIcon } from '../../../../components/icons';
import { bankruptcyPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import CaseDetails from './CaseDetails';
import CaseDetailsLoader from './CaseDetailsLoader';
import DebtorsPanel from './DebtorsPanel';
import DebtorsPanelLoader from './DebtorsPanelLoader';
import OtherBusinessNames from './OtherBusinessNames';

export const createPanelConfig = (id?: string) => {
    const userPermission = userPermissionStorage.get();
    const permission = userPermission
        ? bankruptcyPermissions(userPermission)
        : false;

    if (!id) {
        return [];
    }
    return [
        {
            value: 'case-details',
            label: 'Case Details',
            panelTitle: '',
            content: <CaseDetails />,
            loader: <CaseDetailsLoader />
        },
        {
            value: 'Participants',
            label: 'Participants',
            panelTitle: '',
            content: <DebtorsPanel />,
            loader: <DebtorsPanelLoader />
        },
        {
            value: 'other-business-names',
            label: 'Other Business Names',
            panelTitle: 'Other Business Names',
            content: <OtherBusinessNames />,
            action: (
                <>
                    {permission && (
                        <NavLocationButton
                            to={`/bankruptcy/${id}/debtor-other-business-names`}
                            tooltip="View and edit other business names"
                            icon={<EditIcon />}
                        />
                    )}
                </>
            )
        }
    ];
};
