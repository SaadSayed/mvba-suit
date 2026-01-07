/**
 * Column sizing helpers for Fluent UI DataGrid.
 * See README for usage, presets, and examples:
 * components/DataGrid/README.md
 */
import { TableColumnSizingOptions } from '@fluentui/react-components';

export type ColumnSizingConfig<Id extends string | number = string | number> = {
  fixedWidths?: Partial<Record<Id, number>>;
  flexWeights?: Partial<Record<Id, number>>;
  reserved?: number;
  minFlexWidth?: number;
  constraints?: Partial<Record<Id, { minWidth?: number; maxWidth?: number }>>;
};

export function createSizingConfig<Id extends string | number>(
  options: ColumnSizingConfig<Id>
): ColumnSizingConfig<Id> {
  return {
    fixedWidths: options.fixedWidths ?? {},
    flexWeights: options.flexWeights ?? {},
    reserved: options.reserved ?? 200,
    minFlexWidth: options.minFlexWidth ?? 80,
    constraints: options.constraints ?? {},
  };
}

export function presetCompact<Id extends string | number>(
  options: ColumnSizingConfig<Id>
): ColumnSizingConfig<Id> {
  return createSizingConfig({
    ...options,
    reserved: options.reserved ?? 160,
    minFlexWidth: options.minFlexWidth ?? 100,
  });
}

export function presetComfortable<Id extends string | number>(
  options: ColumnSizingConfig<Id>
): ColumnSizingConfig<Id> {
  return createSizingConfig({
    ...options,
    reserved: options.reserved ?? 240,
    minFlexWidth: options.minFlexWidth ?? 120,
  });
}

// Deprecated: defineColumnIds removed. Use TableColumnDefinition.columnId directly.

function clamp(width: number, min?: number, max?: number) {
  if (min != null) width = Math.max(width, min);
  if (max != null) width = Math.min(width, max);
  return width;
}

export function calculateColumnSizes<Id extends string | number>(
  layoutWidth: number,
  columns?: Array<{ columnId: string | number }>,
  config: ColumnSizingConfig<Id> = {}
): TableColumnSizingOptions {
  const fixed = (config.fixedWidths ?? {}) as Record<string, number>;
  const flexWeights = (config.flexWeights ?? {}) as Record<string, number>;
  const reserved = config.reserved ?? 200;
  const minFlexWidth = config.minFlexWidth ?? 80;
  const constraints = (config.constraints ?? {}) as Record<string, { minWidth?: number; maxWidth?: number }>;

  const presentIds = (columns?.map((c) => String(c.columnId)) ?? [
    ...Object.keys(fixed),
    ...Object.keys(flexWeights),
  ]);

  const totalFixed = Object.entries(fixed)
    .filter(([id]) => presentIds.includes(id))
    .reduce((sum, [, w]) => sum + w, 0);

  const availableForFlex = Math.max(0, layoutWidth - totalFixed - reserved);

  const presentFlexEntries = Object.entries(flexWeights).filter(([id]) =>
    presentIds.includes(id)
  );
  const totalWeight = presentFlexEntries.reduce((sum, [, w]) => sum + w, 0);

  const sizing: TableColumnSizingOptions = {};

  // Fixed widths with optional constraints clamp
  for (const [id, width] of Object.entries(fixed)) {
    if (!presentIds.includes(id)) continue;
    const { minWidth, maxWidth } = constraints[id] ?? {};
    sizing[id] = { idealWidth: clamp(width, minWidth, maxWidth) };
  }

  // Flex widths proportionally distributed with minimums and optional constraints
  for (const [id, weight] of presentFlexEntries) {
    const base = totalWeight > 0 ? Math.floor(availableForFlex * (weight / totalWeight)) : minFlexWidth;
    const { minWidth, maxWidth } = constraints[id] ?? {};
    const w = clamp(Math.max(minFlexWidth, base), minWidth, maxWidth);
    sizing[id] = { ...(sizing[id] ?? {}), idealWidth: w };
  }

  return sizing;
}
