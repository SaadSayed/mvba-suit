import { ToolbarButton, Text } from '@fluentui/react-components';
import { PageChange } from '.';
import { formatNumber } from '../../../app/utilities/strings/formatNumber';

function determinButtonWidth(page: number) {
    if (page < 10) return 32;
    else if (page < 100) return 40;
    else if (page < 1000) return 48;
    else return 56;
}

export const PageButton = ({
    page,
    onPageChange,
    currentPage
}: {
    page: number;
    onPageChange: PageChange;
    currentPage: number;
}) => {
    return (
        <ToolbarButton
            name={`page-${page}`}
            style={{
                minWidth: determinButtonWidth(page),
            }}
            value={page.toString()}
            icon={<Text>{formatNumber(page)}</Text>}
            onClick={() => onPageChange(page)}
            appearance={currentPage === page ? 'primary' : 'subtle'}
        />
    );
};
