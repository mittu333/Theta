import { expect, test } from "vitest";
import { loginSchema, profileSchema, tripSchema } from "./schemas";

test("login schema requires email and password", () => {
    expect(() => loginSchema.parse({ email: "user@test.com", password: "secret12" })).not.toThrow();
    expect(() => loginSchema.parse({ email: "bad", password: "123" })).toThrow();
});

test("trip schema requires IATA and date", () => {
    expect(() => tripSchema.parse({ fromAirport: "SFO", toAirport: "JFK", date: "2026-01-01", offerAmount: 50 })).not.toThrow();
    expect(() => tripSchema.parse({ fromAirport: "SF", toAirport: "JFK", date: "", offerAmount: 0 })).toThrow();
});

test("profile schema requires display name, age range, and languages", () => {
    expect(() => profileSchema.parse({ displayName: "Traveler", ageRange: "26-35", languages: ["English"] })).not.toThrow();
    expect(() => profileSchema.parse({ displayName: "", ageRange: "", languages: [] })).toThrow();
});
