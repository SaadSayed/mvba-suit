
export function truncateString(str: string, limit=10) {
    if (str.length > limit) {
      return str.slice(0, limit-3) + '...';
    } else {
      return str;
    }
  }