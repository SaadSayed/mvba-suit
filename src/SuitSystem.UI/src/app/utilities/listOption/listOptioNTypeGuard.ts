export function listOptionTypeGuard(obj: any) {
    return obj && obj.value !== undefined && obj.label !== undefined;
}