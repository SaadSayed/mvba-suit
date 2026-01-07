# DataGrid Column Sizing

Shared helpers for computing Fluent UI DataGrid `TableColumnSizingOptions` consistently across lists.

## API

- **createSizingConfig(options)**: Normalizes a `ColumnSizingConfig` with defaults.
  - **fixedWidths**: `{ id: number }` map for fixed `idealWidth` values.
  - **flexWeights**: `{ id: number }` map for proportional flex distribution.
  - **reserved**: Number of pixels reserved for non-content UI (defaults to 200).
  - **minFlexWidth**: Minimum width applied to flex columns (defaults to 80).
  - **constraints**: `{ id: { minWidth?, maxWidth? } }` per-column clamps.
- **calculateColumnSizes(layoutWidth, columns?, config)**: Returns sizing options.
  - Detects present column IDs from `columns` (string or number).
  - Applies fixed widths (with optional clamp), then flex widths by weight.
  - Enforces `minFlexWidth` when no flex space is available.
  - Constraints apply independently per column.
- **presetCompact(options)** / **presetComfortable(options)**: Convenience presets
  - Compact: `reserved=160`, `minFlexWidth=100`
  - Comfortable: `reserved=240`, `minFlexWidth=120`
  
Note: Column IDs should come directly from your `TableColumnDefinition.columnId` values; avoid separate "ColumnIds" lists.

## Usage

```ts
import { calculateColumnSizes, createSizingConfig } from './columnSizing';

const columns = [
  { columnId: 'Name' },
  { columnId: 'Address' },
  { columnId: 'Email' },
];

const sizingConfig = createSizingConfig({
  fixedWidths: { Name: 300 },
  flexWeights: { Address: 1.0, Email: 1.0 },
});

const columnSizingOptions = calculateColumnSizes(
  layoutStore.gridDimensions.width,
  columns,
  sizingConfig
);
```

## Tips

- Prefer PascalCase column IDs for consistency and readability.
- Use your `columns` definitions as the single source of truth for IDs. Configure `fixedWidths`/`flexWeights` using those same IDs.
- You may specify both `fixedWidths` and `flexWeights` for the same ID; the resulting flex calculation will determine the final `idealWidth` and can be clamped via `constraints`.
- Constraints (`minWidth`/`maxWidth`) are applied per column after fixed/flex computation; they do not redistribute excess/deficit to other columns.
- Numeric IDs are supported; keys in the returned sizing object are strings.

## Tests

See [columnSizing.test.ts](./columnSizing.test.ts) for coverage of:
- Fixed vs flex distribution
- Min/Max constraints
- `minFlexWidth` enforcement
- Present column filtering
- Presets (compact/comfortable)
- Numeric IDs and mixed constraints

## Common Recipes

Fixed name; address flex (full width)

```ts
import { calculateColumnSizes, createSizingConfig } from './columnSizing';

const columns = [{ columnId: 'Name' }, { columnId: 'Address' }];
const sizingConfig = createSizingConfig({
  fixedWidths: { Name: 300 },
  flexWeights: { Address: 1.0 },
});

const sizing = calculateColumnSizes(layoutStore.gridDimensions.width, columns, sizingConfig);
```

Uneven flex with constraints

```ts
const columns = [
  { columnId: 'Name' },
  { columnId: 'Address' },
  { columnId: 'Email' },
];

const sizingConfig = createSizingConfig({
  fixedWidths: { Name: 300 },
  flexWeights: { Address: 2.0, Email: 1.0 },
  constraints: { Address: { maxWidth: 250 }, Email: { minWidth: 200 } },
});

const sizing = calculateColumnSizes(layoutStore.gridDimensions.width, columns, sizingConfig);
```

Numeric column IDs

```ts
const columns = [{ columnId: 1 }, { columnId: 2 }];
const sizingConfig = createSizingConfig<number>({
  fixedWidths: { 1: 250 },
  flexWeights: { 2: 1.0 },
});

const sizing = calculateColumnSizes(layoutWidth, columns, sizingConfig);
// Access via string keys: sizing['1'], sizing['2']
```
