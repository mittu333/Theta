import airports from "./airports.json";

export type Airport = {
    code: string;
    city: string;
    country: string;
    name: string;
};

export const AIRPORTS: Airport[] = (airports as Airport[]).filter(airport => airport.code?.length === 3);

const AIRPORT_LOOKUP = new Map(AIRPORTS.map(airport => [airport.code, airport]));

export function filterAirports(query: string) {
    const value = query.trim().toLowerCase();
    if (!value) return AIRPORTS;
    return AIRPORTS.filter(airport => {
        const haystack = `${airport.code} ${airport.city} ${airport.country} ${airport.name}`.toLowerCase();
        return haystack.includes(value);
    });
}

export function isValidAirportCode(code: string) {
    return AIRPORT_LOOKUP.has(code.toUpperCase());
}

export function getAirportByCode(code: string) {
    return AIRPORT_LOOKUP.get(code.toUpperCase());
}

export function formatAirportLabel(airport: Airport) {
    const parts = [airport.city, airport.country].filter(Boolean).join(", ");
    const suffix = parts ? `, ${parts}` : "";
    return `${airport.code} - ${airport.name}${suffix}`;
}

export function extractAirportCodes(query: string, limit = 2) {
    const codes: string[] = [];
    const tokens = query.toUpperCase().match(/[A-Z]{3}/g) || [];
    for (const token of tokens) {
        if (isValidAirportCode(token) && !codes.includes(token)) {
            codes.push(token);
        }
        if (codes.length >= limit) return codes;
    }

    const value = query.trim().toLowerCase();
    if (!value) return codes;

    for (const airport of AIRPORTS) {
        const haystack = `${airport.code} ${airport.city} ${airport.country} ${airport.name}`.toLowerCase();
        if (haystack.includes(value) && !codes.includes(airport.code)) {
            codes.push(airport.code);
        }
        if (codes.length >= limit) break;
    }

    return codes;
}
