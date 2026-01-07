import Title from '../../../../components/layout/Title';
import List from './List';

const WorkOrderList = () => {
    return (
        <>
            <Title
                title={{
                    text: 'Work Orders'
                }}
                layout={{
                    faviconName: 'work_order_favicon.png'
                }}
            />
            <List />
        </>
    );
};
export default WorkOrderList;
