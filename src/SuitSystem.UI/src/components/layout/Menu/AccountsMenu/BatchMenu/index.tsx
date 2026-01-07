import { MenuDivider } from '@fluentui/react-components';
import BatchList from './BatchList';
import MoreBatches from './MoreBatches';
import MyBatches from './MyBatches';
import NewBatch from './NewBatch';
import SetDefaultBatch from './SetDefaultBatch';

const BatchMenu = () => {
    return (
        <>
            <MyBatches />
            <NewBatch />
            <SetDefaultBatch />
            {/**
             * 
             *<MenuDivider />
            <BatchList />
            <MoreBatches />
             */}
        </>
    );
};
export default BatchMenu;
