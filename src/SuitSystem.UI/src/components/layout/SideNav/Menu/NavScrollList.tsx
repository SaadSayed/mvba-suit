import { makeStyles, TabList } from '@fluentui/react-components';
import NavItemScroll from './NavItemScroll';
import { IListOption } from '../../../../app/interfaces/IListOption';
import { truncateString } from '../../../../app/utilities/text/truncateString';
import { useStore } from '../../../../app/stores/store';
import { observer } from 'mobx-react-lite';

interface IOwnProps {
    currentPosition: string;
    onClick: (position: string) => void;
    scrollContainerId: string;
    menuItems: IListOption[];
    scrollOffset?: number;
}

const navScrollStyles = makeStyles({
    container: {
        paddingLeft: '0px',
        //width: '100%'
    },
    root: {
       // alignItems: 'flex-start',
         display: 'flex',
        justifyContent: 'flex-start'
    }
});

const NaveScrollList = ({
    currentPosition,
    onClick,
    scrollContainerId,
    menuItems,
    scrollOffset
}: IOwnProps) => {
    const styles = navScrollStyles();
    const { layoutStore } = useStore();
    const truncate = layoutStore.fontSize === 'large' ? 15 : layoutStore.fontSize === 'medium' ? 18 : 21;
    return (
        <div className={styles.root}>
            <TabList
                className={styles.container}
                defaultSelectedValue={currentPosition}
                selectedValue={currentPosition}
                vertical
                reserveSelectedTabSpace
                appearance="subtle"
                size="medium"
            >
                {menuItems.map((item) => {
                    return (
                        <NavItemScroll
                            key={item.value}
                            name={item.value}
                            onClick={onClick}
                            currentPosition={currentPosition}
                            scrollContainerId={scrollContainerId}
                            scrollOffset={scrollOffset}
                        >
                            {truncateString(item.label, truncate)}
                        </NavItemScroll>
                    );
                })}
            </TabList>
        </div>
    );
};
export default observer(NaveScrollList);
