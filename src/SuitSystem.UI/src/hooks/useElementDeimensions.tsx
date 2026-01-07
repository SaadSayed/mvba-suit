import { useState, useEffect, RefObject } from 'react';

export type DimensionState = {
  width: number;
  height: number;
  top: number;
};

type UseElementDimensionsReturn = DimensionState;

export const useElementDimensions = (ref: RefObject<HTMLElement>): UseElementDimensionsReturn => {
  const [dimensions, setDimensions] = useState<DimensionState>({ width:  0, height:  0, top: 0});

  useEffect(() => {
    const handleResize = () => {
      if (ref.current) {
        const rect = ref.current.getBoundingClientRect();
        setDimensions({ width: rect.width, height: rect.height, top: rect.top,  });
      }
    };

    handleResize(); // Initial dimensions
    window.addEventListener('resize', handleResize);
    window.addEventListener('mousewheel', handleResize);
    window.addEventListener('scroll', handleResize);
    window.addEventListener('touchmove', handleResize);

    // Cleanup event listener
    return () => {
      window.removeEventListener('resize', handleResize);
      window.removeEventListener('mousewheel', handleResize); 
      window.removeEventListener('scroll', handleResize); 
      window.removeEventListener('touchmove', handleResize);
    };
  }, [ref]);

  return dimensions;
};
