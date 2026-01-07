import Form from '../../../../components/Form';
import { IGenerateSampleLettersFormNames} from './interfaces';

const GenerateForm = () => {
    return (<>
        <Form.Input<IGenerateSampleLettersFormNames>
            name="CalculationMonth"
            label="Calculation Month"
            formWidth="60px"
        />
        <Form.Input<IGenerateSampleLettersFormNames> 
            name="CalculationYear"
            label="Calculation Year"
            formWidth="100px"
        />
        <Form.Select<IGenerateSampleLettersFormNames> 
            name="NumberOfMonths"
            label="Number of Months"
            placeholder=""
            list={[{value:"1", label:"1"}, {value:"2", label:"2"}, {value:"3", label:"3"}]}   
            formWidth="60px"
        />
        <Form.Date<IGenerateSampleLettersFormNames> 
            name="LetterDate"
            label="Letter Date"
        />
        <Form.Date<IGenerateSampleLettersFormNames> 
            name="CutoffDate"
            label="Cutoff Date"
        />
        <Form.Date<IGenerateSampleLettersFormNames> 
            name="DeadlineDate"
            label="Deadline Date"
        />
        <Form.Date<IGenerateSampleLettersFormNames> 
            name="TaxCodeDate"
            label="Tax Code Date"
        />
        <Form.Input<IGenerateSampleLettersFormNames>
            name="TaxCodeYear"
            label="Tax Code Year"
            formWidth="100px"
        />
    </>)
}
export default GenerateForm;