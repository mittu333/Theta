"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useMutation } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Upload, CheckCircle } from "lucide-react";

const API_URL = process.env.NEXT_PUBLIC_API_BASE_URL || process.env.NEXT_PUBLIC_API_URL || "http://localhost:5121/api";

export default function VerificationPage() {
    const router = useRouter();
    const [step, setStep] = useState(1);
    const [files, setFiles] = useState<{ front?: File; back?: File; selfie?: File }>({});

    const uploadMutation = useMutation({
        mutationFn: async ({ file, type }: { file: File; type: string }) => {
            const formData = new FormData();
            formData.append("file", file);
            if (type === 'id') formData.append("side", step === 1 ? "front" : "back");

            const endpoint = type === 'id' ? '/v1/verification/upload-id' : '/v1/verification/upload-selfie';

            // Note: fetchFromApi needs multipart support adjustments or direct fetch
            // Simplified direct fetch for multipart
            const token = localStorage.getItem('token');
            const res = await fetch(`${API_URL}${endpoint}`, {
                method: 'POST',
                headers: { 'Authorization': `Bearer ${token}` }, // No Content-Type for multipart
                body: formData
            });
            if (!res.ok) throw new Error('Upload failed');
            return res.json();
        }
    });

    const submitMutation = useMutation({
        mutationFn: () => fetchFromApi('/v1/verification/submit', { method: 'POST' }),
        onSuccess: () => router.push('/app')
    });

    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>, key: string) => {
        if (e.target.files?.[0]) {
            setFiles(prev => ({ ...prev, [key]: e.target.files![0] }));
        }
    };

    const handleNext = async () => {
        if (step === 1 && files.front) {
            await uploadMutation.mutateAsync({ file: files.front, type: 'id' });
            setStep(2);
        } else if (step === 2 && files.back) {
            await uploadMutation.mutateAsync({ file: files.back, type: 'id' });
            setStep(3);
        } else if (step === 3 && files.selfie) {
            await uploadMutation.mutateAsync({ file: files.selfie, type: 'selfie' });
            await submitMutation.mutateAsync();
        }
    };

    return (
        <div className="flex h-screen items-center justify-center bg-slate-50">
            <Card className="w-full max-w-lg">
                <CardHeader>
                    <CardTitle>Verify your Identity</CardTitle>
                    <CardDescription>Step {step} of 3: {step === 1 ? "ID Front" : step === 2 ? "ID Back" : "Selfie"}</CardDescription>
                </CardHeader>
                <CardContent className="space-y-6">
                    <div className="border-2 border-dashed rounded-xl p-10 flex flex-col items-center justify-center text-center hover:bg-muted/50 transition-colors">
                        <Upload className="h-10 w-10 text-muted-foreground mb-4" />
                        <Input
                            type="file"
                            className="hidden"
                            id="file-upload"
                            onChange={(e) => handleFileChange(e, step === 1 ? 'front' : step === 2 ? 'back' : 'selfie')}
                        />
                        <label htmlFor="file-upload" className="cursor-pointer">
                            <span className="text-primary font-medium">Click to upload</span> or drag and drop
                        </label>
                        <p className="text-xs text-muted-foreground mt-2">JPG, PNG up to 10MB</p>
                        {((step === 1 && files.front) || (step === 2 && files.back) || (step === 3 && files.selfie)) && (
                            <div className="mt-4 flex items-center text-green-600">
                                <CheckCircle className="h-4 w-4 mr-2" /> File selected
                            </div>
                        )}
                    </div>

                    <Button className="w-full" onClick={handleNext} disabled={uploadMutation.isPending || submitMutation.isPending}>
                        {uploadMutation.isPending || submitMutation.isPending ? "Uploading..." : step === 3 ? "Submit Verification" : "Next Step"}
                    </Button>
                </CardContent>
            </Card>
        </div>
    );
}
