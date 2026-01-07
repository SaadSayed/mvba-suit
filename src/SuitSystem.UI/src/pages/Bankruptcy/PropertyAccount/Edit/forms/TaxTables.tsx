import { Divider, Subtitle2 } from '@fluentui/react-components';
import TaxTable from './TaxTable';
import { useEffect, useState } from 'react';
import TabButtonList, {
    TabButtonConfig
} from '../../../../../components/tabs/TabButtonList';
import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import NewTaxTable from './NewTaxTable';
import { useParams } from "react-router-dom";
import { IBankruptcyTaxRecord } from '../../interfaces';
import Form from '../../../../../components/Form';

type TaxTableType = 'TaxRecords' | 'NewTaxRecords';
const buttonConfig: TabButtonConfig[] = [
    {
        value: 'TaxRecords',
        name: 'Tax Records'
    },
    {
        value: 'NewTaxRecords',
        name: 'Add Tax Records'
    }
];

const PropertyAccountWithTaxTable = () => {
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const [taxTableType, setTaxTableType] =
        useState<TaxTableType>('TaxRecords');

    const { id, id2, id3 } = useParams<{
        id: string;
        id2: string;
        id3: string;
    }>();
    const [taxRecords, setTaxRecords] = useState<IBankruptcyTaxRecord[]>([]);
    const [jurisdictionId, setJurisdictionId] = useState<string | undefined>(
        undefined
    );
    const { methods } = Form.useFormContext();

    useEffect(() => {
        const fetchTaxRecords = async () => {
            if (!id3) {
                return;
            }
            const account = await propertyAccountStore.getAccount(id3);
            setTaxRecords(account?.taxRecords ?? []);
            setJurisdictionId(account?.jurisdiction.value);
        };

        fetchTaxRecords();
    }, [id, id2, id3, propertyAccountStore.loading]);

    return (
        <>
            <div
                style={{
                    height: '48px'
                }}
            />

            <Subtitle2>Tax Records</Subtitle2>
            <div
                style={{
                    height: '24px'
                }}
            />
            <TaxTable taxRecords={taxRecords} />
            <div style={{ height: '24px' }} />
            {jurisdictionId && !propertyAccountStore.data.isView ? (
                <>
                    <Divider />
                    <div style={{ height: '24px' }} />
                    <NewTaxTable
                        taxRecords={taxRecords}
                        jurisdictionId={jurisdictionId}
                    />
                </>
            ) : (
                <></>
            )}
        </>
    );
};
export default observer(PropertyAccountWithTaxTable);
