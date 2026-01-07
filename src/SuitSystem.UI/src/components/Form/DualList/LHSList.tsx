import { IListOption } from '../../../app/interfaces/IListOption';
import { List, ListItem, SelectionItemId } from '@fluentui/react-components';

export interface ILHSListProps {
    list: IListOption[];
    values: string[];
}

const LHSList = (props: ILHSListProps) => {
    return (
        <>
            {props.list.map(({ label, value }) => {
               // if (!props.values.includes(value)) {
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
            //    }
            })}
        </>
    );
};

export default LHSList;
