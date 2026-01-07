import Form from "../../../../../components/Form";

const JurisdictionDetails = () => {
    return (<>
        <Form.SubHeading 
            text="Return Address"
        />
        <Form.Address 
            name="ReturnAddress"
        />
        <Form.Spacer />
        <Form.SubHeading
            text="Letterhead Address"
        />
        <Form.Address 
            name="Letterhead"
        />
        <Form.Spacer />
        <Form.Input
            name="PhoneNumber"
            label="Phone"
        />
    </>)
}
export default JurisdictionDetails;