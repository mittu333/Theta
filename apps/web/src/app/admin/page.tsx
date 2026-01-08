"use client";

import { useQuery } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";

export default function AdminPage() {
    const { data: stats } = useQuery({
        queryKey: ['admin-stats'],
        queryFn: () => fetchFromApi('/v1/admin/stats')
    });

    const { data: queue } = useQuery<any[]>({
        queryKey: ['admin-queue'],
        queryFn: () => fetchFromApi('/v1/admin/verification/queue')
    });

    const handleApprove = async (userId: string) => {
        await fetchFromApi(`/v1/admin/verification/${userId}/approve`, { method: 'POST' });
        // Invalidate queries ideally
    };

    return (
        <div className="p-8 space-y-8 bg-slate-50 min-h-screen">
            <h1 className="text-3xl font-bold">Admin Dashboard</h1>

            <div className="grid gap-4 md:grid-cols-4">
                <Card>
                    <CardHeader className="pb-2"><CardTitle className="text-sm font-medium">Total Users</CardTitle></CardHeader>
                    <CardContent><div className="text-2xl font-bold">{stats?.users || 0}</div></CardContent>
                </Card>
                <Card>
                    <CardHeader className="pb-2"><CardTitle className="text-sm font-medium">Active Trips</CardTitle></CardHeader>
                    <CardContent><div className="text-2xl font-bold">{stats?.trips || 0}</div></CardContent>
                </Card>
                <Card>
                    <CardHeader className="pb-2"><CardTitle className="text-sm font-medium">Matches</CardTitle></CardHeader>
                    <CardContent><div className="text-2xl font-bold">{stats?.matches || 0}</div></CardContent>
                </Card>
                <Card>
                    <CardHeader className="pb-2"><CardTitle className="text-sm font-medium">Revenue</CardTitle></CardHeader>
                    <CardContent><div className="text-2xl font-bold">${stats?.revenue || 0}</div></CardContent>
                </Card>
            </div>

            <div className="grid gap-8 md:grid-cols-2">
                <Card>
                    <CardHeader><CardTitle>Verification Queue</CardTitle></CardHeader>
                    <CardContent>
                        <div className="space-y-4">
                            {queue?.map(item => (
                                <div key={item.id} className="flex items-center justify-between border-b pb-4">
                                    <div>
                                        <div className="font-medium">User {item.userId.substring(0, 8)}</div>
                                        <div className="text-sm text-muted-foreground">{new Date(item.submittedAt).toLocaleDateString()}</div>
                                    </div>
                                    <div className="flex gap-2">
                                        <Button size="sm" onClick={() => handleApprove(item.userId)}>Approve</Button>
                                        <Button size="sm" variant="destructive">Reject</Button>
                                    </div>
                                </div>
                            ))}
                            {queue?.length === 0 && <div className="text-muted-foreground">No pending items.</div>}
                        </div>
                    </CardContent>
                </Card>
            </div>
        </div>
    );
}
