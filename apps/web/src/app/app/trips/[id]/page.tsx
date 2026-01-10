"use client";

import { useParams } from "next/navigation";
import { useQuery, useMutation } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";

export default function TripDetailPage() {
    const params = useParams();
    const id = params?.id as string;

    const { data: trip, isLoading } = useQuery<any>({
        queryKey: ["trip", id],
        queryFn: () => fetchFromApi(`/v1/trips/${id}`)
    });

    const proposeMutation = useMutation({
        mutationFn: () => fetchFromApi("/v1/matches/propose", {
            method: "POST",
            body: JSON.stringify({ tripId: Number(id) })
        })
    });

    if (isLoading) {
        return <div className="h-32 bg-muted/50 animate-pulse rounded-2xl" />;
    }

    return (
        <div className="max-w-2xl mx-auto">
            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle>{trip?.fromAirport} -> {trip?.toAirport}</CardTitle>
                    <p className="text-xs text-muted-foreground">{new Date(trip?.windowStart).toLocaleDateString()}</p>
                </CardHeader>
                <CardContent className="space-y-4 text-sm text-muted-foreground">
                    <div>Offer: ${trip?.offerAmount}</div>
                    <div>Status: {trip?.status}</div>
                    <Button onClick={() => proposeMutation.mutate()} disabled={proposeMutation.isPending}>
                        Propose Match
                    </Button>
                </CardContent>
            </Card>
        </div>
    );
}
