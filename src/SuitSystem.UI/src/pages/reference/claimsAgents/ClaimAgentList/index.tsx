import Title from '../../../../components/layout/Title';
import List from './List';

const ClaimAgentList = () => {
    return (
        <>
            <Title 
                title={{
                    text: 'Claims Agents',
                }}
            />
            <List />
        </>
    );
};
export default ClaimAgentList;
