import { Caption1, Link, Caption1Strong } from '@fluentui/react-components';
import { workOrderHistoryStorage } from '../../../app/stores/storage/storage';
import { useState } from 'react';
import { useMailoutStyles } from '../styles';
import { DocumentIcon } from '../../../components/icons/DocumentIcon';
import PageItemRoute from '../../../components/layout/SideNav/Menu/PageItemRoute';

const WorkOrderSearchHistory = () => {
    const storageList = workOrderHistoryStorage.get();
    const [workOrderList, setWorkOrderList] = useState(storageList);
    const className = useMailoutStyles();

    const handleReset = () => {
        workOrderHistoryStorage.remove();
        setWorkOrderList([]);
    };

    return (
        <div style={{ padding: '0px 10px' }}>
            {workOrderList.reverse().map((history, index) => {
                return (
                    <>
                        <PageItemRoute
                            icon={
                                <DocumentIcon
                                    className={className.workOrderIcon}
                                />
                            }
                            key={index}
                            to={`/mailouts/work-orders/${history.id}`}
                        >
                            {history.title}
                        </PageItemRoute><br />
                    </>
                );
            })}
            <br />
            <Caption1>
                <Link
                    onClick={handleReset}
                    disabled={workOrderList.length === 0}
                >
                    Clear history
                </Link>
            </Caption1>
        </div>
    );
};
export default WorkOrderSearchHistory;
