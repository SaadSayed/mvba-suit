import {
    IBankruptcyCreateCaseFormData,
    IBankruptcyCreateCaseFormNames
} from '../../interfaces';
import { Button } from '@fluentui/react-components';
import { STATE_LIST } from '../../../../../app/constants/STATE_LIST';
import Form from '../../../../../components/Form';
import { FORM_DEFAULTS } from './FORM_DEFAULTS';
import { createCaseValidationSchema } from '../validation';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { useNavigate } from "react-router-dom";
import NavItemLink from '../../../../../components/layout/SideNav/Menu/NavItemLink';
import CourtDistricts from '../../Edit/form/CourtDistricts';
import CourtDivisions from '../../Edit/form/CourtDivisions';
import { KeyboardKey } from '../../../../../app/utilities/keyPress/keyboardKey';
import { useEffect, useState } from 'react';
import { time } from 'console';

const CreateCaseForm = () => {
    const { caseDetailsStore } = useBankruptcyCaseStore();
    const { currentValues, methods } = Form.useFormContext();
    const [pacerButtonDisabled, setPacerButtonDisabled] = useState(true);

    const handlePacerSummaryUpdate = () => {
        const pacerSummary = currentValues.PacerSummary;
        // Only fire off the update if the PACER summary is not empty.
        // Check for undefined or empty string.
        // Check for non-words (whitespace, punctuation, etc.)
        if (!pacerSummary || !pacerSummary.trim() || !/\w/.test(pacerSummary)) {
            console.warn('Pacer Summary is empty or invalid.');
            setPacerButtonDisabled(true);
            return;
        }
        if (pacerSummary && pacerSummary.length > 0) {
            setPacerButtonDisabled(false);
            caseDetailsStore
                .pacerSummaryToCase(pacerSummary)
                .then((caseDetails) => {
                    if (caseDetails && caseDetails.id) {
                        methods.setValue('CaseNumber', caseDetails.caseNumber);
                        methods.setValue(
                            'CourtState',
                            caseDetails.courtState.value
                        );
                        methods.setValue(
                            'CourtDistrict',
                            caseDetails.courtDistrict
                        );
                        methods.setValue(
                            'CourtDivision',
                            caseDetails.courtDivision
                        );
                        methods.setValue(
                            'Chapter',
                            caseDetails.chapterType.value
                        );
                        methods.setValue('DateFiled', caseDetails.dateFiled);
                        methods.setValue('Judge', caseDetails.judge);
                    }
                })
                .catch((error) => {
                    console.error('Error updating PACER summary:', error);
                });
        }
    };

    useEffect(() => {
        handlePacerSummaryUpdate();
    }, [currentValues.PacerSummary]);

    return (
        <>
            <Form.InputContainer>
                <Form.Input<IBankruptcyCreateCaseFormNames>
                    name="CaseNumber"
                    label="Case Number"
                />
                <Form.Select<IBankruptcyCreateCaseFormNames>
                    name="CourtState"
                    label="Court State"
                    list={STATE_LIST}
                />
                <CourtDistricts />
                <CourtDivisions />
                <Form.DatePicker<IBankruptcyCreateCaseFormNames>
                    name="DateFiled"
                    label="Date Filed"
                />
                <Form.Select<IBankruptcyCreateCaseFormNames>
                    name="Chapter"
                    label="Chapter"
                    list={caseDetailsStore.chapterTypes}
                />
                <Form.Input<IBankruptcyCreateCaseFormNames>
                    name="Judge"
                    label="Judge"
                />
                <Form.TextArea<IBankruptcyCreateCaseFormNames>
                    name="PacerSummary"
                    label="PACER Summary"
                    rows={7}
                />
                <div
                    style={{
                        marginLeft: '148px',
                        marginTop: '8px'
                    }}
                >
                    <Button
                        type="button"
                        size={'small'}
                        onClick={handlePacerSummaryUpdate}
                        disabled={pacerButtonDisabled}
                    >
                        Update From PACER Summary
                    </Button>
                </div>
            </Form.InputContainer>
        </>
    );
};
export default CreateCaseForm;
