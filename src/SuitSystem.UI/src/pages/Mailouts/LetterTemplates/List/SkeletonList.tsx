import * as React from 'react';
import {
    Skeleton,
    SkeletonItem,
    makeStyles,
    shorthands
} from '@fluentui/react-components';
import type { SkeletonProps } from '@fluentui/react-components';

const useStyles = makeStyles({
    row: {
        alignItems: 'center',
        display: 'grid',
        paddingBottom: '10px',
        position: 'relative',
        ...shorthands.gap('10px'),
        gridTemplateColumns: 'min-content 20% 20% 15% 15%'
    }
});

const SkeletonList = (props: Partial<SkeletonProps>) => {
    const styles = useStyles();
    const list = new Array(10);
    return (
        <Skeleton {...props}>
            <div className={styles.row}>
                {list.map(() => <SkeletonItem size={16} />)}
            </div>
        </Skeleton>
    );
};
export default SkeletonList;
