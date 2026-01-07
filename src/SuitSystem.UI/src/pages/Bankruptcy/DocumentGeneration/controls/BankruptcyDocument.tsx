import { Card, CardHeader, Text, makeStyles } from '@fluentui/react-components';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { cardPanelStyles } from '../../../../components/CasePanel/CardPanel';

interface IOwnProps {
    documentId: string;
}

const useStyles = makeStyles({
    card: {
        width: '250px'
    },
    file: {
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'center',
       fontSize: "12px"
    }
});

const BankruptcyDocument = (props: IOwnProps) => {
      const cardStyles = cardPanelStyles();
      const styles = useStyles();
    const { documentGenerationStore } = useBankruptcyCaseStore();
    const { getDocumentLabel } = documentGenerationStore;
    
    return (
        <>
            <Card className={styles.card} size="small" appearance='filled-alternative' style={{ width: '200px' }}>
                <CardHeader
                    header={<Text > {getDocumentLabel(props.documentId)}</Text>}   
                />  
            </Card>
        </>
    );
};
export default BankruptcyDocument;
