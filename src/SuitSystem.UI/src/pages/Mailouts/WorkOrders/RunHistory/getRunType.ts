
export function getRunType(runType: string) {
    switch (runType.toLowerCase()) {
    case "first run":
        return "First Run";
    case "re run":
        return "Rerun";
    case "add on":
        return "Add-on";
    case  "test":
        return "Test";
    case  "run":
        return "Run";
    default:
        return runType;
    }
}