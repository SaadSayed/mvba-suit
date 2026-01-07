import Form from '../../../../../components/Form';
import DoubleColumn from '../../../../../components/layout/DoubleColumn';
import { StaticSpanInstructionsAndInformationKeys } from './validation';

const InstructionsAndInformation = () => {
    return (
        <>
            <DoubleColumn
                left={
                    <>
                        <Form.SubHeading text="Instructions and Information" />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Jurisdiction"
                            name="Jurisdiction"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Branch Office"
                            name="BranchOffice"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="County"
                            name="County"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Field Office"
                            name="FieldOffice"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Collector"
                            name="Collector"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Attorney"
                            name="Attorney"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Legal Assistant"
                            name="LegalAssistant"
                            isNotForm
                        />
                    </>
                }
                right={
                    <>
                        <Form.SubHeading text="Mass Mailing Contact" />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Name"
                            name="ContactName"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Contact Type"
                            name="ContactType"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Phone"
                            name="ContactPhone"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Fax"
                            name="ContactFax"
                            isNotForm
                        />
                        <Form.Span<StaticSpanInstructionsAndInformationKeys>
                            label="Email"
                            name="ContactEmail"
                            isNotForm
                        />
                    </>
                }
            />
        </>
    );
};
export default InstructionsAndInformation;
