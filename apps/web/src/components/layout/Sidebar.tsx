"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { cn } from "@/lib/utils";
import { Button } from "@/components/ui/button";
import { Home, Map, MessageCircle, Users, Settings, UserRound, Compass } from "lucide-react";

interface SidebarProps extends React.HTMLAttributes<HTMLDivElement> { }

export function Sidebar({ className }: SidebarProps) {
    const pathname = usePathname();

    const items = [
        { href: "/explore", icon: Compass, label: "Explore" },
        { href: "/app/dashboard", icon: Home, label: "Dashboard" },
        { href: "/app/trips", icon: Map, label: "My Trips" },
        { href: "/app/matches", icon: Users, label: "Matches" },
        { href: "/app/messages", icon: MessageCircle, label: "Messages" },
        { href: "/app/contacts", icon: UserRound, label: "Contacts" },
    ];

    const secondaryItems = [
        { href: "/app/settings", icon: Settings, label: "Settings" },
    ];

    return (
        <div className={cn("pb-12 h-screen border-r bg-background/50 hidden md:block w-64 fixed left-0 top-14", className)}>
            <div className="space-y-4 py-4 px-4">
                <div className="space-y-1">
                    {items.map((item) => {
                        const isActive = pathname === item.href;
                        return (
                            <Button
                                key={item.href}
                                variant="ghost"
                                className={cn(
                                    "w-full justify-start text-sm font-medium h-11 rounded-lg px-3 transition-all",
                                    isActive
                                        ? "bg-primary/10 text-primary hover:bg-primary/20"
                                        : "text-muted-foreground hover:bg-muted/80 hover:text-foreground"
                                )}
                                asChild
                            >
                                <Link href={item.href}>
                                    <item.icon className={cn("mr-3 h-5 w-5", isActive ? "text-primary fill-primary/10" : "")} />
                                    {item.label}
                                </Link>
                            </Button>
                        );
                    })}
                </div>

                <div className="pt-4 border-t border-border/50">
                    <p className="px-3 text-[11px] font-semibold text-muted-foreground/50 uppercase tracking-wider mb-2">System</p>
                    <div className="space-y-1">
                        {secondaryItems.map((item) => (
                            <Button
                                key={item.href}
                                variant="ghost"
                                className="w-full justify-start text-sm font-medium h-11 rounded-lg px-3 text-muted-foreground hover:bg-muted/80 hover:text-foreground"
                                asChild
                            >
                                <Link href={item.href}>
                                    <item.icon className="mr-3 h-5 w-5" />
                                    {item.label}
                                </Link>
                            </Button>
                        ))}
                    </div>
                </div>
            </div>

            <div className="absolute bottom-20 px-6 py-4">
                <div className="bg-primary/5 rounded-xl p-4 border border-primary/10">
                    <p className="text-xs font-semibold text-primary mb-1">Verify Account</p>
                    <p className="text-[10px] text-muted-foreground mb-3 leading-relaxed">Boost your trust score by uploading your ID.</p>
                    <Button size="sm" className="w-full text-[10px] h-7 rounded-lg">Get Verified</Button>
                </div>
            </div>
        </div>
    );
}
