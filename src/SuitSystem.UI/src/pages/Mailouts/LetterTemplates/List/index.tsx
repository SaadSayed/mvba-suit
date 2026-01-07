import Title from '../../../../components/layout/Title';
import List from './List';

const LetterTemplateList = () => {
    return (
        <>
            <Title
                title={{
                    text: 'Letter Templates'
                }}
                layout={{
                    faviconName: 'letter_template_favicon.png'
                }}
            />
            <List />
        </>
    );
};
export default LetterTemplateList;
