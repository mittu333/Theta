"use client";

import { TopNav } from "./TopNav";
import { Sidebar } from "./Sidebar";
import { BottomNav } from "./BottomNav";

interface AppShellProps {
    children: React.ReactNode;
}

export function AppShell({ children }: AppShellProps) {
    return (
        <div className="min-h-screen bg-background">
            <TopNav />
            <div className="flex">
                <Sidebar />
                <main className="flex-1 pb-16 pt-0 md:pl-64 md:pb-0">
                    <div className="container py-6 max-w-5xl mx-auto">
                        {children}
                    </div>
                </main>
            </div>
            <BottomNav />
        </div>
    );
}
