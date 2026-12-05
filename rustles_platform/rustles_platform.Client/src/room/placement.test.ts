import assert from "node:assert/strict";
import test from "node:test";
import { placeBubbles, separated } from "./placement";

const bubbles = Array.from({ length: 35 }, (_, index) => ({
  id: `message-${index}`,
  width: 100 + (index % 5) * 30,
  height: 60 + (index % 4) * 25,
}));

for (const width of [360, 1280]) {
  test(`crowded room stays separated and inside ${width}px bounds`, () => {
    const result = placeBubbles(bubbles, width, 500);
    result.positions.forEach((position, index) => {
      assert.ok(position.x >= 8 && position.x + position.w <= width - 8);
      assert.ok(position.y >= 8 && position.y + position.h <= result.height);
      for (const other of result.positions.slice(index + 1))
        assert.ok(separated(position, other));
    });
  });
}

test("appending a message keeps existing positions stable", () => {
  const before = placeBubbles(bubbles.slice(0, 12), 1280, 600).positions;
  const after = placeBubbles(bubbles.slice(0, 13), 1280, 600).positions;
  assert.deepEqual(after.slice(0, 12), before);
});

test("an expanded bubble triggers collision-safe reflow", () => {
  const expanded = bubbles.map((bubble, index) =>
    index === 0 ? { ...bubble, height: 240 } : bubble,
  );
  const result = placeBubbles(expanded, 360, 500);
  assert.ok(
    result.positions
      .slice(1)
      .every((other) => separated(result.positions[0], other)),
  );
});
