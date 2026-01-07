import DoubleColumn from '../../../../components/layout/DoubleColumn';
import { Loader } from '../../../../components/layout/SideNav/loaders/Loader';

const DebtorsPanelLoader = () => {
    return (
        <>
            <DoubleColumn
                left={
                    <>
                        <Loader width={200} />
                        <Loader width={300} />
                        <Loader width={150} />
                        <Loader width={100} />
                        <br />

                        <Loader width={250} />
                        <Loader width={300} />
                    </>
                }
                //  rhsTargetPadding={`${targetCasePanelWidth * 0.5}px`}
                right={
                    <>
                        <Loader width={200} />
                        <Loader width={300} />
                        <Loader width={150} />
                        <Loader width={100} />
                        <br />
                        <br />
                        <Loader width={200} />
                        <Loader width={300} />
                        <Loader width={150} />
                        <Loader width={100} />
                        <br />
                    </>
                }
            />
        </>
    );
};
export default DebtorsPanelLoader;
