import { Card, CardHeader, SkeletonItem } from '@fluentui/react-components';
import { cardPanelStyles } from '../../CasePanel/CardPanel';

const CardLoader = () => {
    const cardStyles = cardPanelStyles();

    return (
        <>
            <Card
                className={cardStyles.card}
                style={{ maxWidth: '300px' }}
                aria-label="Loading Content"
            >
                <CardHeader
                    header={
                        <>
                            <SkeletonItem shape="rectangle" size={20} />
                            <br />
                        </>
                    }
                    description={
                        <>
                            <SkeletonItem
                                shape="rectangle"
                                size={12}
                                style={{ width: '120px' }}
                            />
                        </>
                    }
                ></CardHeader>
                <SkeletonItem shape="rectangle" size={128} />
            </Card>
        </>
    );
};
export default CardLoader;
