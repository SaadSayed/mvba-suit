import { useTitleStyles } from '.';
import TabLinkList, { TabLinkListProps } from '../SideNav/Tab/TabLinkList';

export interface ITitleTabNavigationProps extends TabLinkListProps {}

const TabNavigation = (props: ITitleTabNavigationProps) => {
    const styles = useTitleStyles();
    if (props.config.length === 0) return <></>;
    return (
        <>
            <div className={styles.tabs}>
                <TabLinkList
                    config={props.config}
                    iconOnly={props.iconOnly}
                    alertConfig={props.alertConfig}
                />
            </div>
        </>
    );
};
export default TabNavigation;
