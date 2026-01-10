"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { cn } from "@/lib/utils";
import { Map, MessageCircle, Users, Menu, Compass } from "lucide-react";

export function BottomNav() {
    const pathname = usePathname();

    const items = [
        { href: "/explore", icon: Compass, label: "Explore" },
        { href: "/app/trips", icon: Map, label: "Trips" },
        { href: "/app/matches", icon: Users, label: "Matches" },
        { href: "/app/messages", icon: MessageCircle, label: "Messages" },
        { href: "/app/profile", icon: Menu, label: "Profile" },
    ];

    return (
        <div className="fixed bottom-0 left-0 z-50 w-full border-t bg-background md:hidden">
            <div className="grid h-16 grid-cols-5">
                {items.map((item) => {
                    const isActive = pathname === item.href;
                    return (
                        <Link
                            key={item.href}
                            href={item.href}
                            className={cn(
                                "inline-flex flex-col items-center justify-center space-y-1 transition-colors hover:bg-muted/50",
                                isActive ? "text-primary bg-muted/20" : "text-muted-foreground"
                            )}
                        >
                            <item.icon className={cn("h-5 w-5", isActive && "fill-current")} />
                            <span className="text-[10px] font-medium">{item.label}</span>
                        </Link>
                    );
                })}
            </div>
        </div>
    );
}
