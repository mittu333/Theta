"use client";

import Link from "next/link";
import { Bell, Menu, Search, User, Home, Map, Users } from "lucide-react";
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

export function TopNav() {
    const { user, logout } = useAuth();
    const initials = user?.name
        ? user.name.split(' ').map(n => n[0]).join('').toUpperCase()
        : '??';

    return (
        <header className="sticky top-0 z-50 w-full border-b bg-background/80 backdrop-blur-md supports-[backdrop-filter]:bg-background/60">
            <div className="container flex h-14 items-center justify-between px-4">
                <div className="flex items-center gap-4">
                    <Link href="/app" className="flex items-center space-x-2">
                        <div className="bg-primary rounded-lg p-1">
                            <span className="font-bold text-primary-foreground text-xl px-1">T</span>
                        </div>
                        <span className="hidden font-bold lg:inline-block text-xl tracking-tight">THETA</span>
                    </Link>

                    <div className="relative hidden md:block group">
                        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground group-focus-within:text-primary transition-colors" />
                        <Input
                            placeholder="Search everything..."
                            className="pl-10 h-10 w-[240px] lg:w-[320px] rounded-full bg-muted/50 border-transparent focus-visible:bg-background focus-visible:ring-1 focus-visible:ring-primary transition-all pr-4"
                        />
                    </div>
                </div>

                <div className="flex items-center gap-2">
                    <nav className="hidden md:flex items-center gap-1">
                        <Button variant="ghost" size="icon" className="rounded-full h-10 w-10" asChild>
                            <Link href="/app"><Home className="h-5 w-5" /></Link>
                        </Button>
                        <Button variant="ghost" size="icon" className="rounded-full h-10 w-10" asChild>
                            <Link href="/app/trips"><Map className="h-5 w-5" /></Link>
                        </Button>
                        <Button variant="ghost" size="icon" className="rounded-full h-10 w-10" asChild>
                            <Link href="/app/matches"><Users className="h-5 w-5" /></Link>
                        </Button>
                    </nav>

                    <div className="h-6 w-[1px] bg-border mx-2 hidden md:block" />

                    <div className="flex items-center gap-2">
                        <Button variant="secondary" size="icon" className="rounded-full h-10 w-10 bg-muted/50">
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
