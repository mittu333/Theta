"use client";

import { useState } from "react";
import { useForm, Controller } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/navigation";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { AirportAutocomplete } from "@/components/forms/AirportAutocomplete";
import { isValidAirportCode } from "@/lib/airports";

const schema = z.object({
    fromAirport: z.string().min(3, "From airport is required").max(3, "Use IATA code")
        .refine(value => isValidAirportCode(value), "Select a valid airport"),
    toAirport: z.string().min(3, "To airport is required").max(3, "Use IATA code")
        .refine(value => isValidAirportCode(value), "Select a valid airport"),
    date: z.string().min(1, "Travel date is required"),
    offerAmount: z.number().min(0, "Offer must be >= 0").max(1000, "Offer must be <= 1000")
});

type CreateTripForm = z.infer<typeof schema>;

export default function CreateTripPage() {
    const router = useRouter();
    const queryClient = useQueryClient();
    const [formMessage, setFormMessage] = useState<string | null>(null);
    const {
        register,
        handleSubmit,
        control,
        formState: { errors },
    } = useForm<CreateTripForm>({
        resolver: zodResolver(schema),
        defaultValues: {
            fromAirport: "",
            toAirport: "",
            date: "",
            offerAmount: 50
        }
    });

    const mutation = useMutation({
        mutationFn: (data: CreateTripForm) => {
            const windowStart = new Date(`${data.date}T00:00:00Z`).toISOString();
            const windowEnd = new Date(`${data.date}T23:59:59Z`).toISOString();
            return fetchFromApi('/v1/trips', {
                method: 'POST',
                body: JSON.stringify({
                    fromAirport: data.fromAirport.toUpperCase(),
                    toAirport: data.toAirport.toUpperCase(),
                    windowStart,
                    windowEnd,
                    offerAmount: data.offerAmount,
                    notes: "",
                    needsTags: []
                })
            });
        },
        onSuccess: () => {
            setFormMessage("Trip posted successfully.");
            queryClient.invalidateQueries({ queryKey: ['trips'] });
            router.push('/app/trips');
        },
        onError: (error: any) => {
            setFormMessage(error?.message || "Unable to post trip.");
        }
    });

    const onSubmit = (data: CreateTripForm) => {
        setFormMessage(null);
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
                        {formMessage && (
                            <div className="rounded-md border border-muted bg-muted/40 px-3 py-2 text-xs text-muted-foreground">
                                {formMessage}
                            </div>
                        )}
                        <div className="grid grid-cols-2 gap-4">
                            <div className="space-y-2">
                                <label className="text-sm font-medium">From (Airport Code)</label>
                                <Controller
                                    control={control}
                                    name="fromAirport"
                                    render={({ field }) => (
                                        <AirportAutocomplete
                                            label="From airport"
                                            value={field.value}
                                            onChange={field.onChange}
                                            error={errors.fromAirport?.message}
                                        />
                                    )}
                                />
                            </div>
                            <div className="space-y-2">
                                <label className="text-sm font-medium">To (Airport Code)</label>
                                <Controller
                                    control={control}
                                    name="toAirport"
                                    render={({ field }) => (
                                        <AirportAutocomplete
                                            label="To airport"
                                            value={field.value}
                                            onChange={field.onChange}
                                            error={errors.toAirport?.message}
                                        />
                                    )}
                                />
                            </div>
                        </div>
                        <div className="space-y-2">
                            <label htmlFor="travelDate" className="text-sm font-medium">Travel Date</label>
                            <Input id="travelDate" {...register("date")} type="date" aria-label="Travel Date" />
                            {errors.date && <p className="text-xs text-destructive">{errors.date.message}</p>}
                        </div>
                        <div className="space-y-2">
                            <label htmlFor="offerAmount" className="text-sm font-medium">Offer Amount ($)</label>
                            <Input
                                id="offerAmount"
                                {...register("offerAmount", {
                                    valueAsNumber: true
                                })}
                                type="number"
                                min={0}
                                max={1000}
                                placeholder="50"
                                aria-label="Offer Amount ($)"
                            />
                            {errors.offerAmount && <p className="text-xs text-destructive">{errors.offerAmount.message}</p>}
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
