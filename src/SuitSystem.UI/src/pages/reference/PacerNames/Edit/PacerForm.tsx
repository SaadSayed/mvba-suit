import Form from "../../../../components/Form"
import { IPacerFormNames } from "./interfaces"

const PacerForm = () => {
    return (<>
        <Form.Input<IPacerFormNames> 
            name="PacerName"
            label="Pacer Name"
        />
        <Form.Input<IPacerFormNames>
            name="CorrectedName"
            label="Corrected name"
        />
    </>)
}
export default PacerForm