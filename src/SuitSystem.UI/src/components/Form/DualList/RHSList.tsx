import { IListOption } from '../../../app/interfaces/IListOption';
import {
    List,
    Text,
    ListItem,
    SelectionItemId
} from '@fluentui/react-components';

export interface IRHSListProps {
    list: IListOption[];
    values: string[];
}

const RHSList = (props: IRHSListProps) => {
    return (
        <>
            {props.list.map(({ label, value }) => {
                if (props.values.includes(value)) {
                    return (
                        <ListItem
                            key={value}
                            value={value}
                            aria-label={label}
                            checkmark={{ 'aria-label': label }}
                        >
                            {label}
                        </ListItem>
                    );
                }
            })}
        </>
    );
};
export default RHSList;
