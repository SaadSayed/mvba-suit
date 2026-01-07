import Form from "../../../../../../components/Form";
import { IJurisdictionLetterFormNames } from "../interfaces";

const Processing = () => {
    return (<>
        <Form.Select<IJurisdictionLetterFormNames> 
            name="NumberOfMonths"
            label="Number of Months"
            list={[
                { value: "1", label: "1 Month" },
                { value: "2", label: "2 Months" },
                { value: "3", label: "3 Months" },
            ]}
        />
        <Form.Currency<IJurisdictionLetterFormNames>
            name="MinimumAmount"
            label="Minimum Amount"
        />
    </>)
}
export default Processing;