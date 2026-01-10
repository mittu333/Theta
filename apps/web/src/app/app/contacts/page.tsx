"use client";

import { useMemo } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useQuery } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";

const PAGE_SIZE = 12;
const LANGUAGES = [
    "English",
    "Hindi",
    "Telugu",
    "Spanish",
    "French",
    "Arabic",
    "Tamil",
    "Kannada",
    "Malayalam"
];

export default function ContactsPage() {
    const router = useRouter();
    const params = useSearchParams();

    const filters = useMemo(() => {
        const langParam = params.get("lang");
        return {
            q: params.get("q") || "",
            age: params.get("age") || "",
            lang: langParam ? langParam.split(",").filter(Boolean) : [],
            verified: params.get("verified") === "true",
            trust: params.get("trust") || "",
            page: Number(params.get("page") || "1")
        };
    }, [params]);

    const updateParams = (next: Partial<typeof filters>) => {
        const search = new URLSearchParams(params.toString());
        if (next.q !== undefined) next.q ? search.set("q", next.q) : search.delete("q");
        if (next.age !== undefined) next.age ? search.set("age", next.age) : search.delete("age");
        if (next.lang !== undefined) {
            next.lang.length ? search.set("lang", next.lang.join(",")) : search.delete("lang");
        }
        if (next.verified !== undefined) {
            next.verified ? search.set("verified", "true") : search.delete("verified");
        }
        if (next.trust !== undefined) next.trust ? search.set("trust", next.trust) : search.delete("trust");
        if (next.page !== undefined) search.set("page", String(next.page));
        router.push(`/app/contacts?${search.toString()}`);
    };

    const { data, isLoading, isError } = useQuery({
        queryKey: ["contacts", filters],
        queryFn: () => {
            const search = new URLSearchParams();
            if (filters.q) search.set("q", filters.q);
            if (filters.age) search.set("ageRange", filters.age);
            if (filters.lang.length) search.set("language", filters.lang.join(","));
            if (filters.verified) search.set("verifiedOnly", "true");
            if (filters.trust) search.set("trustMin", filters.trust);
            search.set("page", String(filters.page));
            search.set("pageSize", String(PAGE_SIZE));
            return fetchFromApi(`/v1/contacts?${search.toString()}`);
        },
        keepPreviousData: true
    });

    const total = data?.total ?? 0;
    const page = data?.page ?? filters.page;
    const pageSize = data?.pageSize ?? PAGE_SIZE;
    const totalPages = Math.max(1, Math.ceil(total / pageSize));
    const start = total === 0 ? 0 : (page - 1) * pageSize + 1;
    const end = Math.min(total, page * pageSize);

    const pageNumbers = [];
    for (let i = Math.max(1, page - 1); i <= Math.min(totalPages, page + 1); i += 1) {
        pageNumbers.push(i);
    }

    return (
        <div className="max-w-6xl mx-auto space-y-6">
            <div className="flex flex-wrap items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-semibold">Companion Contacts</h1>
                    <p className="text-sm text-muted-foreground">Browse verified companions and invite the right fit.</p>
                </div>
                <div className="text-sm text-muted-foreground">
                    Showing {start}-{end} of {total}
                </div>
            </div>

            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle className="text-sm">Filters</CardTitle>
                </CardHeader>
                <CardContent className="grid gap-4 md:grid-cols-3">
                    <div className="space-y-2">
                        <label htmlFor="contactSearch" className="text-xs font-medium">Name</label>
                        <Input
                            id="contactSearch"
                            placeholder="Search by name"
                            value={filters.q}
                            onChange={event => updateParams({ q: event.target.value, page: 1 })}
                        />
                    </div>
                    <div className="space-y-2">
                        <label htmlFor="ageRange" className="text-xs font-medium">Age range</label>
                        <select
                            id="ageRange"
                            className="h-10 rounded-md border border-input bg-background px-3 text-sm"
                            value={filters.age}
                            onChange={event => updateParams({ age: event.target.value, page: 1 })}
                        >
                            <option value="">All</option>
                            <option value="18-25">18-25</option>
                            <option value="26-35">26-35</option>
                            <option value="36-50">36-50</option>
                            <option value="50+">50+</option>
                        </select>
                    </div>
                    <div className="space-y-2">
                        <label htmlFor="trustMin" className="text-xs font-medium">Trust minimum</label>
                        <select
                            id="trustMin"
                            className="h-10 rounded-md border border-input bg-background px-3 text-sm"
                            value={filters.trust}
                            onChange={event => updateParams({ trust: event.target.value, page: 1 })}
                        >
                            <option value="">Any</option>
                            <option value="50">50+</option>
                            <option value="70">70+</option>
                            <option value="85">85+</option>
                        </select>
                    </div>
                    <div className="space-y-2 md:col-span-2">
                        <label className="text-xs font-medium">Language</label>
                        <div className="flex flex-wrap gap-2">
                            {LANGUAGES.map(lang => {
                                const active = filters.lang.includes(lang);
                                return (
                                    <button
                                        key={lang}
                                        type="button"
                                        onClick={() => {
                                            const next = active
                                                ? filters.lang.filter(item => item !== lang)
                                                : [...filters.lang, lang];
                                            updateParams({ lang: next, page: 1 });
                                        }}
                                        className={`rounded-full border px-3 py-1 text-xs ${
                                            active ? "border-primary bg-primary/10 text-primary" : "border-border text-muted-foreground"
                                        }`}
                                    >
                                        {lang}
                                    </button>
                                );
                            })}
                        </div>
                    </div>
                    <div className="flex items-end gap-3">
                        <label className="flex items-center gap-2 text-xs font-medium">
                            <input
                                type="checkbox"
                                className="h-4 w-4 rounded border-input"
                                checked={filters.verified}
                                onChange={event => updateParams({ verified: event.target.checked, page: 1 })}
                            />
                            Verified only
                        </label>
                    </div>
                </CardContent>
            </Card>

            {isError && (
                <Card className="border border-red-200 bg-red-50">
                    <CardContent className="py-6 text-center text-sm text-red-700">
                        Unable to load contacts. Please try again.
                    </CardContent>
                </Card>
            )}

            {isLoading ? (
                <div className="grid gap-4 md:grid-cols-3">
                    {Array.from({ length: PAGE_SIZE }).map((_, index) => (
                        <div key={index} className="h-40 rounded-2xl bg-muted/40 animate-pulse" />
                    ))}
                </div>
            ) : (
                <div className="grid gap-4 md:grid-cols-3">
                    {data?.items?.map((contact: any) => (
                        <Card key={contact.id} className="rounded-2xl border-border/60" data-testid="contact-card">
                            <CardContent className="p-4 space-y-3">
                                <div className="flex items-center gap-3">
                                    <div className="h-12 w-12 rounded-full bg-primary/10 flex items-center justify-center text-primary font-bold text-sm">
                                        {contact.displayName?.charAt(0) || "U"}
                                    </div>
                                    <div>
                                        <p className="text-sm font-semibold">{contact.displayName}</p>
                                        <p className="text-xs text-muted-foreground">Age {contact.ageRange || "N/A"}</p>
                                    </div>
                                </div>
                                <div className="flex flex-wrap gap-2">
                                    {contact.languages?.map((lang: string) => (
                                        <Badge key={lang} variant="secondary" className="text-[10px]">{lang}</Badge>
                                    ))}
                                </div>
                                <div className="flex items-center justify-between text-xs text-muted-foreground">
                                    <span>{contact.isVerified ? "Verified" : "Standard"}</span>
                                    <span>Trust {contact.trustScore}</span>
                                </div>
                                <div className="flex gap-2">
                                    <Button variant="outline" size="sm" className="flex-1">View profile</Button>
                                    <Button size="sm" className="flex-1">Invite</Button>
                                </div>
                            </CardContent>
                        </Card>
                    ))}
                </div>
            )}

            <div className="flex items-center justify-between">
                <Button
                    variant="outline"
                    onClick={() => updateParams({ page: Math.max(1, page - 1) })}
                    disabled={page <= 1}
                >
                    Prev
                </Button>
                <div className="flex gap-2">
                    {pageNumbers.map(num => (
                        <Button
                            key={num}
                            variant={num === page ? "default" : "outline"}
                            onClick={() => updateParams({ page: num })}
                        >
                            {num}
                        </Button>
                    ))}
                </div>
                <Button
                    variant="outline"
                    onClick={() => updateParams({ page: Math.min(totalPages, page + 1) })}
                    disabled={page >= totalPages}
                >
                    Next
                </Button>
            </div>
        </div>
    );
}
