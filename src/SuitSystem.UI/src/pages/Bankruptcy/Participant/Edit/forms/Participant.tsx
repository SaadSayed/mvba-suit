import Form from '../../../../../components/Form';
import { IBankruptcyParticipantFormNames } from '../../interfaces';
import { SERVICE_TYPE_LIST } from '../constants';
import useGlobalFormContext from '../../../../../hooks/useFormContext';
import { ParticipantType } from './ParticipantType';
import { useEffect } from 'react';
import CommonTrusteeToggle from './CommonTrusteeToggle';
import CommonClaimsAgentToggle from './CommonClaimsAgentToggle';

export const ParticipantForm = () => {
    const { currentValues, methods } = useGlobalFormContext();

    useEffect(() => {
        if (currentValues.ParticipantType !== 'custom') {
            methods.setValue('CustomParticipantType', '');
        }

        if (currentValues.ParticipantType !== 'debtor') {
            methods.setValue('Ssn', '');
            methods.setValue('CorporateTaxId', '');
            methods.setValue('AKAs', '');
            methods.setValue('FKAs', '');
        }
        if (currentValues.ParticipantType === 'debtor') {
            methods.setValue('PhoneNumber', '');
            methods.setValue('PhoneExtension', '');
            methods.setValue('FaxNumber', '');
            methods.setValue('FaxExtension', '');
            methods.setValue('Email', '');
        }
    }, [currentValues.ParticipantType]);

    const displayName =
        currentValues.ParticipantType === 'ustrustee' ||
        currentValues.ParticipantType === 'custom' ||
        currentValues.ParticipantType === 'debtor';

    const isProSe =
        currentValues.ProsSe && currentValues.ParticipantType === 'debtor';
    return (
        <>
            <CommonTrusteeToggle />
            <CommonClaimsAgentToggle />

            {displayName && (
                <>
                    <Form.Input<IBankruptcyParticipantFormNames>
                        name="Name"
                        label="Name"
                    />
                </>
            )}
            <ParticipantType />
            {currentValues.ParticipantType === 'debtor' && (
                <>
                    <Form.Input<IBankruptcyParticipantFormNames>
                        name="Ssn"
                        label="SSN"
                    />
                </>
            )}

            {(currentValues.ParticipantType !== 'debtor' || isProSe) && (
                <>
                    <Form.PhoneWithExtension<IBankruptcyParticipantFormNames>
                        info={
                            isProSe ? (
                                <div>
                                    Phone is only available to debtors who are
                                    Pro Se.
                                </div>
                            ) : undefined
                        }
                    />
                </>
            )}
            {currentValues.ParticipantType !== 'debtor' && (
                <>
                    <Form.FaxWithExtension<IBankruptcyParticipantFormNames> />
                </>
            )}
            {(currentValues.ParticipantType !== 'debtor' || isProSe) && (
                <>
                    <Form.Email<IBankruptcyParticipantFormNames>
                        info={
                            isProSe ? (
                                <div>
                                    Email is only available to debtors who are
                                    Pro Se.
                                </div>
                            ) : undefined
                        }
                    />
                </>
            )}
            {((currentValues.ParticipantType !== 'debtor' &&
                currentValues.ParticipantType !== 'claims-agent') ||
                isProSe) && (
                <>
                    <Form.Select<IBankruptcyParticipantFormNames>
                        list={SERVICE_TYPE_LIST}
                        label="Service Type"
                        name="ServiceType"
                        info={
                            isProSe ? (
                                <div>
                                    Service Type is only available to debtors
                                    who are Pro Se.
                                </div>
                            ) : undefined
                        }
                    />
                </>
            )}

            {currentValues.ParticipantType === 'debtor' && (
                <>
                    <Form.Input<IBankruptcyParticipantFormNames>
                        name="CorporateTaxId"
                        label="Corporate Tax ID"
                    />
                </>
            )}
            {currentValues.ParticipantType === 'debtor' && (
                <>
                    <Form.TextArea<IBankruptcyParticipantFormNames>
                        label={'AKAs (one per line)'}
                        viewLabel={'AKA'}
                        name={'AKAs'}
                    />
                    <Form.TextArea<IBankruptcyParticipantFormNames>
                        label={'FKAs (one per line)'}
                        viewLabel={'FKA'}
                        name={'FKAs'}
                    />
                </>
            )}
        </>
    );
};
