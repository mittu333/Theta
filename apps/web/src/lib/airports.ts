export const AIRPORTS = [
    { code: "HYD", name: "Hyderabad" },
    { code: "JFK", name: "New York JFK" },
    { code: "DEL", name: "Delhi" },
    { code: "SFO", name: "San Francisco" },
    { code: "BLR", name: "Bengaluru" },
    { code: "BOM", name: "Mumbai" },
    { code: "EWR", name: "Newark" },
    { code: "LHR", name: "London Heathrow" },
    { code: "DXB", name: "Dubai" },
    { code: "LAX", name: "Los Angeles" },
    { code: "SEA", name: "Seattle" },
    { code: "BOS", name: "Boston" },
    { code: "MIA", name: "Miami" },
    { code: "ORD", name: "Chicago O'Hare" },
    { code: "ATL", name: "Atlanta" },
    { code: "CDG", name: "Paris CDG" },
    { code: "FRA", name: "Frankfurt" },
    { code: "SIN", name: "Singapore" },
    { code: "SYD", name: "Sydney" },
    { code: "MEL", name: "Melbourne" }
];

export function filterAirports(query: string) {
    const value = query.trim().toLowerCase();
    if (!value) return AIRPORTS;
    return AIRPORTS.filter(airport =>
        airport.code.toLowerCase().includes(value) ||
        airport.name.toLowerCase().includes(value)
    );
}
