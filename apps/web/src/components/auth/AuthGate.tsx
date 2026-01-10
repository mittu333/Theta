"use client";

import { useEffect } from "react";
import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { useAuth } from "@/contexts/AuthContext";

export function AuthGate({ children }: { children: React.ReactNode }) {
    const { token, isLoading } = useAuth();
    const router = useRouter();
    const pathname = usePathname();
    const searchParams = useSearchParams();

    useEffect(() => {
        if (isLoading || token) return;
        const search = searchParams.toString();
        const returnUrl = search ? `${pathname}?${search}` : pathname;
        router.replace(`/auth/login?returnUrl=${encodeURIComponent(returnUrl)}`);
    }, [isLoading, token, pathname, searchParams, router]);

    if (isLoading) {
        return (
            <div className="flex min-h-[60vh] items-center justify-center text-sm text-muted-foreground">
                Loading your workspace...
            </div>
        );
    }

    if (!token) {
        return null;
    }

    return <>{children}</>;
}
