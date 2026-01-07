import { Span } from "../Span";
import { TextAreaProps } from "./Form";

export const View = <T, >(props: TextAreaProps<T>) => {
    return (<>
        <Span label={props.viewLabel ?? props.label} name={props.name} />
        <br />
    </>)
}