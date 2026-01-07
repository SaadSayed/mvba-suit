import Title from '../../../components/layout/Title';
import List from './List';

const CoPlaintiffs = () => {
    return (
        <>
            <Title
                title={{ text: 'Co-Plaintiffs' }}
                layout={{
                    faviconName: 'suit_favicon.png',
                    tabTitle: 'Co-Plaintiffs'
                }}
            />
            <List />
        </>
    );
};
export default CoPlaintiffs;
