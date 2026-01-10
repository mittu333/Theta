"use client";

import { useMemo, useEffect, useRef, useState, type KeyboardEvent } from "react";
import { useInfiniteQuery, useQuery } from "@tanstack/react-query";
import { useRouter, useSearchParams } from "next/navigation";
import Link from "next/link";
import { motion } from "framer-motion";
import { fetchFromApi } from "@/lib/api";
import { buildExploreParams, parseExploreFilters } from "@/lib/filters";
import { filterAirports, formatAirportLabel, getAirportByCode, isValidAirportCode } from "@/lib/airports";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { useAuth } from "@/contexts/AuthContext";

const PAGE_SIZE = 25;
const SORT_OPTIONS = [
    { value: "match", label: "Best match" },
    { value: "recent", label: "Most recent" }
];

export default function ExplorePage() {
    const router = useRouter();
    const params = useSearchParams();
    const { user } = useAuth();
    const loadMoreRef = useRef<HTMLDivElement | null>(null);
    const initialFilters = useMemo(() => parseExploreFilters(params), [params]);
    const [localFilters, setLocalFilters] = useState({
        from: initialFilters.from ?? "",
        to: initialFilters.to ?? "",
        start: initialFilters.start ?? "",
        end: initialFilters.end ?? ""
    });
    const [sort, setSort] = useState(params.get("sort") ?? "match");
    const [openTripId, setOpenTripId] = useState<number | null>(null);

    const filters = useMemo(() => {
        return parseExploreFilters(params);
    }, [params]);

    useEffect(() => {
        setLocalFilters({
            from: filters.from ?? "",
            to: filters.to ?? "",
            start: filters.start ?? "",
            end: filters.end ?? ""
        });
        setSort(params.get("sort") ?? "match");
    }, [filters, params]);

    const applyFilters = (immediate?: boolean) => {
        const next = buildExploreParams({
            from: localFilters.from || undefined,
            to: localFilters.to || undefined,
            start: localFilters.start || undefined,
            end: localFilters.end || undefined
        });
        if (sort) next.set("sort", sort);
        router.push(`/explore?${next.toString()}`);
    };

    useEffect(() => {
        const timer = setTimeout(() => applyFilters(true), 400);
        return () => clearTimeout(timer);
    }, [localFilters, sort]);

    const { data, isLoading, hasNextPage, fetchNextPage, isFetchingNextPage, isError, refetch } = useInfiniteQuery({
        queryKey: ["public-trips", filters, sort],
        queryFn: ({ pageParam = 1 }) => {
            const search = buildExploreParams({
                from: filters.from || undefined,
                to: filters.to || undefined,
                start: filters.start || undefined,
                end: filters.end || undefined
            });
            search.set("page", String(pageParam));
            search.set("pageSize", String(PAGE_SIZE));
            search.set("sort", sort);
            return fetchFromApi(`/v1/trips/public?${search.toString()}`);
        },
        getNextPageParam: (lastPage, pages) => {
            if (!lastPage || lastPage.items.length < PAGE_SIZE) return undefined;
            return pages.length + 1;
        }
    });

    useEffect(() => {
        if (!loadMoreRef.current) return;
        const observer = new IntersectionObserver(entries => {
            if (entries[0].isIntersecting && hasNextPage && !isFetchingNextPage) {
                fetchNextPage();
            }
        }, { rootMargin: "200px" });
        observer.observe(loadMoreRef.current);
        return () => observer.disconnect();
    }, [hasNextPage, isFetchingNextPage, fetchNextPage]);

    const updateLocalFilter = (key: "from" | "to" | "start" | "end", value: string) => {
        setLocalFilters(prev => ({ ...prev, [key]: value }));
    };

    const handleReset = () => {
        setLocalFilters({ from: "", to: "", start: "", end: "" });
        setSort("match");
        router.push("/explore");
    };

    const handleCta = (path: string) => {
        if (!user) {
            router.push(`/auth/login?redirect=${encodeURIComponent(path)}`);
            return;
        }
        router.push(path);
    };

    const trips = data?.pages.flatMap(page => page.items) ?? [];
    const total = data?.pages?.[0]?.total ?? 0;
    const showEmpty = !isLoading && trips.length === 0;
    const hasFilters = Boolean(filters.from || filters.to || filters.start || filters.end);

    const { data: stats } = useQuery({
        queryKey: ["explore-stats"],
        queryFn: () => fetchFromApi("/v1/explore/stats")
    });

    const formatDate = (value: string) => {
        const date = new Date(value);
        return date.toLocaleDateString(undefined, { month: "short", day: "numeric" });
    };

    const formatPosted = (value?: string) => {
        if (!value) return "Posted recently";
        const date = new Date(value);
        return `Posted ${date.toLocaleDateString(undefined, { month: "short", day: "numeric" })}`;
    };

    return (
        <div className="min-h-screen bg-slate-950 text-white">
            <header className="relative overflow-hidden">
                <div className="absolute inset-0 bg-[radial-gradient(circle_at_top,_rgba(59,130,246,0.35),_transparent_60%)]" />
                <div className="absolute inset-0 bg-[url('/patterns/travel-grid.svg')] opacity-40" />
                <div className="relative z-10">
                    <div className="container py-6 flex items-center justify-between gap-4">
                        <Link href="/" className="font-bold text-xl tracking-tight">THETA</Link>
                        <div className="flex gap-2">
                            <Button variant="ghost" onClick={() => handleCta("/app/trips/new")}>I need help</Button>
                            <Button onClick={() => handleCta("/app")}>I can help</Button>
                        </div>
                    </div>

                    <div className="container pb-10">
                        <div className="max-w-3xl space-y-6">
                            <div className="space-y-3">
                                <h1 className="text-4xl md:text-5xl font-semibold tracking-tight">
                                    Find a trusted travel companion - before you log in.
                                </h1>
                                <p className="text-base text-slate-200/80">
                                    Browse real trips, propose help, and unlock chat only when a match is accepted.
                                </p>
                            </div>
                            <div className="grid gap-3 text-sm text-slate-200/80 md:grid-cols-3">
                                <div className="flex items-center gap-2">
                                    <span className="h-2 w-2 rounded-full bg-emerald-400" />
                                    Privacy-first: contact details hidden
                                </div>
                                <div className="flex items-center gap-2">
                                    <span className="h-2 w-2 rounded-full bg-emerald-400" />
                                    Moderated chat: links and contact sharing blocked
                                </div>
                                <div className="flex items-center gap-2">
                                    <span className="h-2 w-2 rounded-full bg-emerald-400" />
                                    Verification ready: ID checks and trust scores
                                </div>
                            </div>
                        </div>

                        <Card className="mt-8 border border-slate-800/50 bg-slate-900/70 backdrop-blur">
                            <CardContent className="p-4 md:p-6">
                                <div className="grid gap-3 md:grid-cols-[1.1fr_1.1fr_1fr_1fr_auto]">
                                    <AirportAutocomplete
                                        label="From airport"
                                        value={localFilters.from}
                                        onChange={value => updateLocalFilter("from", value)}
                                        className="bg-slate-950/70 border-slate-800 text-white"
                                    />
                                    <AirportAutocomplete
                                        label="To airport"
                                        value={localFilters.to}
                                        onChange={value => updateLocalFilter("to", value)}
                                        className="bg-slate-950/70 border-slate-800 text-white"
                                    />
                                    <Input
                                        aria-label="Start date"
                                        type="date"
                                        value={localFilters.start}
                                        onChange={e => updateLocalFilter("start", e.target.value)}
                                        className="bg-slate-950/70 border-slate-800 text-white"
                                    />
                                    <Input
                                        aria-label="End date"
                                        type="date"
                                        value={localFilters.end}
                                        onChange={e => updateLocalFilter("end", e.target.value)}
                                        className="bg-slate-950/70 border-slate-800 text-white"
                                    />
                                    <Button className="h-10" onClick={() => applyFilters(true)}>
                                        Search
                                    </Button>
                                </div>
                                <div className="mt-3 flex flex-wrap items-center gap-2 text-xs text-slate-200/80">
                                    {localFilters.from && <Chip label={`From ${localFilters.from}`} onClear={() => updateLocalFilter("from", "")} />}
                                    {localFilters.to && <Chip label={`To ${localFilters.to}`} onClear={() => updateLocalFilter("to", "")} />}
                                    {localFilters.start && <Chip label={`Start ${localFilters.start}`} onClear={() => updateLocalFilter("start", "")} />}
                                    {localFilters.end && <Chip label={`End ${localFilters.end}`} onClear={() => updateLocalFilter("end", "")} />}
                                    {hasFilters && (
                                        <Button variant="ghost" size="sm" onClick={handleReset}>
                                            Reset all
                                        </Button>
                                    )}
                                </div>
                            </CardContent>
                        </Card>
                    </div>
                </div>
            </header>

            <main className="bg-slate-50 text-slate-950">
                <div className="container py-10 grid gap-6 lg:grid-cols-[minmax(0,1fr)_320px]">
                    <section className="space-y-6">
                        <div className="flex flex-wrap items-center justify-between gap-3">
                            <div>
                                <p className="text-sm text-slate-500">Showing {trips.length} of {total.toLocaleString()} trips</p>
                                <h2 className="text-2xl font-semibold">Trips ready for companions</h2>
                            </div>
                            <div className="flex items-center gap-2 text-sm text-slate-600">
                                <span>Sorted by</span>
                                <select
                                    value={sort}
                                    onChange={e => setSort(e.target.value)}
                                    aria-label="Sort trips"
                                    className="rounded-md border border-slate-200 bg-white px-3 py-1.5 text-sm"
                                >
                                    {SORT_OPTIONS.map(option => (
                                        <option key={option.value} value={option.value}>{option.label}</option>
                                    ))}
                                </select>
                            </div>
                        </div>

                        {isError && (
                            <Card className="border border-red-200 bg-red-50">
                                <CardContent className="py-6 flex items-center justify-between">
                                    <span className="text-sm text-red-700">We could not load trips right now.</span>
                                    <Button variant="outline" onClick={() => refetch()}>Retry</Button>
                                </CardContent>
                            </Card>
                        )}

                        {isLoading ? (
                            <div className="grid gap-4 md:grid-cols-2">
                                {Array.from({ length: 6 }).map((_, i) => (
                                    <div key={i} className="h-48 rounded-2xl bg-slate-100 animate-pulse" />
                                ))}
                            </div>
                        ) : showEmpty ? (
                            <Card className="rounded-2xl border-dashed">
                                <CardContent className="py-10 space-y-6 text-center">
                                    <div className="space-y-2">
                                        <h2 className="text-xl font-semibold">No trips match these filters</h2>
                                        <p className="text-sm text-muted-foreground">Expand the date range or explore popular routes.</p>
                                    </div>
                                    <div className="flex flex-wrap justify-center gap-3">
                                        <Button variant="outline" onClick={handleReset}>Clear filters</Button>
                                        <Button variant="secondary" onClick={() => updateLocalFilter("start", "")}>Expand date range</Button>
                                        <Button onClick={() => router.push("/explore")}>See all trips</Button>
                                    </div>
                                    <div className="flex flex-wrap justify-center gap-2">
                                        {stats?.popularRoutes?.map((route: any) => (
                                            <button
                                                key={`${route.fromAirport}-${route.toAirport}`}
                                                onClick={() => {
                                                    setLocalFilters(prev => ({
                                                        ...prev,
                                                        from: route.fromAirport,
                                                        to: route.toAirport
                                                    }));
                                                }}
                                                className="text-xs bg-muted px-3 py-1 rounded-full hover:bg-muted/70 transition"
                                            >
                                                {route.fromAirport} -> {route.toAirport} ({route.count})
                                            </button>
                                        ))}
                                    </div>
                                </CardContent>
                            </Card>
                        ) : (
                            <motion.div
                                initial={{ opacity: 0, y: 12 }}
                                animate={{ opacity: 1, y: 0 }}
                                transition={{ duration: 0.35 }}
                                className="grid gap-4 md:grid-cols-2"
                            >
                                {trips.slice(0, 100).map((trip: any) => (
                                    <Card key={trip.tripId} data-testid="trip-card" className="rounded-2xl shadow-sm border-border/60">
                                        <CardHeader className="space-y-3">
                                            <div className="flex items-center justify-between text-xs text-muted-foreground">
                                                <span>{formatPosted(trip.postedAt)}</span>
                                                <Badge variant="accent">{trip.travelerPublicBadge}</Badge>
                                            </div>
                                            <CardTitle className="text-xl">
                                                {trip.fromAirport} -> {trip.toAirport}
                                            </CardTitle>
                                            <div className="flex flex-wrap gap-2 text-xs text-muted-foreground">
                                                <Badge variant="secondary">
                                                    {formatDate(trip.windowStart)} – {formatDate(trip.windowEnd)}
                                                </Badge>
                                                <Badge variant="outline">Trust {trip.trustScoreRange}</Badge>
                                                {trip.needsTags.map((tag: string) => (
                                                    <Badge key={tag} variant="outline">{tag}</Badge>
                                                ))}
                                            </div>
                                        </CardHeader>
                                        <CardContent className="space-y-4 text-sm text-muted-foreground">
                                            <p>Safe preview only. Full details unlocked after match.</p>
                                            <div className="flex gap-2">
                                                <Button size="sm" onClick={() => handleCta(`/app/trips/${trip.tripId}`)}>
                                                    I can help
                                                </Button>
                                                <Button size="sm" variant="outline" onClick={() => setOpenTripId(openTripId === trip.tripId ? null : trip.tripId)}>
                                                    Details
                                                </Button>
                                            </div>
                                            {openTripId === trip.tripId && (
                                                <div className="rounded-xl border border-slate-200 bg-slate-50 p-3 text-xs text-slate-600">
                                                    <p>Traveler badge: {trip.travelerPublicBadge}</p>
                                                    <p>Trust range: {trip.trustScoreRange}</p>
                                                    <p>Needs: {trip.needsTags.join(", ")}</p>
                                                </div>
                                            )}
                                        </CardContent>
                                    </Card>
                                ))}
                            </motion.div>
                        )}

                        <div ref={loadMoreRef} />
                        {isFetchingNextPage && (
                            <div className="h-24 rounded-2xl bg-slate-100 animate-pulse" />
                        )}
                    </section>

                    <aside className="space-y-6">
                        <Card className="rounded-2xl border-slate-200">
                            <CardHeader>
                                <CardTitle className="text-lg">Today's activity</CardTitle>
                            </CardHeader>
                            <CardContent className="space-y-3 text-sm text-slate-600">
                                <div className="flex items-center justify-between">
                                    <span>New trips today</span>
                                    <span className="font-semibold text-slate-900">{stats?.newTripsToday ?? 0}</span>
                                </div>
                                <div className="flex items-center justify-between">
                                    <span>Companions online</span>
                                    <span className="font-semibold text-slate-900">{stats?.companionsOnline ?? 0}</span>
                                </div>
                                <div className="flex items-center justify-between">
                                    <span>Matches this week</span>
                                    <span className="font-semibold text-slate-900">{stats?.matchesThisWeek ?? 0}</span>
                                </div>
                            </CardContent>
                        </Card>

                        <Card className="rounded-2xl border-slate-200">
                            <CardHeader>
                                <CardTitle className="text-lg">Popular routes</CardTitle>
                            </CardHeader>
                            <CardContent className="flex flex-wrap gap-2">
                                {stats?.popularRoutes?.map((route: any) => (
                                    <button
                                        key={`${route.fromAirport}-${route.toAirport}`}
                                        onClick={() => {
                                            setLocalFilters(prev => ({
                                                ...prev,
                                                from: route.fromAirport,
                                                to: route.toAirport
                                            }));
                                        }}
                                        className="text-xs bg-slate-100 px-3 py-1 rounded-full hover:bg-slate-200 transition"
                                    >
                                        {route.fromAirport} -> {route.toAirport} ({route.count})
                                    </button>
                                ))}
                            </CardContent>
                        </Card>
                    </aside>
                </div>
            </main>
        </div>
    );
}

