import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { FormPage } from '../../../../components/FormPage';
import {
    IBankruptcyPropertyAccount,
    IBankruptcyPropertyAccountFormData,
    IBankruptcyPropertyAccountWithTaxTableFormData,
    ITaxRecordFormData
} from '../interfaces';
import TaxTables from './forms/TaxTables';
import { createTaxRecordDefaults } from './forms/createFormDefaults';
import { validationSchema } from './forms/validation';
import ActionBar from './ActionBar';
import NewPropertyAccountForm from './forms/NewPropertyAccountForm';
import { ICommentConfig } from '../../../../components/layout/SideNav/PageWithPanelScroll';
import { useLocation, useParams } from 'react-router-dom';
import { useEffect, useState } from 'react';

const EditPropertyAccount = () => {
    const { propertyAccountStore, tractStore } = useBankruptcyCaseStore();
    const { id, id2, id3 } = useParams<{
        id: string;
        id2: string;
        id3: string;
    }>();
    const location = useLocation();

    // We may have an additional property type that must be loaded.
    const [propertyType, setPropertyType] = useState<string>('real');
    const [loadingPropertyType, setLoadingPropertyType] =
        useState<boolean>(true);

    useEffect(() => {
        if (id && id2) {
            const fetchTract = async () => {
                setLoadingPropertyType(true);
                tractStore.setListId(id);
                const tract = await tractStore.getTract(id2);
                if (tract) {
                    setPropertyType(tract.propertyType.value);
                }
                setLoadingPropertyType(false);
            };
            fetchTract();
        }
    }, [id, id2, id3]);

    function createFormDefaults(
        account?: IBankruptcyPropertyAccount
    ): IBankruptcyPropertyAccountWithTaxTableFormData {
        const taxRecords = createTaxRecordDefaults(account?.taxRecords ?? []);

        return {
            AccountNumber: account?.accountNumber ?? '',
            GeoNumber: account?.geoNumber ?? '',
            PropertyType: account?.propertyType.value ?? propertyType,

            // Use the Label here. This is a read-only field
            Jurisdiction: account?.jurisdiction.value ?? '',
            TaxRecords: taxRecords as ITaxRecordFormData[],
            NewTaxRecords: [],
            NewTaxYear: ''
        };
    }

    // Check to see if new is in the url
    // If new is in the url, use the new form instead of the panel config
    const isNew = location.pathname.endsWith('/new');
    const commentConfig: ICommentConfig = {
        isFullPage: true
    };

    if (loadingPropertyType) {
        return <></>;
    }

    return (
        <>
            <FormPage<
                IBankruptcyPropertyAccount,
                | IBankruptcyPropertyAccountFormData
                | IBankruptcyPropertyAccountWithTaxTableFormData
            >
                itemName="property account"
                data={{
                    getItem: propertyAccountStore.getAccount,
                    create: propertyAccountStore.createAccount,
                    update: propertyAccountStore.updateAccount,
                    delete: propertyAccountStore.deleteAccount
                }}
                form={{
                    main: <NewPropertyAccountForm />,
                    secondary: isNew ? undefined : <TaxTables />,
                    defaults: createFormDefaults,
                    validation: validationSchema,
                    comment: commentConfig,
                    panelTitle: 'Property Account',
                    loading: propertyAccountStore.loading
                }}
                view={{
                    isView: propertyAccountStore.isView,
                    toggleView: propertyAccountStore.toggleView,
                    setView: propertyAccountStore.setView,
                    canEdit: propertyAccountStore.data.canEdit
                }}
                routing={{
                    broadcastChannel: propertyAccountStore.broadcastChannel,
                    useThirdId: true,
                    setListId: propertyAccountStore.setListId
                }}
                toolbar={{
                    actionToolbar: <ActionBar />
                }}
            />
        </>
    );
};
export default observer(EditPropertyAccount);
