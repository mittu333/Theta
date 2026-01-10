export type ExploreFilters = {
    from?: string;
    to?: string;
    start?: string;
    end?: string;
};

export function parseExploreFilters(params: URLSearchParams): ExploreFilters {
    return {
        from: params.get("from") || undefined,
        to: params.get("to") || undefined,
        start: params.get("start") || undefined,
        end: params.get("end") || undefined,
    };
}

export function buildExploreParams(filters: ExploreFilters) {
    const next = new URLSearchParams();
    if (filters.from) next.set("from", filters.from);
    if (filters.to) next.set("to", filters.to);
    if (filters.start) next.set("start", filters.start);
    if (filters.end) next.set("end", filters.end);
    return next;
}
