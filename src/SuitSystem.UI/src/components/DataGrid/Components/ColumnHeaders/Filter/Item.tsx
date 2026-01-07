import { ListItem } from "@fluentui/react-components";
import { IListOption } from "../../../../../app/interfaces/IListOption";

interface IOwnProps {
    item: IListOption;
}


export const Item = (props: IOwnProps) => {
    return (
        <ListItem
            key={props.item.value}
            value={props.item.value}
            aria-label={props.item.label}
            checkmark={{ "aria-label": props.item.label }}
        >
            {props.item.label}
        </ListItem>
    );
};
