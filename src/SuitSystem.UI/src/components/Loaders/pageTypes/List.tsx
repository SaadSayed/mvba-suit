import * as React from 'react';
import {
    Skeleton,
    SkeletonItem,
    makeStyles,
    shorthands,
    tokens
} from '@fluentui/react-components';
import type { SkeletonProps } from '@fluentui/react-components';
import useWindowDimensions from '../../../hooks/useWindowDimensions';

const useStyles = makeStyles({
    invertedWrapper: {
        width: '100%',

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

const Row = (props: Partial<SkeletonProps>) => {
    const styles = useStyles();
    const { width } = useWindowDimensions();
    const skeletonWidth = width > 1000 ? width - 500 : 400;
    return (
        <>
            <div className={styles.invertedWrapper}>
                <Skeleton {...props}>
                    <div className={styles.row}
                        style={{
                          width: skeletonWidth
                        }}
                    >
                        <SkeletonItem shape="square" size={24} />
                        <SkeletonItem size={16} />
                        <SkeletonItem size={16} />
                        <SkeletonItem size={16} />
                        <SkeletonItem size={16} />
                    </div>
                </Skeleton>
            </div>
        </>
    );
};



export const List = () => {
    const row = [];
    for (let i = 0; i < 10; i++) {
        row.push(<Row key={i} />);
    }
    return <>{row}</>;
}
