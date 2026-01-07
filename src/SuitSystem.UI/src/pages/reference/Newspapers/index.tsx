import Title from '../../../components/layout/Title';
import List from './List';

const Newspapers = () => {
    return (
        <>
            <Title
                title={{ text: 'Newspapers' }}
                layout={{
                    faviconName: 'suit_favicon.png',
                    tabTitle: 'Newspapers'
                }}
            />
            <List />
        </>
    );
};
export default Newspapers;
