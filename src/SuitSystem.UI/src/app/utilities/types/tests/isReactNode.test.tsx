import { describe, it, expect } from 'vitest';
import { isReactNode } from '../isReactNode';

describe('isReactNode', () => {
  it('should return true for a valid React element', () => {
    const element = <div>Hello</div>;
    expect(isReactNode(element)).toBe(true);
  });

  it('should return false for a string', () => {
    expect(isReactNode('Hello')).toBe(false);
  });

  it('should return false for a number', () => {
    expect(isReactNode(123)).toBe(false);
  });

  it('should return false for null', () => {
    expect(isReactNode(null)).toBe(false);
  });

  it('should return false for undefined', () => {
    expect(isReactNode(undefined)).toBe(false);
  });

  it('should return false for an object that is not a React element', () => {
    expect(isReactNode({})).toBe(false);
  });

  it('should return false for an array of strings', () => {
    expect(isReactNode(['a', 'b'])).toBe(false);
  });

  it('should return false for an array of React elements', () => {
    const elements = [<span key="1" />, <span key="2" />];
    expect(isReactNode(elements)).toBe(false);
  });
});