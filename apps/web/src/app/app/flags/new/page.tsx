"use client";

import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";

export default function ReportProblemPage() {
    return (
        <div className="max-w-xl mx-auto">
            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle className="text-base">Report a problem</CardTitle>
                </CardHeader>
                <CardContent className="space-y-3 text-sm">
                    <Input placeholder="Subject" />
                    <textarea
                        className="min-h-[120px] w-full rounded-md border border-input bg-background p-3 text-sm"
                        placeholder="Describe what happened"
                    />
                    <Button disabled>Submit report (coming soon)</Button>
                </CardContent>
            </Card>
        </div>
    );
}
