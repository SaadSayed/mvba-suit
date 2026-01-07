import { useTitleStyles } from '.';

export interface INestedTabsProps {
    nestedTabs?: React.ReactNode;
}

const NestedTabs = ({ nestedTabs }: INestedTabsProps) => {
    const styles = useTitleStyles();

    return (
        <>
            <div className={styles.nestedTabs}>{nestedTabs}</div>
        </>
    );
};
export default NestedTabs;
