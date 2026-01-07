export type ColumnSizingConfig<Id extends string | number = string | number> = {
  fixedWidths?: Partial<Record<Id, number>>;
  flexWeights?: Partial<Record<Id, number>>;
  reserved?: number;
  minFlexWidth?: number;
};

/**
 * Helper to build a sizing config with sensible defaults.
 * Keeps intent centralized and reusable across grids.
 */
export function createSizingPolicy<Id extends string | number>(
  options: ColumnSizingConfig<Id>
): ColumnSizingConfig<Id> {
  return {
    fixedWidths: options.fixedWidths ?? {},
    flexWeights: options.flexWeights ?? {},
    reserved: options.reserved ?? 200,
    minFlexWidth: options.minFlexWidth ?? 80,
  };
}
