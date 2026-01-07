
export function  camelCaseToWords(s: string) {
    const result = s.replace(/([A-Z])/g, ' $1');
    const finalResult = result.charAt(0).toUpperCase() + result.slice(1)
    return finalResult.trim();
  }