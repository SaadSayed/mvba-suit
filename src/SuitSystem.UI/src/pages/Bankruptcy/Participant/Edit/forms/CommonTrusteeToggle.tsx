import Form from '../../../../../components/Form';
import { IBankruptcyParticipantFormNames } from '../../interfaces';
import useGlobalFormContext from '../../../../../hooks/useFormContext';
import { useEffect, useState } from 'react';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';
import TabButtonList, {
    TabButtonConfig
} from '../../../../../components/tabs/TabButtonList';
import { observer } from 'mobx-react-lite';

const trusteeButtonConfig: TabButtonConfig[] = [
    {
        value: 'Trustee',
        name: 'Trustee'
    },
    {
        value: 'CommonTrustee',
        name: 'Common Trustee'
    }
];

const CommonTrusteeToggle = () => {
    const [trusteeType, setTrusteeType] = useState<string>('Trustee');
    const { currentValues, isView, methods } = useGlobalFormContext();
    const { commonBankruptcyTrusteeStore, claimAgentStore } =
        useBankruptcyReferenceStore();

    useEffect(() => {
        const fetchTrustee = async () => {
            const trustee = await commonBankruptcyTrusteeStore.getTrustee(
                currentValues.CommonTrustee
            );

            if (trustee) {
                methods.setValue('Name', trustee.name);
                methods.setValue('PhoneNumber', trustee.phone.number);
                methods.setValue('PhoneExtension', trustee.phone.extension);
                methods.setValue('FaxNumber', trustee.fax.number);
                methods.setValue('FaxExtension', trustee.fax.extension);
                methods.setValue('Email', trustee.email);
                methods.setValue('CareOf', trustee.address.careOf);
                methods.setValue('Street', trustee.address.street);
                methods.setValue('City', trustee.address.city);
                methods.setValue('State', trustee.address.state?.value);
                methods.setValue('ZipCode', trustee.address.zipCode);
                methods.setValue('ZipPlus', trustee.address.zipPlus);
            }
        };

        if (currentValues.CommonTrustee) {
            fetchTrustee();
        }

        /**
         * When a ParticipantType changes we have to clear form valeus to match the new type.
         * For example, if the user changes from Debtor to Trustee we need to clear the SSN and Corporate Tax ID
         */
        if (currentValues.ParticipantType !== 'trustee') {
            setTrusteeType('Trustee');
        }

    }, [currentValues.CommonTrustee, currentValues.ParticipantType]);


    const handleCommonTrusteeSelection = (value: string) => {
        if (trusteeType === 'Trustee' && value !== 'Trustee') {
            setTrusteeType('CommonTrustee')
        } else if (trusteeType === 'CommonTrustee' && value === 'Trustee') {
            setTrusteeType('Trustee');
        }
    };

    return (
        <>
            {!isView && currentValues.ParticipantType === 'trustee' && (
                <>
                    <TabButtonList
                        config={trusteeButtonConfig}
                        currentValue={trusteeType}
                        onClick={handleCommonTrusteeSelection}
                    />
                    <br />
                </>
            )}
            {trusteeType === 'CommonTrustee' &&
                currentValues.ParticipantType === 'trustee' && (
                    <>
                        <Form.Select<IBankruptcyParticipantFormNames>
                            name="CommonTrustee"
                            label="Name"
                            list={
                                commonBankruptcyTrusteeStore.trusteesListOptions
                            }
                        />
                    </>
                )}
            {(trusteeType === 'Trustee' &&
                currentValues.ParticipantType === 'trustee') &&
    
                <>
                    <Form.Input<IBankruptcyParticipantFormNames>
                        name="Name"
                        label="Name"
                    />
                </>
            }
    
        </>
    );
};
export default observer(CommonTrusteeToggle);