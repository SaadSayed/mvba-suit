import { makeStyles, tokens } from '@fluentui/react-components';
import { ReactNode, useEffect } from 'react';
import Header from './Header';
import { useStore } from '../../../app/stores/store';
import { createFaviconLink } from '../../../app/utilities/constants';
import { observer } from 'mobx-react-lite';
import { useLocation } from 'react-router-dom';
import { IItemNav } from '../ItemNav';
import ActionBar from './ActionBar';
import TitleText from './TitleText';
import SubtitleText from './SubtitleText';
import ItemNavigation from './ItemNavigation';
import TabNavigation from './TabNavigation';
import NestedTabs from './NestedTabs';
import { TabLinkListProps } from '../SideNav/Tab/TabLinkList';

export const useTitleStyles = makeStyles({
    title: {
        display: 'inline-block'
    },
    subtitle: {
        minHeight: '22px'
    },
    pageWidth: {},
    header: {
        backgroundColor: tokens.colorNeutralBackground2,
        paddingLeft: '16px',
        paddingTop: '8px',
        paddingBottom: '8px',
        borderBottom: `1px solid ${tokens.colorNeutralStroke1}`,
        display: 'flex',
        position: 'sticky',
        boxShadow: `0 2px 4px rgba(0,0,0,0.05)`,
        top: 0,
        zIndex: 10
    },

    titleContainer: {
        flexGrow: 1,
        display: 'flex',
        flexDirection: 'column'
    },
    spacerContainer: {
        flex: '0 0 auto'
    },
    nestedTabs: {
        display: 'flex',
        alignContent: 'left',
        width: '100%'
    },
    row: {
        display: 'flex',
        flexDirection: 'row',
        flexWrap: 'wrap',
        width: '100%'
    },
    wideColumn: {
        display: 'flex',
        flexDirection: 'column',
        flex: '1 1 auto', // allow growth
        flexGrow: 1, // grow fully
        flexBasis: 'auto', // don't force equal width
        minWidth: 0 // allows text/content to shrink instead of overflowing
    },
    column: {
        display: 'flex',
        flexDirection: 'column',
        flex: '0 0 auto', // don't grow, size to content
        marginLeft: 'auto', // push to right
    },
    tabs: {},
    itemNav: {
    }
});

const getFaviconName = (pathname: string) => {
    switch (true) {
        case pathname.includes('bankruptcy'):
            return 'bankruptcy_favicon.png';
        case pathname.includes('work-orders'):
            return 'work_order_favicon.png';
        case pathname.includes('letter-templates'):
            return 'letter_template_favicon.png';
        case pathname.includes('jurisdiction'):
            return 'jurisdiction_favicon.png';
        case pathname.includes('suit'):
            return 'suit_favicon.png';
        default:
            return 'impact_favicon.png';
    }
};

export interface TitleProps {
    title?: {
        text: string;
        icon?: React.ReactNode;
        subtitle?: string;
        isLoading?: boolean;
    };
    tabs?: TabLinkListProps;
    nav?: IItemNav[];
    actions?: React.ReactNode;
    nestedTabs?: React.ReactNode;
    layout?: {
        faviconName?: string;
        tabTitle?: string; // explicit for document.title override
    };
}

const Title = ({
    title,
    tabs,
    nav,
    nestedTabs,
    actions,
    layout
}: TitleProps) => {
    const styles = useTitleStyles();
    const location = useLocation();
    const pathname = location.pathname;

    /**
     * Document title & favicon
     */
    document.title = layout?.tabTitle ?? title?.text ?? 'iMPACT';
    createFaviconLink(layout?.faviconName ?? getFaviconName(pathname));

    return (
        <>
            <Header>
                <div className={styles.row}>
                    {/** Expand this div's width as wide as possible */}
                    <div className={styles.wideColumn}>
                        {title?.icon}
                        <TitleText
                            title={title?.text || ''}
                            isLoading={title?.isLoading ?? false}
                        />
                        <SubtitleText
                            subtitle={title?.subtitle}
                            isLoading={title?.isLoading}
                            hasActions={!!actions}
                        />
                    </div>
                    <div className={styles.column}>
                        <ActionBar
                            isLoading={title?.isLoading ?? false}
                            action={actions}
                        />
                    </div>
                </div>

                <TabNavigation
                    config={tabs?.config || []}
                    iconOnly={tabs?.iconOnly}
                    alertConfig={tabs?.alertConfig}
                />

                <ItemNavigation nav={nav} />
            </Header>

            <NestedTabs nestedTabs={nestedTabs} />
        </>
    );
};

export default Title;
