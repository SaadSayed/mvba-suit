import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { Skeleton, SkeletonItem } from '@fluentui/react-skeleton';
import { Title3 } from '@fluentui/react-text';
import { useTitleStyles } from '.';

const TitleText = ({ title, isLoading }: { title: string, isLoading: boolean }) => {
 
    const styles = useTitleStyles();

    if (isLoading || !title ) {
        return (
            <div
                style={{
                    height: '32px',
                    width: '200px',
                    alignContent: 'center'
                }}
            >
                <Skeleton aria-label="Loading Content">
                    <SkeletonItem size={16} />
                </Skeleton>
            </div>
        );
    }

    return (
        <>
            <Title3 className={styles.title}>{title}</Title3>
        </>
    );
};
export default observer(TitleText);
