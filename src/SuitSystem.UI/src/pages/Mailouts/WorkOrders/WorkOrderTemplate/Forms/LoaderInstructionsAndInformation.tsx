import { Skeleton } from '@fluentui/react-components';
import Form from '../../../../../components/Form';
import DoubleColumn from '../../../../../components/layout/DoubleColumn';
import { StaticSpanInstructionsAndInformationKeys } from './validation';
import { Loader } from '../../../../../components/layout/SideNav/loaders/Loader';

const LoaderInstructionsAndInformation = () => {
    return (
        <>
            <Skeleton aria-label="Loading Content">
                <DoubleColumn
                    left={
                        <>
                            <Form.SubHeading text="Instructions and Information" />
                            <Loader width={300} />
                            <Loader width={200} />
                            <Loader width={150} />
                            <Loader width={180} />
                            <Loader width={280} />
                            <Loader width={150} />
                            <Loader width={200} />
                        </>
                    }
                    right={
                        <>
                            <Form.SubHeading text="Mass Mailing Contact" />
                            <Loader width={280} />
                            <Loader width={300} />
                            <Loader width={200} />
                            <Loader width={210} />
                            <Loader width={202} />
                        </>
                    }
                />
            </Skeleton>
        </>
    );
};
export default LoaderInstructionsAndInformation;
