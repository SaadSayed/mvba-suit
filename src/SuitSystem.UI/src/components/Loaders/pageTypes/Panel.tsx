import {
    Card,
    CardHeader,
    SkeletonItem,
    Spinner
} from '@fluentui/react-components';
import { cardPanelStyles } from '../../CasePanel/CardPanel';
import { Form } from './Form';
import { useStore } from '../../../app/stores/store';
import { observer } from "mobx-react-lite";

interface ICardLoaderProps {
    useSpinner?: boolean;
}
const CardLoader = (props: ICardLoaderProps) => {
    const cardStyles = cardPanelStyles();
    const { layoutStore } = useStore();

    return (
        <>
            <Card
                className={cardStyles.card}
                style={{ width: `${layoutStore.contentDimensions.width }px`, height: '334px' }}
                aria-label="Loading Content"
            >
                <br />
                {props.useSpinner ? (
                    <>
                        <Spinner />
                    </>
                ) : (
                    <Form />
                )}

                <br />
            </Card>
        </>
    );
};
export default observer(CardLoader);
