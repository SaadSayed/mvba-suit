import { Card } from '@fluentui/react-components';
import { ICoPlaintiff } from '../../../../app/interfaces/ICoPlaintiff';
import { cardPanelStyles } from '../../../../components/CasePanel/CardPanel';
import Form from '../../../../components/Form';
import Spinner from '../../../../components/Spinner';
import AmountTypeTable from '../AmountTypeTable';
import { CoPlaintiffFormData } from '../Edit/interfaces';
import CoPlaintiffForm from './CoPlaintiffForm';
import { getDefaults } from './utils';
import { validation } from './validation';

interface IOwnProps {
    handleSubmit: (data: CoPlaintiffFormData) => Promise<void>;
    loading: boolean;
    coPlaintiff?: ICoPlaintiff;
    isView: boolean;
    broadcastChannel?: BroadcastChannel;
}

const Page = ({
    handleSubmit,
    loading,
    coPlaintiff,
    isView,
    broadcastChannel
}: IOwnProps) => {

        const formDefaults = coPlaintiff ? getDefaults(coPlaintiff) : undefined;
        const styles = cardPanelStyles();
        return (
            <>
                <Card className={styles.card}>
                    <Form.Context<CoPlaintiffFormData>
                        validation={validation}
                        defaultValues={formDefaults}
                        broadcastChannel={broadcastChannel}
                        isView={isView}
                    >
                        <CoPlaintiffForm
                       
                        />
                    </Form.Context>
                    <Form.Spacer />
                    {coPlaintiff?.id && <AmountTypeTable />}
                </Card>
            </>
     );

};
export default Page;
