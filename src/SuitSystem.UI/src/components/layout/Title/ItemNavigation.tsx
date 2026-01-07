import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { useTitleStyles } from '.';
import ItemNav, { IItemNav } from '../ItemNav';

export interface ITitleItemNavigationProps {
    nav?: IItemNav[];
}

const ItemNavigation = (props: ITitleItemNavigationProps) => {
    const styles = useTitleStyles();

    if (!props.nav || props.nav.length === 0) {
        return <></>;
    }

    return (
        <>
            <div className={styles.itemNav}>
                <ItemNav items={props.nav} />
            </div>
        </>
    );
};
export default ItemNavigation;
