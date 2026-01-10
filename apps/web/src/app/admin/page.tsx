"use client";

import { useQuery } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export default function AdminPage() {
    const { data: stats } = useQuery({
        queryKey: ['admin-stats'],
        queryFn: () => fetchFromApi('/v1/admin/stats')
    });

    const { data: users } = useQuery<any[]>({
        queryKey: ['admin-users'],
        queryFn: () => fetchFromApi('/v1/admin/users')
    });

    const { data: flags } = useQuery<any[]>({
        queryKey: ['admin-flags'],
        queryFn: () => fetchFromApi('/v1/admin/flags')
    });

    const queryClient = useQueryClient();
    const banMutation = useMutation({
        mutationFn: (userId: string) => fetchFromApi(`/v1/admin/users/${userId}/ban`, { method: 'POST' }),
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['admin-users'] })
    });

    const resolveMutation = useMutation({
        mutationFn: (flagId: number) => fetchFromApi(`/v1/admin/flags/${flagId}/resolve?status=Resolved`, { method: 'POST' }),
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['admin-flags'] })
    });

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
                    <CardHeader><CardTitle>Users</CardTitle></CardHeader>
                    <CardContent>
                        <div className="space-y-4">
                            {users?.map(user => (
                                <div key={user.id} className="flex items-center justify-between border-b pb-4">
                                    <div>
                                        <div className="font-medium">{user.fullName}</div>
                                        <div className="text-sm text-muted-foreground">{user.email}</div>
                                    </div>
                                    <div className="flex gap-2">
                                        <Button size="sm" variant="destructive" onClick={() => banMutation.mutate(user.id)} disabled={banMutation.isPending}>
                                            Ban
                                        </Button>
                                    </div>
                                </div>
                            ))}
                            {users?.length === 0 && <div className="text-muted-foreground">No users found.</div>}
                        </div>
                    </CardContent>
                </Card>

                <Card>
                    <CardHeader><CardTitle>Flags Queue</CardTitle></CardHeader>
                    <CardContent>
                        <div className="space-y-4">
                            {flags?.map(flag => (
                                <div key={flag.id} className="flex items-center justify-between border-b pb-4">
                                    <div>
                                        <div className="font-medium">Flag #{flag.id}</div>
                                        <div className="text-sm text-muted-foreground">{flag.reason}</div>
                                    </div>
                                    <div className="flex gap-2">
                                        <Button size="sm" onClick={() => resolveMutation.mutate(flag.id)} disabled={resolveMutation.isPending}>
                                            Resolve
                                        </Button>
                                    </div>
                                </div>
                            ))}
                            {flags?.length === 0 && <div className="text-muted-foreground">No open flags.</div>}
                        </div>
                    </CardContent>
                </Card>
            </div>
        </div>
    );
}
