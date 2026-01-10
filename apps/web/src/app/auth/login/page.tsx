"use client";

import Link from "next/link";
import { useState } from "react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import * as z from "zod";
import { fetchFromApi } from "@/lib/api";
import { useAuth } from "@/contexts/AuthContext";
import { useSearchParams } from "next/navigation";
// import { login } from "@/lib/auth"; // TODO: Implement auth lib

const schema = z.object({
    email: z.string().email(),
    password: z.string().min(6),
});

export default function LoginPage() {
    const searchParams = useSearchParams();
    const { register, handleSubmit, formState: { errors } } = useForm<z.infer<typeof schema>>({
        resolver: zodResolver(schema),
    });
    const [formError, setFormError] = useState<string | null>(null);

    const { login } = useAuth();
    const onSubmit = async (data: z.infer<typeof schema>) => {
        try {
            setFormError(null);
            const response = await fetchFromApi('/v1/auth/login', {
                method: 'POST',
                body: JSON.stringify(data),
            });
            const redirectTarget = searchParams.get("returnUrl") || searchParams.get("redirect") || undefined;
            login(response.token, response.refreshToken, {
                id: response.id,
                name: response.fullName,
                email: response.email,
            }, redirectTarget);
        } catch (error: any) {
            setFormError(error.message || "Login failed");
        }
    };

    return (
        <div className="flex h-screen items-center justify-center bg-muted/50">
            <Card className="w-full max-w-md">
                <CardHeader className="text-center">
                    <CardTitle className="text-2xl">Welcome back</CardTitle>
                    <p className="text-sm text-muted-foreground">Enter your credentials to sign in</p>
                </CardHeader>
                <CardContent>
                    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
                        <div className="space-y-2">
                            <Input {...register("email")} placeholder="name@example.com" type="email" />
                            {errors.email && <p className="text-xs text-destructive">{errors.email.message}</p>}
                        </div>
                        <div className="space-y-2">
                            <Input {...register("password")} placeholder="Password" type="password" />
                            {errors.password && <p className="text-xs text-destructive">{errors.password.message}</p>}
                        </div>
                        <Button className="w-full" type="submit">Sign In</Button>
                        {formError && <p className="text-xs text-destructive">{formError}</p>}
                    </form>
                    <div className="mt-4 text-center text-sm">
                        Don't have an account? <Link href="/auth/register" className="underline">Sign up</Link>
                    </div>
                </CardContent>
            </Card>
        </div>
    );
}
