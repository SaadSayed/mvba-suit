import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';

const ScrollPaddingSpacer = () => {
    const { layoutStore } = useStore();

    return (
        <div
            style={{
                height: `${layoutStore.windowDimensions.height - 200}px`
            }}
        />
    );
};
export default observer(ScrollPaddingSpacer);
