import Title from '../../../components/layout/Title';
import List from './List';

const Clerks = () => {
    return (
        <>
            <Title
                title={{ text: 'Clerks' }}
                layout={{ faviconName: 'suit_favicon.png', tabTitle: 'Clerks' }}
            />
            <List />
        </>
    );
};
export default Clerks;
