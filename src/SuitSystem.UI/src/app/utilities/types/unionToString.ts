import { isString } from "./isString";

export function unionToString<T>(union: T): string {
    if (isString(union)) {
        return union as string;
    } else {
        // Form defaults sometimes pass undefined until the value is set.
        // In that case, return an empty string.
        return '';
    }
}