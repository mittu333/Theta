import { expect, test } from "vitest";
import { buildExploreParams, parseExploreFilters } from "./filters";

test("filters encode and decode", () => {
    const params = buildExploreParams({ from: "SFO", to: "JFK", start: "2026-01-01" });
    const parsed = parseExploreFilters(params);
    expect(parsed.from).toBe("SFO");
    expect(parsed.to).toBe("JFK");
    expect(parsed.start).toBe("2026-01-01");
    expect(parsed.end).toBeUndefined();
});