function Chip({ label, onClear }: { label: string; onClear: () => void }) {
    return (
        <button
            onClick={onClear}
            className="text-xs bg-slate-100 text-slate-700 px-3 py-1 rounded-full hover:bg-slate-200 transition"
        >
            {label} ✕
        </button>
    );
}

function AirportAutocomplete({
    label,
    value,
    onChange,
    className
}: {
    label: string;
    value: string;
    onChange: (value: string) => void;
    className?: string;
}) {
    const [query, setQuery] = useState(value);
    const [open, setOpen] = useState(false);
    const [activeIndex, setActiveIndex] = useState(0);
    const options = useMemo(() => filterAirports(query).slice(0, 12), [query]);

    useEffect(() => {
        setQuery(value);
    }, [value]);

    const selectOption = (code: string) => {
        onChange(code.toUpperCase());
        setQuery(code.toUpperCase());
        setOpen(false);
    };

    const handleBlur = () => {
        setTimeout(() => {
            setOpen(false);
            const trimmed = query.trim();
            if (!trimmed) {
                onChange("");
                return;
            }
            const code = trimmed.toUpperCase();
            if (isValidAirportCode(code)) {
                onChange(code);
                setQuery(code);
                return;
            }
            onChange("");
            setQuery("");
        }, 120);
    };

    const handleKeyDown = (event: KeyboardEvent<HTMLInputElement>) => {
        if (!open && (event.key === "ArrowDown" || event.key === "ArrowUp")) {
            setOpen(true);
            return;
        }
        if (!open) return;

        if (event.key === "ArrowDown") {
            event.preventDefault();
            setActiveIndex(index => Math.min(index + 1, options.length - 1));
        } else if (event.key === "ArrowUp") {
            event.preventDefault();
            setActiveIndex(index => Math.max(index - 1, 0));
        } else if (event.key === "Enter") {
            event.preventDefault();
            if (options[activeIndex]) {
                selectOption(options[activeIndex].code);
            } else if (isValidAirportCode(query)) {
                selectOption(query);
            }
        }
    };

    const helper = value ? getAirportByCode(value) : null;

    return (
        <div className="relative">
            <Input
                aria-label={label}
                placeholder={label}
                value={query}
                onFocus={() => setOpen(true)}
                onBlur={handleBlur}
                onChange={event => {
                    setQuery(event.target.value);
                    setOpen(true);
                    setActiveIndex(0);
                }}
                onKeyDown={handleKeyDown}
                className={className}
            />
            {helper && !open && (
                <div className="mt-1 text-xs text-slate-400">{formatAirportLabel(helper)}</div>
            )}
            {open && options.length > 0 && (
                <div className="absolute z-20 mt-2 w-full rounded-md border border-slate-800 bg-slate-950 shadow-lg">
                    {options.map((airport, index) => (
                        <button
                            key={airport.code}
                            type="button"
                            onMouseDown={event => event.preventDefault()}
                            onClick={() => selectOption(airport.code)}
                            className={`flex w-full items-start gap-2 px-3 py-2 text-left text-xs ${
                                index === activeIndex ? "bg-slate-800 text-white" : "text-slate-200"
                            }`}
                        >
                            <span className="min-w-[36px] font-semibold">{airport.code}</span>
                            <span className="leading-snug">{formatAirportLabel(airport)}</span>
                        </button>
                    ))}
                </div>
            )}
        </div>
    );
}

