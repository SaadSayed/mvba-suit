import { IBankruptcyAttorney } from "../../interfaces";

export function createSubtitle(attorney: IBankruptcyAttorney | undefined): string {
    return attorney?.name ?? 'New Attorney';
}