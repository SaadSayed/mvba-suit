import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../../app/stores/store';
import { Table } from '@fluentui/react-components';
import Header from './Header';
import { ISubjurisdiction } from '../../../../../../app/api/lists/getSubjurisdictionList';
import { useEffect, useState } from 'react';
import { useBankruptcyCaseStore } from '../../../../../../app/stores/bankruptcyCase/store';
import Form from '../../../../../../components/Form';
import Row from './Row';
import { IBankruptcyTaxRecord } from '../../../interfaces';
interface IOwnProps {
    jurisdictionId: string;
    taxRecords: IBankruptcyTaxRecord[];
}

const NewTaxTable = (props: IOwnProps) => {
    const { layoutStore } = useStore();
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const [subjurisdictions, setSubjurisdictions] = useState<
        ISubjurisdiction[]
    >([]);

    const { methods, currentValues } = Form.useFormContext();

    useEffect(() => {
        const fetchSubjurisdictions = async () => {
            if (!props.jurisdictionId) {
                return;
            }
            const list = await propertyAccountStore.getSubjurisdictionList(
                props.jurisdictionId
            );
            // Move the subjurisdictions that appear in taxRecords to the top
            const taxRecordSubjurisdictions = props.taxRecords.map(
                (record) => record.subjurisdiction.value
            );
            const sortedList = list.sort((a, b) => {
                const aIndex = taxRecordSubjurisdictions.indexOf(a.id);
                const bIndex = taxRecordSubjurisdictions.indexOf(b.id);
                if (aIndex === -1 && bIndex === -1) {
                    return 0; // Both not in taxRecords, keep original order
                }
                if (aIndex === -1) {
                    return 1; // b comes first
                }
                if (bIndex === -1) {
                    return -1; // a comes first
                }
                return aIndex - bIndex; // Both in taxRecords, sort by index
            });

            setSubjurisdictions(sortedList);
            for (let i = 0; i < list.length; i++) {
                methods.setValue(
                    `NewTaxRecords.${i}.SubjurisdictionKey`,
                    list[i].id
                );
            }
        };
        fetchSubjurisdictions();
    }, [props.jurisdictionId]);

    useEffect(() => {
        // We need to clear the NewTaxYear when the form is submitted
        methods.setValue('NewTaxYear', '');
    }, [methods.formState.isSubmitSuccessful]);

    useEffect(() => {
        // `NewTaxRecords.${props.index}.DelinquencyDate`
        // If NewTaxYear is empty, clear the delinquency date
        // and clear the base tax
        if (currentValues['NewTaxYear'] === '') {
            subjurisdictions.forEach((subjurisdiction, index) => {
                methods.setValue(`NewTaxRecords.${index}.DelinquencyDate`, '');
                methods.setValue(`NewTaxRecords.${index}.BaseTax`, '');
            });
        }
        // If New TaxYear is not empty and has at least 4 characters,
        // set the delinquency date to the first day of the following year
        else if (currentValues['NewTaxYear']?.length >= 4) {
            const year = parseInt(currentValues['NewTaxYear'], 10);
            subjurisdictions.forEach((subjurisdiction, index) => {
                methods.setValue(
                    `NewTaxRecords.${index}.DelinquencyDate`,
                    new Date(year + 1, 1, 1)
                );
            });
        }
    }, [currentValues['NewTaxYear']]);

    return (
        <>
            <Form.Input
                name="NewTaxYear"
                label="Add Taxes for Year"
                formWidth="80px"
            />
            <br />
            <Table size={layoutStore.screenSize}>
                <Header />
                {subjurisdictions.map((subjurisdiction, index) => (
                    <Row
                        key={subjurisdiction.id}
                        subjurisdiction={subjurisdiction}
                        index={index}
                    />
                ))}
            </Table>
        </>
    );
};
export default observer(NewTaxTable);
