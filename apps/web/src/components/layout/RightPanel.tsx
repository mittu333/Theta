"use client";

import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { AdSlot } from "@/components/ads/AdSlot";

export function RightPanel() {
    return (
        <aside className="hidden xl:block w-72 pr-4 pt-6 space-y-6">
            <Card className="rounded-2xl shadow-sm">
                <CardHeader>
                    <CardTitle className="text-sm">Suggested Companions</CardTitle>
                </CardHeader>
                <CardContent className="space-y-3 text-xs text-muted-foreground">
                    <div className="flex items-center justify-between">
                        <span>Ella M. - Verified</span>
                        <span>92% match</span>
                    </div>
                    <div className="flex items-center justify-between">
                        <span>Ravi K. - Frequent flyer</span>
                        <span>88% match</span>
                    </div>
                    <div className="flex items-center justify-between">
                        <span>Luis A. - Multilingual</span>
                        <span>85% match</span>
                    </div>
                </CardContent>
            </Card>

            <AdSlot
                id="right-rail"
                sizeLabel="300x600"
                positionLabel="right rail"
            />
        </aside>
    );
}
