import { describe, it, expect } from "vitest";
import { filterAirports, isValidAirportCode } from "./airports";

describe("filterAirports", () => {
    it("returns matching airports by code or name", () => {
        const results = filterAirports("hyd");
        expect(results.some(item => item.code === "HYD")).toBe(true);

        const nameResults = filterAirports("frankfurt");
        expect(nameResults.some(item => item.code === "FRA")).toBe(true);
    });

    it("validates airport codes", () => {
        expect(isValidAirportCode("JFK")).toBe(true);
        expect(isValidAirportCode("ZZZ")).toBe(false);
    });
});
