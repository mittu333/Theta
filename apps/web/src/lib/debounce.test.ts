import { describe, it, expect, vi } from "vitest";
import { createDebouncedCallback } from "./debounce";

describe("createDebouncedCallback", () => {
    it("delays invocation until after the debounce window", () => {
        vi.useFakeTimers();
        const spy = vi.fn();
        const debounced = createDebouncedCallback(spy, 400);

        debounced("a");
        debounced("b");

        expect(spy).not.toHaveBeenCalled();
        vi.advanceTimersByTime(399);
        expect(spy).not.toHaveBeenCalled();
        vi.advanceTimersByTime(1);
        expect(spy).toHaveBeenCalledTimes(1);
        expect(spy).toHaveBeenCalledWith("b");

        debounced.cancel();
        vi.useRealTimers();
    });
});
