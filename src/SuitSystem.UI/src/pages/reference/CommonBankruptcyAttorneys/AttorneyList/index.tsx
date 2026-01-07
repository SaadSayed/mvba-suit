import Title from '../../../../components/layout/Title';
import List from './List';

const AttorneyList = () => {
    return (
        <>
            <Title
                title={{
                    text: 'Common Attorneys'
                }}
            />
            <List />
        </>
    );
};
export default AttorneyList;
