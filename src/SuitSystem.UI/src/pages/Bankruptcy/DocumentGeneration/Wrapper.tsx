import { Card, CardHeader, Text } from '@fluentui/react-components';
import { useStore } from './../../../app/stores/store';
import ProgressTracker from './controls/ProgressTracker';
import { observer } from 'mobx-react-lite';
import { useNavigate, useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import { useEffect } from 'react';
import { cardPanelStyles } from '../../../components/CasePanel/CardPanel';
import React from 'react';
import DocumentsWrapper from './controls/DocumentsWrapper';
interface IOwnProps {
    children?: React.ReactNode;
}

const DocumentGeneratorWrapper = (props: IOwnProps) => {
    const cardStyles = cardPanelStyles();
    const { id } = useParams<{ id: string }>();
    const { documentGenerationStore } = useBankruptcyCaseStore();
    const navigate = useNavigate();
    const { layoutStore } = useStore();

    useEffect(() => {
        if (!id) {
            navigate(`/bankruptcy`);
        } else if (!documentGenerationStore.selectedCategory) {
            navigate(`/bankruptcy/${id}`);
        } else {
            documentGenerationStore.setCaseId(id);
        }
    }, [id]);
    return (
        <div>
            <Card
                className={cardStyles.card}
                style={{
                    minHeight: '220px',
                    width: layoutStore.fullCarddWidth
                }}
            >
                <CardHeader
                    header={
                        <Text weight="semibold">
                            {`${documentGenerationStore.categoryTitle} Document Generation`}
                        </Text>
                    }
                />
                <ProgressTracker />
                <DocumentsWrapper />

                {props.children}
            </Card>
        </div>
    );
};
export default observer(DocumentGeneratorWrapper);
