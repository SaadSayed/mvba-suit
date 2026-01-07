import { describe, it, expect } from 'vitest';
import {
  calculateColumnSizes,
  createSizingConfig,
  presetCompact,
  presetComfortable,
} from '../columnSizing';

function cols(ids: Array<string | number>): Array<{ columnId: string | number }> {
  return ids.map((id) => ({ columnId: id }));
}

describe('calculateColumnSizes', () => {
  it('returns fixed widths and distributes flex proportionally', () => {
    const layoutWidth = 1000;
    const columns = cols(['Name', 'Address', 'Email']);
    const config = createSizingConfig({
      fixedWidths: { Name: 300 },
      flexWeights: { Address: 1.0, Email: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // availableForFlex = 1000 - 300 - reserved(200) = 500
    // Equal weights -> 250 each
    expect(sizing['Name']?.idealWidth).toBe(300);
    expect(sizing['Address']?.idealWidth).toBe(250);
    expect(sizing['Email']?.idealWidth).toBe(250);
  });

  it('applies min/max constraints to both fixed and flex widths', () => {
    const layoutWidth = 900;
    const columns = cols(['Name', 'Address']);
    const config = createSizingConfig({
      fixedWidths: { Name: 300 },
      flexWeights: { Address: 1.0 },
      constraints: {
        Name: { minWidth: 320 },
        Address: { maxWidth: 220 },
      },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // Fixed is clamped to minWidth
    expect(sizing['Name']?.idealWidth).toBe(320);

    // availableForFlex = 900 - 320 - 200 = 380 -> base 380
    // Flex is clamped to maxWidth
    expect(sizing['Address']?.idealWidth).toBe(220);
  });

  it('enforces minFlexWidth when no flex space is available', () => {
    const layoutWidth = 1000;
    const columns = cols(['Name', 'Address']);
    const config = createSizingConfig({
      fixedWidths: { Name: 920 },
      flexWeights: { Address: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // availableForFlex = max(0, 1000 - 920 - 200) = 0 -> flex should be at least minFlexWidth (80)
    expect(sizing['Address']?.idealWidth).toBe(80);
  });

  it('filters by provided columns; excludes non-present ids', () => {
    const layoutWidth = 800;
    const columns = cols(['Address']);
    const config = createSizingConfig({
      fixedWidths: { Name: 300 },
      flexWeights: { Address: 1.0, Email: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    expect(sizing['Name']).toBeUndefined();
    expect(sizing['Email']).toBeUndefined();
    expect(sizing['Address']?.idealWidth).toBeGreaterThan(0);
  });

  it('works without columns; uses keys from config', () => {
    const layoutWidth = 700;
    const config = createSizingConfig({
      fixedWidths: { A: 200 },
      flexWeights: { B: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, undefined, config);

    expect(sizing['A']?.idealWidth).toBe(200);
    // availableForFlex = 700 - 200 - 200 = 300 -> B gets 300
    expect(sizing['B']?.idealWidth).toBe(300);
  });

  it('handles numeric column ids by matching present ids', () => {
    const layoutWidth = 600;
    const columns = cols([1, 2]);
    const config = createSizingConfig<number>({
      fixedWidths: { 1: 250 },
      flexWeights: { 2: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // Keys in result are strings (object keys), so check via String(id)
    expect(sizing['1']?.idealWidth).toBe(250);
    // availableForFlex = 600 - 250 - 200 = 150 -> '2' gets 150 (>= minFlexWidth of 80)
    expect(sizing['2']?.idealWidth).toBe(150);
  });

  it('respects presets for reserved and minFlexWidth (compact)', () => {
    const layoutWidth = 700;
    const config = presetCompact({
      fixedWidths: { A: 200 },
      flexWeights: { B: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, undefined, config);

    // compact reserved defaults to 160; minFlexWidth 100
    // availableForFlex = 700 - 200 - 160 = 340
    expect(sizing['B']?.idealWidth).toBe(340);
  });

  it('respects presets for reserved and minFlexWidth (comfortable)', () => {
    const layoutWidth = 700;
    const config = presetComfortable({
      fixedWidths: { A: 200 },
      flexWeights: { B: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, undefined, config);

    // comfortable reserved defaults to 240; minFlexWidth 120
    // availableForFlex = 700 - 200 - 240 = 260
    expect(sizing['B']?.idealWidth).toBe(260);
  });

  it('handles zero layout width by clamping flex to minFlexWidth', () => {
    const layoutWidth = 0;
    const columns = cols(['Name', 'Address']);
    const config = createSizingConfig({
      fixedWidths: { Name: 300 },
      flexWeights: { Address: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // No flex space -> Address gets default minFlexWidth (80)
    expect(sizing['Name']?.idealWidth).toBe(300);
    expect(sizing['Address']?.idealWidth).toBe(80);
  });

  it('supports overlapping constraints (min > max) by clamping to max', () => {
    const layoutWidth = 1000;
    const columns = cols(['A']);
    const config = createSizingConfig({
      flexWeights: { A: 1.0 },
      constraints: { A: { minWidth: 600, maxWidth: 550 } },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // availableForFlex = 1000 - reserved(200) = 800 -> base 800; clamp to maxWidth 550
    expect(sizing['A']?.idealWidth).toBe(550);
  });

  it('flex weights override fixed when both configured for same id', () => {
    const layoutWidth = 1000;
    const columns = cols(['X']);
    const config = createSizingConfig({
      fixedWidths: { X: 300 },
      flexWeights: { X: 1.0 },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // totalFixed = 300; availableForFlex = 1000 - 300 - 200 = 500 -> X gets 500 (flex overrides fixed)
    expect(sizing['X']?.idealWidth).toBe(500);
  });

  it('respects custom reserved and minFlexWidth in config', () => {
    const layoutWidth = 600;
    const columns = cols(['A', 'B']);
    const config = createSizingConfig({
      fixedWidths: { A: 300 },
      flexWeights: { B: 1.0 },
      reserved: 250,
      minFlexWidth: 120,
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // availableForFlex = 600 - 300 - 250 = 50 -> clamp up to minFlexWidth(120)
    expect(sizing['B']?.idealWidth).toBe(120);
  });

  it('applies constraints for numeric ids', () => {
    const layoutWidth = 600;
    const columns = cols([1, 2]);
    const config = createSizingConfig<number>({
      fixedWidths: { 1: 250 },
      flexWeights: { 2: 1.0 },
      constraints: { 2: { minWidth: 140 } },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // availableForFlex = 600 - 250 - 200 = 150 -> '2' gets 150, satisfying minWidth
    expect(sizing['1']?.idealWidth).toBe(250);
    expect(sizing['2']?.idealWidth).toBe(150);
  });

  it('distributes uneven flex weights and applies per-column constraints', () => {
    const layoutWidth = 1000;
    const columns = cols(['Name', 'Address', 'Email']);
    const config = createSizingConfig({
      fixedWidths: { Name: 300 },
      flexWeights: { Address: 2.0, Email: 1.0 },
      constraints: { Address: { maxWidth: 250 } },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // availableForFlex = 1000 - 300 - 200 = 500
    // Address weight 2/3 -> base ~333 -> clamp to max 250
    // Email weight 1/3 -> base ~166
    expect(sizing['Name']?.idealWidth).toBe(300);
    expect(sizing['Address']?.idealWidth).toBe(250);
    expect(sizing['Email']?.idealWidth).toBe(166);
  });

  it('applies mixed constraints across flex columns independently', () => {
    const layoutWidth = 1000;
    const columns = cols(['Name', 'Address', 'Email']);
    const config = createSizingConfig({
      fixedWidths: { Name: 300 },
      flexWeights: { Address: 2.0, Email: 1.0 },
      constraints: { Address: { maxWidth: 250 }, Email: { minWidth: 200 } },
    });

    const sizing = calculateColumnSizes(layoutWidth, columns, config);

    // availableForFlex = 500; Address base ~333 -> clamp to 250; Email base ~166 -> clamp up to 200
    expect(sizing['Name']?.idealWidth).toBe(300);
    expect(sizing['Address']?.idealWidth).toBe(250);
    expect(sizing['Email']?.idealWidth).toBe(200);
  });
});
