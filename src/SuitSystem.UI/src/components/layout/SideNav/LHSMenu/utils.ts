import { MenuContextType } from "./MenuContext";

export function getMenuContextFromPath(path: string): MenuContextType {
    if (path.includes('/bankruptcy')) {
        return 'bankruptcy';
    }
    if (path.includes('/reference')) {
        return 'reference';
    }
    if (path.includes('/suits') || path.includes('clerks') || path.includes('newspapers') || path.includes('coplaintiff')) {
        return 'suits';
    }
    if (path.includes('/reports')) {
        return 'reports';
    }
    if (path.includes('/accounts')) {
        return 'accounts';
    }
    if (path.includes('/mailouts')) {
        return 'mailouts';
    }
    if (path.includes('/holds')) {
        return 'admin';
    }
    if (path.includes('/settings') || path.includes('/notifications')) {
        return 'settings';
    }
    return 'iMPACT';
}