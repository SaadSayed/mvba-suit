import { Input, Skeleton, SkeletonItem, SkeletonProps, Toolbar, ToolbarDivider } from '@fluentui/react-components';
import { userGridViewStorage } from '../../app/stores/storage/storage';
import { useGridStyles } from '../DataGrid/styles';
import CaseLoader from './pageTypes/CasePanelLoader';
import { useStore } from '../../app/stores/store';
export enum LoaderType {
    List = 'List',
    Card = 'Card',
    Form = 'Form',
    Spinner = 'Spinner',
    Table = 'Table'
}

export const MenuLoader = (props: Partial<SkeletonProps>) => (
    <Skeleton {...props}>
        <SkeletonItem />
        <br />
        <SkeletonItem />
        <br />
        <SkeletonItem />
        <br />
        <SkeletonItem />
    </Skeleton>
);

const userGridView = userGridViewStorage.get();

const LoadIndicator = () => {
    return (
        <div style={{ padding: '8px' }}>
            <Skeleton>
                <SkeletonItem />
            </Skeleton>
        </div>
    );
};

const Loader = ({ type = LoaderType.List }: { type?: LoaderType }) => {
    const styles = useGridStyles();
    const { layoutStore } = useStore();

    return (
        <>
            {(type === LoaderType.List ||
                type === LoaderType.Card ||
                type === LoaderType.Table) && (
                <div className={styles.toolbarContainer}>
                    <span style={{ float: 'left', marginLeft: '8px' }}>
                        <Input
                            disabled
                            placeholder={'Search ...'}
                            className="search-menu-box"
                        />
                    </span>
                    <Toolbar>
                        <SkeletonItem shape="square" size={24} />
                        <ToolbarDivider />
                        <SkeletonItem shape="square" size={24} />
                    </Toolbar>
                </div>
            )}
            {type === LoaderType.Form && (
                <>
                    <CasePanelLoader />
                </>
            )}
            <div style={{ height: '20px' }} />
            <div style={{ width: `${layoutStore.contentDimensions.width}px`, overflow: 'hidden' }}>
                {type === LoaderType.List && <LoadIndicator />}
                {type === LoaderType.Spinner && <LoadIndicator />}
                {type === LoaderType.Card && <LoadIndicator />}
                {type === LoaderType.Table && <LoadIndicator />}
            </div>
        </>
    );
};
export const GenericLoader = () => <Loader type={LoaderType.Spinner} />;
export const CasePanelLoader = () => <CaseLoader />;
export const ListPageLoader = () => <Loader type={LoaderType.List} />;
export const TablePageLoader = () => <Loader type={LoaderType.List} />;
export const FormPageLoader = () => <Loader type={LoaderType.Form} />;
export const CardPageLoader = () => (
    <Loader
        type={userGridView === 'tableView' ? LoaderType.Table : LoaderType.Card}
    />
);
