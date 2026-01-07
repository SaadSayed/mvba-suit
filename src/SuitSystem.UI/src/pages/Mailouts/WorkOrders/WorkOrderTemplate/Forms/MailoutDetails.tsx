import Form from '../../../../../components/Form';

const MailoutDetails = () => {
    return (
        <>
            <Form.Span name="MailoutJurisdiction" label="Jurisdiction" />
            <Form.Span name="LetterTemplate" label="Letter Template" />
            <Form.CheckGroup
                name="CorrectionNotice"
                label=" " // <-- Empty label to align with other fields
                checkList={[
                    { value: 'correctionNotice', label: 'Correction Notice' }
                ]}
            />
            <Form.Input
                name="CalculationMonth"
                label="Calculation Month"
                formWidth="60px"
            />
            <Form.Input
                name="CalculationYear"
                label="Calculation Year"
                formWidth="60px"
            />
            <Form.Select
                name="NumberOfMonths"
                label="Number of Months"
                placeholder=""
                list={[
                    { value: '1', label: '1' },
                    { value: '2', label: '2' },
                    { value: '3', label: '3' }
                ]}
                formWidth="60px"
            />
            <Form.Date
                name="LetterDate"
                label="Letter Date"
                format="MM/dd/yyyy"
            />
            <Form.Date
                name="CutoffDate"
                label="Cutoff Date"
                format="MM/dd/yyyy"
            />
            <Form.Date
                name="DeadlineDate"
                label="Deadline Date"
                format="MM/dd/yyyy"
            />
            <Form.Date
                name="TaxCodeDate"
                label="Tax Code Date"
                format="MM/dd/yyyy"
            />
            <Form.Input
                name="TaxCodeYear"
                label="Tax Code Year"
                formWidth="60px"
            />
            <Form.Date
                name="DateMailed"
                label="Date Mailed"
                format="MM/dd/yyyy"
            />
        </>
    );
};
export default MailoutDetails;
