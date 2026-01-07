import { Skeleton } from '@fluentui/react-components';
import DoubleColumn from '../../../../components/layout/DoubleColumn';
import { Loader } from '../../../../components/layout/SideNav/loaders/Loader';

const CaseDetailsLoader = () => {
    return (
        <>
            <Skeleton aria-label="Loading Content">
                <Loader width={600} />
                <br />
                <br />
                <DoubleColumn
                    left={
                        <>
                            <Loader width={200} />
                            <Loader width={300} />
                            <Loader width={100} />
                            <Loader width={80} />
                            <br />
                            <br />
                        </>
                    }
                    alignRight
                    right={
                        <>
                            <Loader width={150} />
                            <Loader width={300} />
                        </>
                    }
                />
                <Loader width={400} />
            </Skeleton>
        </>
    );
};
export default CaseDetailsLoader;
