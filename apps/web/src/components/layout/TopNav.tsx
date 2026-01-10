"use client";

import Link from "next/link";
import { useEffect, useState, type FormEvent } from "react";
import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { Bell, Search, Home, Map, Users, Compass } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { useAuth } from "@/contexts/AuthContext";
import { extractAirportCodes } from "@/lib/airports";

export function TopNav() {
    const { user, logout } = useAuth();
    const router = useRouter();
    const pathname = usePathname();
    const searchParams = useSearchParams();
    const [query, setQuery] = useState("");
    const initials = user?.name
        ? user.name.split(' ').map(n => n[0]).join('').toUpperCase()
        : '??';

    useEffect(() => {
        const currentQuery = searchParams.get("q") || "";
        if (pathname.startsWith("/app/contacts")) {
            setQuery(currentQuery);
        }
    }, [pathname, searchParams]);

    const handleSearch = (event?: FormEvent) => {
        event?.preventDefault();
        const value = query.trim();
        if (!value) return;

        if (pathname.startsWith("/app/contacts")) {
            router.push(`/app/contacts?q=${encodeURIComponent(value)}`);
            return;
        }

        const [from, to] = extractAirportCodes(value, 2);
        const params = new URLSearchParams();
        if (from) params.set("from", from);
        if (to) params.set("to", to);
        if (!from && !to) params.set("q", value);

        router.push(`/explore?${params.toString()}`);
    };

    return (
        <header className="sticky top-0 z-50 w-full border-b bg-background/80 backdrop-blur-md supports-[backdrop-filter]:bg-background/60">
            <div className="container flex h-14 items-center justify-between px-4">
                <div className="flex items-center gap-4">
                    <Link href="/explore" className="flex items-center space-x-2">
                        <div className="bg-primary rounded-lg p-1">
                            <span className="font-bold text-primary-foreground text-xl px-1">T</span>
                        </div>
                        <span className="hidden font-bold lg:inline-block text-xl tracking-tight">THETA</span>
                    </Link>

                    <form onSubmit={handleSearch} className="relative hidden md:block group">
                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground group-focus-within:text-primary transition-colors" />
                        <Input
                            placeholder="Search everything..."
                            className="pl-10 h-10 w-[240px] lg:w-[320px] rounded-full bg-muted/50 border-transparent focus-visible:bg-background focus-visible:ring-1 focus-visible:ring-primary transition-all pr-4"
                            value={query}
                            onChange={(event) => setQuery(event.target.value)}
                        />
                        <Button
                            type="submit"
                            variant="ghost"
                            size="icon"
                            className="absolute right-2 top-1/2 -translate-y-1/2 h-7 w-7 rounded-full text-muted-foreground hover:text-primary"
                            aria-label="Search"
                        >
                            <Search className="h-4 w-4" />
                        </Button>
                    </form>
                </div>

                <div className="flex items-center gap-2">
                    <nav className="hidden md:flex items-center gap-1">
                        <Button variant="ghost" size="icon" className="rounded-full h-10 w-10" aria-label="Explore" asChild>
                            <Link href="/explore"><Compass className="h-5 w-5" /></Link>
                        </Button>
                        <Button variant="ghost" size="icon" className="rounded-full h-10 w-10" aria-label="Dashboard" asChild>
                            <Link href="/app/dashboard"><Home className="h-5 w-5" /></Link>
                        </Button>
                        <Button variant="ghost" size="icon" className="rounded-full h-10 w-10" aria-label="Trips" asChild>
                            <Link href="/app/trips"><Map className="h-5 w-5" /></Link>
                        </Button>
                        <Button variant="ghost" size="icon" className="rounded-full h-10 w-10" aria-label="Matches" asChild>
                            <Link href="/app/matches"><Users className="h-5 w-5" /></Link>
                        </Button>
                    </nav>

                    <div className="h-6 w-[1px] bg-border mx-2 hidden md:block" />

                    <div className="flex items-center gap-2">
                        <Button variant="secondary" size="icon" className="rounded-full h-10 w-10 bg-muted/50" aria-label="Notifications">
                            <Bell className="h-5 w-5" />
                        </Button>

                        <DropdownMenu>
                            <DropdownMenuTrigger asChild>
                                <Button variant="ghost" className="relative h-10 w-10 rounded-full p-0">
                                    <div className="flex h-full w-full items-center justify-center rounded-full bg-primary/10 text-primary font-semibold text-sm border border-primary/20">
                                        {initials}
                                    </div>
                                </Button>
                            </DropdownMenuTrigger>
                            <DropdownMenuContent className="w-56" align="end" forceMount>
                                <DropdownMenuLabel className="font-normal">
                                    <div className="flex flex-col space-y-1">
                                        <p className="text-sm font-medium leading-none">{user?.name || 'User'}</p>
                                        <p className="text-xs leading-none text-muted-foreground">{user?.email || 'email@example.com'}</p>
                                    </div>
                                </DropdownMenuLabel>
                                <DropdownMenuSeparator />
                                <DropdownMenuItem asChild>
                                    <Link href="/app/profile">Profile</Link>
                                </DropdownMenuItem>
                                <DropdownMenuItem asChild>
                                    <Link href="/app/settings">Settings</Link>
                                </DropdownMenuItem>
                                <DropdownMenuSeparator />
                                <DropdownMenuItem className="text-destructive focus:text-destructive cursor-pointer" onClick={() => logout()}>
                                    Log out
                                </DropdownMenuItem>
                            </DropdownMenuContent>
                        </DropdownMenu>
                    </div>
                </div>
            </div>
        </header>
    );
}
