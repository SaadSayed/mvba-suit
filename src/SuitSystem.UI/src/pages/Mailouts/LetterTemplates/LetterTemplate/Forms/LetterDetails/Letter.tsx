import Form from '../../../../../../components/Form';
import { ILetterDetailsFormNames } from './interfaces';

export const Letter = () => {
    return (
        <>
            <Form.Input<ILetterDetailsFormNames> name="Name" label="Name" />
            <Form.Input<ILetterDetailsFormNames>
                name="Description"
                label="Description"
            />
            <Form.Input<ILetterDetailsFormNames>
                name="LetterCode"
                label="Letter Code"
            />
            <Form.Input<ILetterDetailsFormNames>
                name="MaxAccounts"
                label="Max number of acounts per letter"
                formWidth={'60px'}
            />
            <Form.Date<ILetterDetailsFormNames>
                label="Deadline Date"
                name="DeadlineDate"
            />
            <Form.Checkbox<ILetterDetailsFormNames>
                label="Calculate Deadline Date"
                name="CalculateDeadlineDate"
            />
            <Form.Date<ILetterDetailsFormNames>
                label="Tax Code Date"
                name="TaxCodeDate"
                format="MM/dd/yyyy"
            />
            <Form.Input<ILetterDetailsFormNames>
                label="Tax Code Year"
                name="TaxCodeYear"
            />
            <Form.Checkbox<ILetterDetailsFormNames>
                label="Include Spanish"
                name="IncludeSpanish"
            />
        </>
    );
};
