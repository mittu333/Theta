"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/contexts/AuthContext";

export default function AuthLayout({ children }: { children: React.ReactNode }) {
    const { token, isLoading } = useAuth();
    const router = useRouter();

    useEffect(() => {
        if (!isLoading && token) {
            router.replace("/app/dashboard");
        }
    }, [isLoading, token, router]);

    if (token) {
        return null;
    }

    return <>{children}</>;
}
