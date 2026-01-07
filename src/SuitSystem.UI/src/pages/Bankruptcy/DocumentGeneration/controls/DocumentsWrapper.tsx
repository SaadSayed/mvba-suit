import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import BankruptcyDocument from './BankruptcyDocument';

const DocumentsWrapper = () => {
    const { documentGenerationStore } = useBankruptcyCaseStore();
    if (documentGenerationStore.selectedDocuments.length === 0) {
        return <></>;
    }
    return (
        <>
            <div
                style={{
                    flexWrap: 'wrap',
                    display: 'flex',
                    alignContent: 'flex-start',
                    paddingTop: '24px',
                    paddingBottom: '24px',

                }}
            >
                {documentGenerationStore.selectedDocuments.map((doc) => (
                    <>
                        <BankruptcyDocument key={doc} documentId={doc} />
                    </>
                ))}
            </div>
        </>
    );
};
export default observer(DocumentsWrapper);
