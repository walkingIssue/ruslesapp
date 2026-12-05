import { placeBubbles } from "./placement";

type RoomLayout = {
  observer: ResizeObserver;
  observed: Set<Element>;
  frame: number;
};
const roomLayouts = new WeakMap<HTMLElement, RoomLayout>();

function arrangeRoom(viewport: HTMLElement): void {
  const field = viewport.querySelector<HTMLElement>(".room-field");
  if (!field || viewport.clientWidth === 0) return;
  const nodes = Array.from(
    field.querySelectorAll<HTMLElement>(".room-message"),
  );
  const result = placeBubbles(
    nodes.map((node) => ({
      id: node.dataset.messageId || "message",
      width: node.offsetWidth,
      height: node.offsetHeight,
    })),
    viewport.clientWidth,
    viewport.clientHeight,
  );
  nodes.forEach((node, index) => {
    node.style.left = `${result.positions[index].x}px`;
    node.style.top = `${result.positions[index].y}px`;
  });
  field.style.height = `${result.height}px`;
}

export function layoutRoom(viewport: HTMLElement | null): void {
  if (!viewport) return;
  let state = roomLayouts.get(viewport);
  if (!state) {
    const schedule = () => {
      const current = roomLayouts.get(viewport);
      if (!current) return;
      cancelAnimationFrame(current.frame);
      current.frame = requestAnimationFrame(() => arrangeRoom(viewport));
    };
    state = {
      observer: new ResizeObserver(schedule),
      observed: new Set(),
      frame: 0,
    };
    roomLayouts.set(viewport, state);
    state.observer.observe(viewport);
  }
  const nodes = new Set(viewport.querySelectorAll(".room-message"));
  for (const old of state.observed)
    if (!nodes.has(old)) state.observer.unobserve(old);
  for (const node of nodes)
    if (!state.observed.has(node)) state.observer.observe(node);
  state.observed = nodes;
  arrangeRoom(viewport);
}

export function disposeRoom(viewport: HTMLElement | null): void {
  if (!viewport) return;
  const state = roomLayouts.get(viewport);
  if (state) {
    state.observer.disconnect();
    cancelAnimationFrame(state.frame);
    roomLayouts.delete(viewport);
  }
}
