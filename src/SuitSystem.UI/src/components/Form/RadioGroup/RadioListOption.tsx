import { Text} from "@fluentui/react-components";
import { IRadioListOption } from "../../../app/interfaces/IRadioListOption";
import { IListOption } from "../../../app/interfaces/IListOption";

export interface Props {
    option: IListOption | IRadioListOption;
}

const radioTypeGaurd = (option: IListOption | IRadioListOption): option is IRadioListOption => {
    return (option as IRadioListOption).header !== undefined;
}

export const RadioListOption = (props: Props) => {
    if (radioTypeGaurd(props.option)) {
    return (<>
        {props.option?.header}
        <br />
        <Text size={200}>
          {props.option?.label}
        </Text>
    </>)
    }
    return <>{props.option?.label}</>
}