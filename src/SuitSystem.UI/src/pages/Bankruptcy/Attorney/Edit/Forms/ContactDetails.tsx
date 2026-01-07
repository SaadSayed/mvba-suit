import React, { useEffect } from 'react';
import Form from '../../../../../components/Form';
import { SERVICE_TYPE_LIST } from '../../../Participant/Edit/constants';
import { IBankruptcyAttorneyFormNames } from '../../interfaces';
import TabButtonList, {
    TabButtonConfig
} from '../../../../../components/tabs/TabButtonList';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';
import { useParams } from "react-router-dom";

const buttonConfig: TabButtonConfig[] = [
    {
        value: 'Attorney',
        name: 'Attorney'
    },
    {
        value: 'CommonAttorney',
        name: 'Common Attorney'
    }
];

export const ContactDetails = () => {
    const [attorneyType, setAttorneyType] = React.useState<string>('Attorney');
    const { isView, currentValues, methods } = Form.useFormContext();
    const { commonBankruptcyAttorneyStore } = useBankruptcyReferenceStore();
    const { id } = useParams<{ id: string }>();

    useEffect(() => {
        const fetch = async () => {
            const attorney = await commonBankruptcyAttorneyStore.getAttorney(
                currentValues.CommonAttorney
            );
            if (attorney) {
                methods.setValue('Name', attorney.name);
                methods.setValue('FirmName', attorney.firmName);
                methods.setValue('Phone', attorney.phone.number);
                methods.setValue('PhoneExtension', attorney.phone.extension);
                methods.setValue('Fax', attorney.fax.number);
                methods.setValue('FaxExtension', attorney.fax.extension);
                methods.setValue('Email', attorney.email);
                methods.setValue('CareOf', attorney.address.careOf);
                methods.setValue('Street', attorney.address.street);
                methods.setValue('City', attorney.address.city);
                methods.setValue('State', attorney.address.state?.value);
                methods.setValue('ZipCode', attorney.address.zipCode);
                methods.setValue('ZipPlus', attorney.address.zipPlus);
            }
        };
        if (currentValues.CommonAttorney) {
            fetch();
        }
    }, [currentValues.CommonAttorney]);

    const handleCommonAttorneySelection = (value: string) => {
        if (attorneyType === 'Attorney' && value !== 'Attorney') {
            setAttorneyType('CommonAttorney');
        } else if (attorneyType === 'CommonAttorney' && value === 'Attorney') {
            setAttorneyType('Attorney');
        } else {
            // do nothing
        }
    };

    return (
        <>
            {!isView && (
                <>
                    <TabButtonList
                        config={buttonConfig}
                        currentValue={attorneyType}
                        onClick={handleCommonAttorneySelection}
                    />
                    <br />
                </>
            )}
            {attorneyType === 'CommonAttorney' && (
                <>
                    <Form.Select<IBankruptcyAttorneyFormNames>
                        name="CommonAttorney"
                        label="Name"
                        list={commonBankruptcyAttorneyStore.attorneyListOptions}
                    />
                </>
            )}
            {attorneyType === 'Attorney' && (
                <>
                    <Form.Input<IBankruptcyAttorneyFormNames>
                        name="Name"
                        label="Name"
                    />
                </>
            )}

            <Form.Input<IBankruptcyAttorneyFormNames>
                name="FirmName"
                label="Firm Name"
            />
            <Form.PhoneWithExtension<IBankruptcyAttorneyFormNames> />
            <Form.FaxWithExtension<IBankruptcyAttorneyFormNames> />
            <Form.Email<IBankruptcyAttorneyFormNames> />
            <Form.Select<IBankruptcyAttorneyFormNames>
                list={SERVICE_TYPE_LIST}
                label="Service Type"
                name="ServiceType"
            />
            {id && (
                <>
                    <Form.Checkbox<IBankruptcyAttorneyFormNames>
                        name="Inactive"
                        label="Inactive"
                        hideIfFalse
                    />
                </>
            )}
        </>
    );
};
