"use client";

import Link from "next/link";
import { Button } from "@/components/ui/button";
import { MoveLeft } from "lucide-react";

export default function NotFound() {
    return (
        <div className="flex flex-col items-center justify-center min-h-screen px-4 text-center">
            <div className="relative mb-8">
                <h1 className="text-[12rem] font-black text-primary/5 select-none">404</h1>
                <div className="absolute inset-0 flex items-center justify-center">
                    <div className="space-y-2">
                        <h2 className="text-3xl font-bold tracking-tight">Lost in the terminal?</h2>
                        <p className="text-muted-foreground">The page you're looking for doesn't exist.</p>
                    </div>
                </div>
            </div>

            <Button asChild className="rounded-full px-8 shadow-xl shadow-primary/20 hover:scale-105 transition-transform">
                <Link href="/app">
                    <MoveLeft className="mr-2 h-4 w-4" />
                    Back to Dashboard
                </Link>
            </Button>

            <div className="mt-12 text-sm text-muted-foreground/40 font-medium">
                THETA // Trust-based Travel Companions
            </div>
        </div>
    );
}
