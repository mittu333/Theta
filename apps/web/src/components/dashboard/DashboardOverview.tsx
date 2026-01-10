"use client";

import Link from "next/link";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Plus, Map } from "lucide-react";
import { useAuth } from "@/contexts/AuthContext";

export function DashboardOverview() {
    const { user } = useAuth();
    const firstName = user?.name?.split(" ")[0] || "Traveler";

    return (
        <div className="max-w-4xl mx-auto space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            <header className="flex flex-col gap-2">
                <h1 className="text-4xl font-extrabold tracking-tight lg:text-5xl">Good morning, {firstName}</h1>
                <p className="text-muted-foreground text-lg">Here's what's happening with your travels today.</p>
            </header>

            <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
                <Card className="relative overflow-hidden border-none bg-primary/5 shadow-none">
                    <CardHeader className="pb-2">
                        <CardTitle className="text-sm font-semibold uppercase tracking-wider text-primary/70">Trust Score</CardTitle>
                    </CardHeader>
                    <CardContent>
                        <div className="flex items-baseline gap-2">
                            <div className="text-4xl font-black text-primary">85</div>
                            <Badge variant="outline" className="bg-primary/10 text-primary border-primary/20 rounded-full text-[10px] px-2">Verified</Badge>
                        </div>
                        <p className="text-xs text-muted-foreground mt-2">Top 15% of companions</p>
                    </CardContent>
                </Card>

                <Card className="border-none shadow-sm bg-card hover:shadow-md transition-shadow">
                    <CardHeader className="pb-2">
                        <CardTitle className="text-sm font-semibold uppercase tracking-wider text-muted-foreground">Upcoming Trips</CardTitle>
                    </CardHeader>
                    <CardContent>
                        <div className="text-4xl font-black">2</div>
                        <div className="flex items-center gap-1 mt-2 text-emerald-600">
                            <Plus className="h-3 w-3" />
                            <span className="text-xs font-medium">1 new this week</span>
                        </div>
                    </CardContent>
                </Card>

                <Card className="border-none shadow-sm bg-card hover:shadow-md transition-shadow">
                    <CardHeader className="pb-2">
                        <CardTitle className="text-sm font-semibold uppercase tracking-wider text-muted-foreground">Matches</CardTitle>
                    </CardHeader>
                    <CardContent>
                        <div className="text-4xl font-black">12</div>
                        <p className="text-xs text-muted-foreground mt-2">3 pending invitations</p>
                    </CardContent>
                </Card>
            </div>

            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
                <Button variant="outline" className="h-12 justify-start" asChild>
                    <Link href="/explore">Explore trips</Link>
                </Button>
                <Button className="h-12 justify-start" asChild>
                    <Link href="/app/trips/new">Post a trip</Link>
                </Button>
                <Button variant="outline" className="h-12 justify-start" asChild>
                    <Link href="/app/messages">Messages</Link>
                </Button>
                <Button variant="outline" className="h-12 justify-start" asChild>
                    <Link href="/app/settings">Settings</Link>
                </Button>
            </div>

            <div className="grid gap-8 lg:grid-cols-12 items-start">
                <div className="lg:col-span-8 space-y-6">
                    <div className="flex items-center justify-between">
                        <h2 className="text-2xl font-bold tracking-tight">Recent Activity</h2>
                        <Button variant="link" className="text-primary p-0 h-auto">View all</Button>
                    </div>

                    <div className="space-y-4">
                        <Card className="border-none shadow-sm ring-1 ring-border/5">
                            <CardContent className="p-6 text-center py-12">
                                <div className="mx-auto w-12 h-12 bg-muted rounded-full flex items-center justify-center mb-4">
                                    <Map className="h-6 w-6 text-muted-foreground/60" />
                                </div>
                                <h3 className="font-semibold text-lg mb-1">No recent activity</h3>
                                <p className="text-sm text-muted-foreground max-w-[240px] mx-auto leading-relaxed">
                                    Newly created trips and confirmed matches will appear here.
                                </p>
                                <Button className="mt-6 rounded-full px-8 shadow-lg shadow-primary/20" asChild>
                                    <Link href="/app/trips/new">
                                        Create New Trip
                                    </Link>
                                </Button>
                            </CardContent>
                        </Card>
                    </div>
                </div>

                <aside className="lg:col-span-4 space-y-6">
                    <h2 className="text-xl font-bold tracking-tight">Suggested</h2>
                    <Card className="border-none shadow-sm">
                        <CardContent className="p-4 space-y-4">
                            {[
                                { name: "Sarah K.", route: "SFO - JFK", match: "98%" },
                                { name: "Mike R.", route: "LAX - LHR", match: "94%" },
                                { name: "Elena V.", route: "CDG - DXB", match: "91%" }
                            ].map((item, i) => (
                                <div key={i} className="flex items-center gap-3 p-2 rounded-lg hover:bg-muted/50 transition-colors cursor-pointer group">
                                    <div className="h-10 w-10 rounded-full bg-primary/10 flex items-center justify-center text-primary font-bold text-xs ring-2 ring-transparent group-hover:ring-primary/20 transition-all">
                                        {item.name.charAt(0)}
                                    </div>
                                    <div className="flex-1 min-w-0">
                                        <p className="text-sm font-bold truncate">{item.name}</p>
                                        <p className="text-[11px] text-muted-foreground">{item.route}</p>
                                    </div>
                                    <div className="text-xs font-black text-emerald-600 bg-emerald-50 px-2 py-1 rounded-full">{item.match}</div>
                                </div>
                            ))}
                        </CardContent>
                    </Card>
                </aside>
            </div>
        </div>
    );
}
