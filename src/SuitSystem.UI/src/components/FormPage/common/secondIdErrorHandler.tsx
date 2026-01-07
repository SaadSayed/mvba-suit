
import { ICommonPageConfig } from "../types";

export const secondIdErrorHandler = <T extends { id: string }, U extends {}>(props: ICommonPageConfig<T, U>) => {
    if (props.routing?.useSecondId && !props.routing?.setListId) {  
        throw new Error("useSecondId is true, but no second id was provided");
    } else if (!props.routing?.useSecondId && props.routing?.useSecondId) {
        throw new Error("useSecondId is false, but a second id was provided");
    }
}