"use client";

import Link from "next/link";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";

export default function ForgotPasswordPage() {
    return (
        <div className="flex h-screen items-center justify-center bg-muted/50">
            <Card className="w-full max-w-md">
                <CardHeader className="text-center">
                    <CardTitle className="text-2xl">Reset your password</CardTitle>
                    <p className="text-sm text-muted-foreground">We'll email you a reset link.</p>
                </CardHeader>
                <CardContent className="space-y-4">
                    <Input placeholder="name@example.com" type="email" />
                    <Button className="w-full" type="button" disabled>
                        Send reset link (coming soon)
                    </Button>
                    <div className="text-center text-sm">
                        <Link href="/auth/login" className="underline">Back to sign in</Link>
                    </div>
                </CardContent>
            </Card>
        </div>
    );
}
