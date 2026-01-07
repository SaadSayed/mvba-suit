import { makeStyles, shorthands } from '@fluentui/react-components';
import Card from './Card';
import { useStore } from '../../../app/stores/store';
import { observer } from "mobx-react-lite";
const useStyles = makeStyles({
    container: {
         
        display: 'flex'
    }
});

const CardLoader = () => {
    const { layoutStore } = useStore();
    const styles = useStyles();
    const list = [];
    for (let i = 0; i < 2; i++) {
        list.push(<Card key={i} />);
    }

    return (
        <>
            <div
                style={{ width: `${layoutStore.contentDimensions.width - 350}px`}}
                className={styles.container}
            >
               
                {list}
            </div>
        </>
    );
};
export default observer(CardLoader);
