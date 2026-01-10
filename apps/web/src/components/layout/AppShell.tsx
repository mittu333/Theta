"use client";

import { TopNav } from "./TopNav";
import { Sidebar } from "./Sidebar";
import { BottomNav } from "./BottomNav";
import { RightPanel } from "./RightPanel";
import { AdSlot } from "@/components/ads/AdSlot";

interface AppShellProps {
    children: React.ReactNode;
}

export function AppShell({ children }: AppShellProps) {
    return (
        <div className="min-h-screen bg-background">
            <TopNav />
            <div className="flex">
                <Sidebar />
                <main className="flex-1 pb-28 pt-0 md:pl-64 md:pb-24">
                    <div className="mx-auto flex w-full max-w-6xl">
                        <div className="flex-1 py-6 px-4">
                            {children}
                        </div>
                        <RightPanel />
                    </div>
                </main>
            </div>
            <div className="fixed bottom-16 left-0 right-0 z-40 px-4 md:bottom-4 md:px-6">
                <AdSlot
                    id="bottom-banner"
                    sizeLabel="Responsive banner"
                    positionLabel="bottom banner"
                />
            </div>
            <BottomNav />
        </div>
    );
}
