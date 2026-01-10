"use client";

import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import Link from "next/link";
import { Loader2, Lock, UserCheck, XCircle, CheckCircle, Users, MessageCircle } from "lucide-react";
import { useRouter } from "next/navigation";

interface Match {
    id: number;
    tripId: number;
    companionId: string;
    status: string;
    score: number;
}

export default function MatchesPage() {
    const queryClient = useQueryClient();
    const router = useRouter();

    const { data: matches, isLoading } = useQuery<Match[]>({
        queryKey: ['matches'],
        queryFn: () => fetchFromApi('/v1/matches')
    });

    const { data: profile } = useQuery<any>({
        queryKey: ['profile'],
        queryFn: () => fetchFromApi('/v1/profiles/me')
    });

    const { data: features } = useQuery<any>({
        queryKey: ['features'],
        queryFn: () => fetchFromApi('/v1/config/features'),
        staleTime: 60000
    });

    const acceptMutation = useMutation({
        mutationFn: (id: number) => fetchFromApi(`/v1/matches/${id}/accept`, { method: 'POST' }),
        onSuccess: async () => {
            queryClient.invalidateQueries({ queryKey: ['matches'] });
            const profileData = await queryClient.fetchQuery({
                queryKey: ['profile'],
                queryFn: () => fetchFromApi('/v1/profiles/me')
            });
            if (profileData && !isProfileComplete(profileData)) {
                router.push('/onboarding/profile');
            }
        }
    });

    const rejectMutation = useMutation({
        mutationFn: (id: number) => fetchFromApi(`/v1/matches/${id}/reject`, { method: 'POST' }),
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['matches'] })
    });

    const unlockMutation = useMutation({
        mutationFn: (matchId: number) => fetchFromApi(`/v1/matches/${matchId}/unlock-contact`, {
            method: 'POST'
        })
    });

    const purchaseMutation = useMutation({
        mutationFn: (bundleSize: number) => fetchFromApi('/v1/credits/purchase', {
            method: 'POST',
            body: JSON.stringify({ bundleSize })
        }),
        onSuccess: (data: any) => {
            window.location.href = data.url;
        }
    });

    if (isLoading) return (
        <div className="max-w-4xl mx-auto space-y-4">
            {[1, 2].map(i => <div key={i} className="h-64 w-full bg-muted/50 animate-pulse rounded-3xl" />)}
        </div>
    );

    return (
        <div className="max-w-4xl mx-auto space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            <div>
                <h1 className="text-4xl font-extrabold tracking-tight">Your Matches</h1>
                <p className="text-muted-foreground mt-1 text-sm">Review potential companions matched by our trust algorithms.</p>
            </div>

            {profile && !isProfileComplete(profile) && matches?.some(m => m.status === 'Accepted') && (
                <Card className="border border-amber-200/60 bg-amber-50/60 rounded-2xl">
                    <CardContent className="p-4 text-xs text-amber-900 flex items-center justify-between">
                        <span>Complete your profile to unlock chat for accepted matches.</span>
                        <Button size="sm" variant="outline" className="h-7" asChild>
                            <Link href="/profile/edit">Finish profile</Link>
                        </Button>
                    </CardContent>
                </Card>
            )}

            {(!matches || matches.length === 0) ? (
                <Card className="border-none shadow-none bg-muted/20 text-center py-24 px-6 rounded-3xl">
                    <CardContent className="space-y-4">
                        <div className="mx-auto w-16 h-16 bg-muted rounded-full flex items-center justify-center mb-6">
                            <Users className="h-8 w-8 text-muted-foreground/40" />
                        </div>
                        <h2 className="text-xl font-bold">No matches yet</h2>
                        <p className="text-muted-foreground max-w-sm mx-auto">
                            We're currently scanning for companions that match your travel criteria. You'll be notified as soon as someone is found.
                        </p>
                    </CardContent>
                </Card>
            ) : (
                <div className="grid gap-6 md:grid-cols-2">
                    {matches?.map(match => (
                        <Card key={match.id} className="group border-none shadow-sm hover:shadow-md transition-all duration-300 ring-1 ring-border/5 overflow-hidden flex flex-col">
                            <CardHeader className="bg-muted/30 border-b border-border/10 pb-6 px-6">
                                <div className="flex justify-between items-start">
                                    <div className="flex items-center gap-3">
                                        <div className="h-10 w-10 rounded-full bg-primary/10 flex items-center justify-center text-primary font-bold text-xs ring-2 ring-background">
                                            {match.id}
                                        </div>
                                        <div>
                                            <CardTitle className="text-base font-bold">Match #{match.id}</CardTitle>
                                            <div className="text-[10px] font-semibold text-primary/70 uppercase tracking-widest mt-0.5">Verified Profile</div>
                                        </div>
                                    </div>
                                    <Badge variant={match.status === 'Accepted' ? 'success' : 'outline'} className="rounded-full px-3 py-0.5 text-[10px]">
                                        {match.status}
                                    </Badge>
                                </div>
                            </CardHeader>
                            <CardContent className="p-6 flex-1 flex flex-col space-y-6">
                                <div className="flex items-center justify-between p-4 bg-primary/5 rounded-2xl border border-primary/10">
                                    <div className="flex items-center gap-3">
                                        <div className="h-8 w-8 rounded-full bg-white flex items-center justify-center shadow-sm">
                                            <UserCheck className="h-4 w-4 text-emerald-500" />
                                        </div>
                                        <div>
                                            <p className="text-xs font-semibold text-muted-foreground uppercase tracking-tighter">Match Score</p>
                                            <p className="text-xl font-black text-primary leading-none">{match.score}%</p>
                                        </div>
                                    </div>
                                    <div className="h-10 w-10">
                                        {/* Simple circular progress placeholder */}
                                        <div className="h-full w-full rounded-full border-2 border-primary/20 border-t-primary animate-spin-slow" />
                                    </div>
                                </div>

                                {match.status === 'Proposed' && (
                                    <div className="flex gap-3">
                                        <Button className="flex-1 rounded-xl shadow-lg shadow-primary/10" onClick={() => acceptMutation.mutate(match.id)} disabled={acceptMutation.isPending}>
                                            <CheckCircle className="mr-2 h-4 w-4" /> Accept
                                        </Button>
                                        <Button variant="outline" className="flex-1 rounded-xl border-border/50 hover:bg-destructive/5 hover:text-destructive hover:border-destructive/20" onClick={() => rejectMutation.mutate(match.id)} disabled={rejectMutation.isPending}>
                                            <XCircle className="mr-2 h-4 w-4" /> Reject
                                        </Button>
                                    </div>
                                )}

                                {match.status === 'Accepted' && (
                                    <div className="space-y-4">
                                        {features?.contactUnlockEnabled ? (
                                            <>
                                                <div className="p-4 bg-amber-50 text-amber-900 border border-amber-200/50 rounded-2xl text-xs flex items-center gap-3">
                                                    <div className="h-6 w-6 rounded-full bg-amber-200/50 flex items-center justify-center shrink-0">
                                                        <Lock className="h-3 w-3" />
                                                    </div>
                                                    <p className="leading-relaxed">Contact info is hidden until you unlock with credits.</p>
                                                </div>
                                                <div className="grid grid-cols-2 gap-3">
                                                    <Button variant="outline" className="rounded-xl" onClick={() => purchaseMutation.mutate(3)}>
                                                        Buy 3 Credits
                                                    </Button>
                                                    <Button className="rounded-xl shadow-lg shadow-emerald-200/50" onClick={() => unlockMutation.mutate(match.id)}>
                                                        Unlock Contact
                                                    </Button>
                                                </div>
                                            </>
                                        ) : (
                                            <div className="p-4 bg-muted/40 border border-border/30 rounded-2xl text-xs flex items-center gap-3">
                                                <div className="h-6 w-6 rounded-full bg-muted flex items-center justify-center shrink-0">
                                                    <Lock className="h-3 w-3" />
                                                </div>
                                                <p className="leading-relaxed">Payments coming soon. Chat is open once accepted.</p>
                                            </div>
                                        )}
                                    </div>
                                )}

                                <div className="pt-6 border-t border-border/10 mt-auto">
                                    {match.status === 'Accepted' ? (
                                        <Button variant="ghost" className="w-full text-sm text-primary hover:bg-primary/5 hover:text-primary rounded-lg h-9" asChild>
                                            <Link href={`/app/messages?matchId=${match.id}`}>
                                                <MessageCircle className="mr-2 h-4 w-4" /> Open Messenger
                                            </Link>
                                        </Button>
                                    ) : (
                                        <Button variant="ghost" className="w-full text-sm text-muted-foreground rounded-lg h-9" disabled>
                                            <MessageCircle className="mr-2 h-4 w-4" /> Messenger locked
                                        </Button>
                                    )}
                                </div>
                            </CardContent>
                        </Card>
                    ))}
                </div>
            )}
        </div>
    );
}

function isProfileComplete(profile: any) {
    return Boolean(profile.displayName && profile.ageRange && profile.languages?.length);
}
