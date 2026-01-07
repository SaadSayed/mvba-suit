

/**
 * NOTE: The modern way to do this is crypto.randomUUID()
 * However, this is only supported on HTTPs and in Chrome 93+.
 * IMPACT runs on http. 
 * @returns A random UUID v4 string
 */
export function createId() {
    return "10000000-1000-4000-8000-100000000000".replace(/[018]/g, c =>
      (+c ^ crypto.getRandomValues(new Uint8Array(1))[0] & 15 >> +c / 4).toString(16)
    );
  }