import ScrollPaddingSpacer from '../../../../components/layout/SideNav/ScrollPaddingSpacer';
import ViewCard from '../../../../components/ViewCard';
import RequestForm from './ReqeustForm';

const GenerateMassmail = () => {
    return (
        <div>
            <ViewCard  title="Generate Massmail" description="" isForm>
                    <RequestForm />
            </ViewCard>
            <ScrollPaddingSpacer />
        </div>
    );
};
export default GenerateMassmail;
