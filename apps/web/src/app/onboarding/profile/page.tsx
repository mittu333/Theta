"use client";

import Link from "next/link";
import { Card, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";

export default function OnboardingProfilePage() {
    return (
        <div className="min-h-screen flex items-center justify-center bg-muted/30 p-6">
            <Card className="max-w-lg w-full rounded-2xl">
                <CardContent className="p-6 space-y-4 text-center">
                    <h1 className="text-2xl font-bold">Complete your profile</h1>
                    <p className="text-sm text-muted-foreground">
                        Add a display name, age range, and languages to unlock chat for accepted matches.
                    </p>
                    <Button asChild>
                        <Link href="/profile/edit">Finish profile</Link>
                    </Button>
                </CardContent>
            </Card>
        </div>
    );
}
