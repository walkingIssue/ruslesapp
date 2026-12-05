export interface BubbleSize {
  id: string;
  width: number;
  height: number;
}
export interface Placement {
  x: number;
  y: number;
  w: number;
  h: number;
}

function randomFor(id: string): () => number {
  let seed = 2166136261;
  for (const char of id) seed = Math.imul(seed ^ char.charCodeAt(0), 16777619);
  return () => {
    seed = (Math.imul(seed, 1664525) + 1013904223) | 0;
    return (seed >>> 0) / 4294967296;
  };
}

export function separated(a: Placement, b: Placement, gap = 12): boolean {
  return (
    a.x + a.w + gap <= b.x ||
    b.x + b.w + gap <= a.x ||
    a.y + a.h + gap <= b.y ||
    b.y + b.h + gap <= a.y
  );
}

// Pure placement: DOM order remains chronological; pixels are stable per message id.
export function placeBubbles(
  bubbles: BubbleSize[],
  width: number,
  height: number,
): { positions: Placement[]; height: number } {
  const positions: Placement[] = [];
  const baseHeight = Math.max(200, height);
  let bottom = baseHeight;
  for (const bubble of bubbles) {
    const random = randomFor(bubble.id);
    const w = bubble.width,
      h = bubble.height;
    let result: Placement = { x: 8, y: bottom + 12, w, h };
    let found = false;
    for (let band = 0; band <= positions.length + 1 && !found; band++) {
      const availableHeight = Math.max(baseHeight, h + 16) + band * (h + 24);
      for (let attempt = 0; attempt < 80; attempt++) {
        const candidate = {
          x: 8 + Math.floor(random() * Math.max(0, width - w - 16)),
          y: 8 + Math.floor(random() * Math.max(0, availableHeight - h - 16)),
          w,
          h,
        };
        if (positions.every((other) => separated(candidate, other))) {
          result = candidate;
          found = true;
          break;
        }
      }
    }
    positions.push(result);
    bottom = Math.max(bottom, result.y + h + 8);
  }
  return { positions, height: bottom };
}
