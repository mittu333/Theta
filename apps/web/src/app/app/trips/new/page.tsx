"use client";

import { useForm } from "react-hook-form";
import { useRouter } from "next/navigation";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { useMutation, useQueryClient } from "@tanstack/react-query";

interface CreateTripForm {
    fromAirport: string;
    toAirport: string;
    date: string; // Simplified for MVP
    offerAmount: number;
}

export default function CreateTripPage() {
    const router = useRouter();
    const queryClient = useQueryClient();
    const { register, handleSubmit } = useForm<CreateTripForm>();

    const mutation = useMutation({
        mutationFn: (data: CreateTripForm) => fetchFromApi('/v1/trips', {
            method: 'POST',
            body: JSON.stringify({
                ...data,
                windowStart: new Date(data.date).toISOString(),
                windowEnd: new Date(data.date).toISOString(), // Simplified 1 day window
                offerAmount: Number(data.offerAmount)
            })
        }),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['trips'] });
            router.push('/app/trips');
        }
    });

    const onSubmit = (data: CreateTripForm) => {
        mutation.mutate(data);
    };

    return (
        <div className="max-w-xl mx-auto">
            <Card>
                <CardHeader>
                    <CardTitle>Post a Travel Request</CardTitle>
                </CardHeader>
                <CardContent>
                    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
                        <div className="grid grid-cols-2 gap-4">
                            <div className="space-y-2">
                                <label className="text-sm font-medium">From (Airport Code)</label>
                                <Input {...register("fromAirport")} placeholder="SFO" maxLength={3} />
                            </div>
                            <div className="space-y-2">
                                <label className="text-sm font-medium">To (Airport Code)</label>
                                <Input {...register("toAirport")} placeholder="JFK" maxLength={3} />
                            </div>
                        </div>
                        <div className="space-y-2">
                            <label className="text-sm font-medium">Travel Date</label>
                            <Input {...register("date")} type="date" />
                        </div>
                        <div className="space-y-2">
                            <label className="text-sm font-medium">Offer Amount ($)</label>
                            <Input {...register("offerAmount")} type="number" placeholder="50" />
                        </div>
                        <Button className="w-full" type="submit" disabled={mutation.isPending}>
                            {mutation.isPending ? "Creating..." : "Post Request"}
                        </Button>
                    </form>
                </CardContent>
            </Card>
        </div>
    );
}
