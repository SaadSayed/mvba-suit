import * as React from 'react';
import {
    makeStyles,
    tokens,
    Caption1,
    Subtitle1,
    mergeClasses,
    Text,
    Avatar
} from '@fluentui/react-components';
import { Card, CardHeader, CardProps } from '@fluentui/react-components';
import { mockTableItems } from './MockTable';

const resolveAsset = (asset: string) => {
    const ASSET_URL =
        'https://raw.githubusercontent.com/microsoft/fluentui/master/packages/react-components/react-card/stories/src/assets/';

    return `${ASSET_URL}${asset}`;
};

const useStyles = makeStyles({
    main: {
        display: 'flex',
        flexDirection: 'column',
        flexWrap: 'wrap',
        columnGap: '16px',
        rowGap: '36px'
    },

    title: { margin: '0 0 12px' },

    card: {
        width: '300px',
        maxWidth: '100%',
        height: 'fit-content',
        margin: '5px'
    },

    flex: {
        gap: '4px',
        display: 'flex',
        flexDirection: 'row',
        alignItems: 'center'
    },

    appIcon: {
        borderRadius: '4px',
        height: '32px'
    },

    caption: {
        color: tokens.colorNeutralForeground3
    },

    cardFooter: {
        alignItems: 'center',
        justifyContent: 'space-between'
    }
});

interface mockCardPrps {
    item: typeof mockTableItems[0];
}

const CardExample = ({item}: mockCardPrps) => {
    const styles = useStyles();

    return (
        <Card className={styles.card} >
            <header className={styles.flex}>
                {item.file.icon}
            </header>

            <CardHeader
                header={
                    <Text weight="semibold">
                        {item.file.label}
                    </Text>
                }
                description={<>
                
                    <Avatar
                    aria-label={item.author.label}
                    name={item.author.label}
           
                  />
               </> }
            />
              <Caption1 className={styles.caption}>{item.author.label}</Caption1>
            <footer className={mergeClasses(styles.flex, styles.cardFooter)}>
                <span>{item.lastUpdated.label}</span>
              
            </footer>
        </Card>
    );
};

export const MockCard = () => {
    const styles = useStyles();

    return (
        <>
            <div
                style={{
                    overflow: 'scroll',
                    flexWrap: 'wrap',
                    display: 'flex',
                    alignContent: 'flex-start'
                }}
            >
                {mockTableItems.map((item, index) => {
                    return <CardExample key={index} item={item} />;
                })}
            </div>
        </>
    );
};
