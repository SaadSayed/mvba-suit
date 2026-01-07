import Form from '../../../../../components/Form';
import { IBankruptcyParticipantFormNames } from '../../interfaces';
import useGlobalFormContext from '../../../../../hooks/useFormContext';
import { useEffect, useState } from 'react';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';
import TabButtonList, {
    TabButtonConfig
} from '../../../../../components/tabs/TabButtonList';
import { observer } from 'mobx-react-lite';

const claimsAgentButtonConfig: TabButtonConfig[] = [
    {
        value: 'ClaimsAgent',
        name: 'Claims Agent'
    },
    {
        value: 'CommonClaimsAgent',
        name: 'Common Claims Agent'
    }
];

const CommonClaimsAgentToggle = () => {
    const [claimAgentType, setClaimAgentType] = useState<string>('ClaimsAgent');
    const { currentValues, isView, methods } = useGlobalFormContext();
    const { claimAgentStore } = useBankruptcyReferenceStore();

    useEffect(() => {
        const fetchClaimAgent = async () => {
            const claimAgent = await claimAgentStore.getClaimAgent(
                currentValues.CommonClaimsAgent
            );

            if (claimAgent) {
                methods.setValue('Name', claimAgent.agentName);
                methods.setValue('PhoneNumber', claimAgent.phone.number);
                methods.setValue('PhoneExtension', claimAgent.phone.extension);
                methods.setValue('Fax', '');
                methods.setValue('FaxExtension', '');
                methods.setValue('Email', '');
                methods.setValue('CareOf', claimAgent.mailingAddress.careOf);
                methods.setValue('Street', claimAgent.mailingAddress.street);
                methods.setValue('City', claimAgent.mailingAddress.city);
                methods.setValue(
                    'State',
                    claimAgent.mailingAddress.state?.value
                );
                methods.setValue('ZipCode', claimAgent.mailingAddress.zipCode);
                methods.setValue('ZipPlus', claimAgent.mailingAddress.zipPlus);
            }
        };

        if (currentValues.CommonClaimsAgent) {
            fetchClaimAgent();
        }

        /**
         * When a ParticipantType changes we have to clear form valeus to match the new type.
         * For example, if the user changes from Debtor to Trustee we need to clear the SSN and Corporate Tax ID
         */

        if (currentValues.ParticipantType !== 'claims-agent') {
            setClaimAgentType('ClaimsAgent');
        }
    }, [currentValues.CommonClaimsAgent, currentValues.ParticipantType]);

    const handleCommonClaimAgentSelection = (value: string) => {
        if (claimAgentType === 'ClaimsAgent' && value !== 'ClaimsAgent') {
            setClaimAgentType('CommonClaimsAgent');
        } else if (
            claimAgentType === 'CommonClaimsAgent' &&
            value === 'ClaimsAgent'
        ) {
            setClaimAgentType('ClaimsAgent');
        }
    };

    return (
        <>
            {!isView && currentValues.ParticipantType === 'claims-agent' && (
                <>
                    <TabButtonList
                        config={claimsAgentButtonConfig}
                        currentValue={claimAgentType}
                        onClick={handleCommonClaimAgentSelection}
                    />
                    <br />
                </>
            )}

            <br />
            {claimAgentType === 'CommonClaimsAgent' &&
                currentValues.ParticipantType === 'claims-agent' && (
                    <>
                        <Form.Select<IBankruptcyParticipantFormNames>
                            name="CommonClaimsAgent"
                            label="Name"
                            list={claimAgentStore.claimsAgentListOptions}
                        />
                    </>
                )}

            {claimAgentType === 'ClaimsAgent' &&
                currentValues.ParticipantType === 'claims-agent' && (
                    <>
                        <Form.Input<IBankruptcyParticipantFormNames>
                            name="Name"
                            label="Name"
                        />
                    </>
                )}
        </>
    );
};
export default observer(CommonClaimsAgentToggle);
