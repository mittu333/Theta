"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import Link from "next/link";
import { Plus, Plane } from "lucide-react";

interface Trip {
    id: number;
    fromAirport: string;
    toAirport: string;
    windowStart: string;
    status: string;
    offerAmount: number;
}

export default function TripsPage() {
    const queryClient = useQueryClient();
    const { data: trips, isLoading, isError } = useQuery<Trip[]>({
        queryKey: ['trips'],
        queryFn: () => fetchFromApi('/v1/trips')
    });

    const statusMutation = useMutation({
        mutationFn: ({ id, status }: { id: number; status: string }) =>
            fetchFromApi(`/v1/trips/${id}/status`, {
                method: "PUT",
                body: JSON.stringify(status)
            }),
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['trips'] })
    });

    return (
        <div className="max-w-4xl mx-auto space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-4xl font-extrabold tracking-tight">My Trips</h1>
                    <p className="text-muted-foreground mt-1 text-sm">Manage your companionship requests and travel plans.</p>
                </div>
                <Button className="rounded-full shadow-lg shadow-primary/20" asChild>
                    <Link href="/app/trips/new">
                        <Plus className="mr-2 h-4 w-4" /> New Trip
                    </Link>
                </Button>
            </div>

            {isLoading ? (
                <div className="space-y-4">
                    {[1, 2, 3].map((i) => (
                        <div key={i} className="h-32 w-full bg-muted/50 animate-pulse rounded-xl border border-border/50" />
                    ))}
                </div>
            ) : isError ? (
                <Card className="border border-red-200 bg-red-50 text-center py-10">
                    <CardContent className="space-y-3">
                        <p className="text-sm text-red-700">Unable to load your trips right now.</p>
                        <Button variant="outline" onClick={() => queryClient.invalidateQueries({ queryKey: ['trips'] })}>
                            Retry
                        </Button>
                    </CardContent>
                </Card>
            ) : (!trips || trips.length === 0) ? (
                <Card className="border-none shadow-none bg-muted/20 text-center py-20 px-6 rounded-3xl">
                    <CardContent className="space-y-4">
                        <div className="mx-auto w-16 h-16 bg-muted rounded-full flex items-center justify-center mb-6">
                            <Plane className="h-8 w-8 text-muted-foreground/40" />
                        </div>
                        <h2 className="text-xl font-bold">No trips found</h2>
                        <p className="text-muted-foreground max-w-sm mx-auto">
                            Post a trip to find a verified companion for your next journey.
                        </p>
                        <Button asChild variant="outline" className="rounded-full px-8 mt-4 border-primary/20 hover:bg-primary/5">
                            <Link href="/app/trips/new">Create your first trip</Link>
                        </Button>
                    </CardContent>
                </Card>
            ) : (
                <div className="grid gap-4">
                    {trips?.map((trip) => (
                        <Card key={trip.id} className="group border-none shadow-sm hover:shadow-md transition-all duration-300 ring-1 ring-border/5" data-testid="trip-card">
                            <CardContent className="p-0">
                                <div className="p-6 flex flex-col md:flex-row md:items-center gap-6">
                                    <div className="h-14 w-14 rounded-2xl bg-primary/5 flex items-center justify-center group-hover:bg-primary/10 transition-colors">
                                        <Plane className="h-7 w-7 text-primary" />
                                    </div>
                                    <div className="flex-1 space-y-1">
                                        <div className="flex items-center gap-3">
                                            <h3 className="text-xl font-bold tracking-tight">{trip.fromAirport}</h3>
                                            <div className="h-[2px] w-6 bg-muted-foreground/20 rounded-full" />
                                            <h3 className="text-xl font-bold tracking-tight">{trip.toAirport}</h3>
                                        </div>
                                        <p className="text-sm text-muted-foreground font-medium">
                                            {new Date(trip.windowStart).toLocaleDateString('en-US', {
                                                month: 'long',
                                                day: 'numeric',
                                                year: 'numeric'
                                            })}
                                        </p>
                                    </div>
                                    <div className="flex flex-row md:flex-col items-center md:items-end justify-between gap-3 border-t md:border-t-0 pt-4 md:pt-0">
                                        <div className="text-2xl font-black tracking-tight text-primary">
                                            ${trip.offerAmount}
                                        </div>
                                        <Badge variant="outline" className="capitalize bg-secondary/50 text-secondary-foreground border-border/50 text-[10px] py-0 px-3 h-6 rounded-full">
                                            {trip.status}
                                        </Badge>
                                        <div className="flex gap-2">
                                            <Button size="sm" variant="outline" asChild>
                                                <Link href={`/app/trips/${trip.id}`}>View</Link>
                                            </Button>
                                            {trip.status === "Open" ? (
                                                <Button
                                                    size="sm"
                                                    variant="ghost"
                                                    onClick={() => statusMutation.mutate({ id: trip.id, status: "Cancelled" })}
                                                    disabled={statusMutation.isPending}
                                                >
                                                    Pause
                                                </Button>
                                            ) : (
                                                <Button
                                                    size="sm"
                                                    variant="ghost"
                                                    onClick={() => statusMutation.mutate({ id: trip.id, status: "Open" })}
                                                    disabled={statusMutation.isPending}
                                                >
                                                    Resume
                                                </Button>
                                            )}
                                        </div>
                                    </div>
                                </div>
                            </CardContent>
                        </Card>
                    ))}
                </div>
            )}
        </div>
    );
}
