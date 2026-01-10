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

const schema = z.object({
    name: z.string().min(2),
    email: z.string().email(),
    password: z.string().min(6),
});

export default function RegisterPage() {
    const searchParams = useSearchParams();
    const { register, handleSubmit, formState: { errors } } = useForm<z.infer<typeof schema>>({
        resolver: zodResolver(schema),
    });
    const [formError, setFormError] = useState<string | null>(null);

    const { login } = useAuth();
    const onSubmit = async (data: z.infer<typeof schema>) => {
        try {
            setFormError(null);
            const response = await fetchFromApi('/v1/auth/register', {
                method: 'POST',
                body: JSON.stringify({
                    email: data.email,
                    password: data.password,
                    fullName: data.name,
                }),
            });
            const redirectTarget = searchParams.get("returnUrl") || searchParams.get("redirect") || undefined;
            login(response.token, response.refreshToken, {
                id: response.id,
                name: response.fullName,
                email: response.email,
            }, redirectTarget);
        } catch (error: any) {
            setFormError(error.message || "Registration failed");
        }
    };

    return (
        <div className="flex h-screen items-center justify-center bg-muted/50">
            <Card className="w-full max-w-md">
                <CardHeader className="text-center">
                    <CardTitle className="text-2xl">Create an account</CardTitle>
                    <p className="text-sm text-muted-foreground">Join THETA to travel with trust</p>
                </CardHeader>
                <CardContent>
                    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
                        <div className="space-y-2">
                            <Input {...register("name")} placeholder="Full Name" />
                            {errors.name && <p className="text-xs text-destructive">{errors.name.message}</p>}
                        </div>
                        <div className="space-y-2">
                            <Input {...register("email")} placeholder="name@example.com" type="email" />
                            {errors.email && <p className="text-xs text-destructive">{errors.email.message}</p>}
                        </div>
                        <div className="space-y-2">
                            <Input {...register("password")} placeholder="Password" type="password" />
                            {errors.password && <p className="text-xs text-destructive">{errors.password.message}</p>}
                        </div>
                        <Button className="w-full" type="submit">Sign Up</Button>
                        {formError && <p className="text-xs text-destructive">{formError}</p>}
                    </form>
                    <div className="mt-4 text-center text-sm">
                        Already have an account? <Link href="/auth/login" className="underline">Sign in</Link>
                    </div>
                </CardContent>
            </Card>
        </div>
    );
}
