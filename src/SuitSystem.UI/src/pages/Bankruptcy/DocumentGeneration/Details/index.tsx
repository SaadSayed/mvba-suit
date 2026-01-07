import DocumentGeneratorWrapper from './../Wrapper';
import Form from '../../../../components/Form';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { documentDetailsValidationSchema } from './validation';
import {
    IBankrtuptcyDocumentDetailsFormData,
    IBankrtuptcyDocumentDetailsFormNames,
    IDocumentGenerationFormDefaultsConfiguration
} from './interfaces';
import { createDefaultValues } from './createDefaultValues';
import { useEffect, useState } from 'react';
import { useNavigate, useParams } from "react-router-dom";
import { observer } from 'mobx-react-lite';
import Info from './Info';
import { CommonActionButtons } from '../../controls/CommonActionButtons';
import BankruptcyTitle from '../../controls/BankruptcyTitle';

const Details = () => {
    const { documentGenerationStore, caseDetailsStore, mvbaAttorneyStore } =
        useBankruptcyCaseStore();
    const [formConfig, setFormConfig] =
        useState<IDocumentGenerationFormDefaultsConfiguration>({});
    const [loading, setLoading] = useState(true);
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    useEffect(() => {
        mvbaAttorneyStore.loadList();

        if (id) {
            const fetchCaseDetails = async () => {
                const details = await caseDetailsStore.getCase(id);
                const defaults = {
                    showTaxCalculationMonth:
                        documentGenerationStore.displayTacCalculationMonth(),
                    showTaxCalculationYear:
                        documentGenerationStore.displayTaxCalculationYear(),
                    attorneyId: details?.signingAttorney?.value ?? ''
                };
                setFormConfig(defaults);
                setLoading(false);
            };
            fetchCaseDetails();
        }
    }, [id]);

    const handleContinue = async (
        data: IBankrtuptcyDocumentDetailsFormData
    ) => {
        documentGenerationStore.setDocumentDetails(data);
        navigate(`/bankruptcy/${id}/document-generation-step-3`);
    };

    const defaultValues = loading ? undefined : createDefaultValues(formConfig);

    return (
        <>
            <DocumentGeneratorWrapper>
                <Form.Context<IBankrtuptcyDocumentDetailsFormData>
                    validation={documentDetailsValidationSchema}
                    defaultValues={defaultValues}
                >
                    <Form.InputContainer>
                        <Form.Date<IBankrtuptcyDocumentDetailsFormNames>
                            name="SignDate"
                            label="Sign Date"
                        />
                        {documentGenerationStore.displayTaxYears() && (
                            <>
                                <Form.Input<IBankrtuptcyDocumentDetailsFormNames>
                                    name="TaxYears"
                                    label="Tax Years"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoTaxYears()}
                                        />
                                    }
                                />
                            </>
                        )}
                        {documentGenerationStore.displayCheckNumber() && (
                            <>
                                <Form.Input<IBankrtuptcyDocumentDetailsFormNames>
                                    name="CheckNumber"
                                    label="Check Number"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoCheckNumber()}
                                        />
                                    }
                                />
                            </>
                        )}
                        {documentGenerationStore.displayClaimClass() && (
                            <>
                                <Form.Input<IBankrtuptcyDocumentDetailsFormNames>
                                    name="ClaimClass"
                                    label="Claim Class"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoClaimClass()}
                                        />
                                    }
                                />
                            </>
                        )}
                        {documentGenerationStore.displayCheckAmount() && (
                            <>
                                <Form.Currency<IBankrtuptcyDocumentDetailsFormNames>
                                    name="CheckAmount"
                                    label="Check Amount"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoCheckAmount()}
                                        />
                                    }
                                />
                            </>
                        )}

                        <Form.Select<IBankrtuptcyDocumentDetailsFormNames>
                            name="SigningAttorney"
                            label="Signing Attorney"
                            list={mvbaAttorneyStore.attorneyListOptions}
                        />

                        {documentGenerationStore.displayTacCalculationMonth() && (
                            <>
                                <Form.MonthSelector<IBankrtuptcyDocumentDetailsFormNames>
                                    name="TaxCalculationMonth"
                                    label="Tax Calculation Month"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoTacCalculationMonth()}
                                        />
                                    }
                                />
                            </>
                        )}
                        {documentGenerationStore.displayTaxCalculationYear() && (
                            <>
                                <Form.Input<IBankrtuptcyDocumentDetailsFormNames>
                                    name="TaxCalculationYear"
                                    label="Tax Calculation Year"
                                    formWidth="100px"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoTaxCalculationYear()}
                                        />
                                    }
                                />
                            </>
                        )}

                        {documentGenerationStore.displayPlanTitle() && (
                            <>
                                <Form.Input<IBankrtuptcyDocumentDetailsFormNames>
                                    name="PlanTitle"
                                    label="Plan Title"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoPlanTitle()}
                                        />
                                    }
                                />
                            </>
                        )}

                        {documentGenerationStore.displayAmendedProofOfClaim() && (
                            <>
                                <Form.Checkbox<IBankrtuptcyDocumentDetailsFormNames>
                                    name="IsAmendedProofOfClaim"
                                    label="Is Amended Proof Of Claim"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoAmendedProofOfClaim()}
                                        />
                                    }
                                />
                            </>
                        )}
                        {documentGenerationStore.displayAdequateProtectionLanguage() && (
                            <>
                                <Form.Checkbox<IBankrtuptcyDocumentDetailsFormNames>
                                    name="IncludeAdequateProtectionLanguage"
                                    label="Include Adequate Protection Language"
                                    info={
                                        <Info
                                            items={documentGenerationStore.infoAdequateProtectionLanguage()}
                                        />
                                    }
                                />
                            </>
                        )}
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        <Form.SaveButton
                            text="Continue"
                            onSubmit={handleContinue}
                            isLoading={documentGenerationStore.loading}
                        />
                    </Form.ButtonContainer>
                </Form.Context>
            </DocumentGeneratorWrapper>
        </>
    );
};
export default observer(Details);
