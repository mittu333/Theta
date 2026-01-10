"use client";

import Link from "next/link";
import { useQuery } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";

export default function ProfilePage() {
    const { data: profile, isLoading } = useQuery({
        queryKey: ["profile"],
        queryFn: () => fetchFromApi("/v1/profiles/me")
    });

    return (
        <div className="max-w-2xl mx-auto space-y-6">
            <div className="flex items-center justify-between">
                <h1 className="text-3xl font-bold">Your Profile</h1>
                <Button asChild>
                    <Link href="/profile/edit">Edit Profile</Link>
                </Button>
            </div>

            {isLoading ? (
                <div className="h-32 bg-muted/50 animate-pulse rounded-2xl" />
            ) : (
                <Card className="rounded-2xl">
                    <CardContent className="p-6 space-y-2 text-sm text-muted-foreground">
                        <div className="text-xl font-semibold text-foreground">{profile?.displayName}</div>
                        <div>Age range: {profile?.ageRange || "Not set"}</div>
                        <div>Languages: {profile?.languages?.join(", ") || "Not set"}</div>
                        <div>Bio: {profile?.bio || "Not set"}</div>
                    </CardContent>
                </Card>
            )}
        </div>
    );
}
