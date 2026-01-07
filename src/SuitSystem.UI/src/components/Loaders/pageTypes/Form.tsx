import * as React from 'react';
import {
    Skeleton,
    SkeletonItem,
    makeStyles,
    shorthands,
    tokens
} from '@fluentui/react-components';
import type { SkeletonProps } from '@fluentui/react-components';

const useStyles = makeStyles({
    invertedWrapper: {
        width: 'calc(100vw - 412px)',
    },
    row: {
        alignItems: 'center',
        display: 'grid',
        paddingBottom: '10px',
        position: 'relative',
        ...shorthands.gap('10px'),
        gridTemplateColumns: 'min-content 20% 20% 15% 15%'
    }
});

export const Form = (props: Partial<SkeletonProps>) => {
    const styles = useStyles();
    return (
        <>
            <div className={styles.invertedWrapper}>
                <Skeleton {...props}>
                    <div className={styles.row}>
                        
                        <SkeletonItem size={24} />
                        <SkeletonItem size={32} />
                    
                    </div>
                </Skeleton>
            </div>
        </>
    );
};
