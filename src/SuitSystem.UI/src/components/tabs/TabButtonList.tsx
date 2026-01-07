import { Tab, TabList, Tooltip } from '@fluentui/react-components';

export interface TabButtonConfig {
    value: string;
    name: string;
    icon?: React.ReactNode;
}

interface TabButtonListProps {
    config: TabButtonConfig[];
    iconOnly?: boolean;
    currentValue: string;
    onClick: (value: string) => void;
}

/**
 * Creates a list of TabLinks (Tabs) based on the configuration provided
 * @param props TabButtonConfig
 * @returns
 */
const TabButtonList = (props: TabButtonListProps) => {
    return (
        <>
            <TabList
                defaultSelectedValue={props.currentValue}
                selectedValue={props.currentValue}
                appearance="filled-circular"
            >
                {props.config.map((tab) => (
                    <Tab
                        onClick={() => props.onClick(tab.value)}
                        value={tab.value}
                    >
                        {tab.name}
                    </Tab>
                ))}
            </TabList>
        </>
    );
};
export default TabButtonList;
