export function removeConsecutiveSpaces(input: string) {
    return input.replace(/\s{2,}/g, ' ').trim();
  }
