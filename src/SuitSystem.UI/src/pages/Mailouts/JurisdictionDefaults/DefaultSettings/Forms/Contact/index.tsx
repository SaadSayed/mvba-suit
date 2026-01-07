import Form from "../../../../../../components/Form"

const Contact = () => {
    return (<>
        <Form.Input 
            name={'ContactName'}
            label="Contact Name"
        />
        <Form.Input 
            name={'ContactType'}
            label="Contact Type"
        />
        <Form.Input 
            name={'ContactPhone'}
            label="Phone"
        />
        <Form.Input
            name={'ContactFax'}
            label="Fax"
        />
        <Form.Input
            name={'Email'}
            label="Email"
        />
    </>)
}
export default Contact;