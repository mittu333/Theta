"use client";

import { TopNav } from "./TopNav";
import { Sidebar } from "./Sidebar";
import { BottomNav } from "./BottomNav";
import { RightPanel } from "./RightPanel";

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
                    <div className="mx-auto flex w-full max-w-6xl">
                        <div className="flex-1 py-6 px-4">
                            {children}
                        </div>
                        <RightPanel />
                    </div>
                </main>
            </div>
            <BottomNav />
        </div>
    );
}
