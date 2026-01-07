import { truncateString } from "./truncateString";

export function findAndReplaceUrlsWithMarkdown(text: string): string {
    const urlRegex = /(https?:\/\/[^\s]+)/g;
    return text.replace(urlRegex, (url) => {
        return `[${truncateString(url, 50)}](${url})`;
    });
}