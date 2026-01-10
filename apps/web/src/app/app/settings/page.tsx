"use client";

import { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { useAuth } from "@/contexts/AuthContext";

type Visibility = "public" | "matched" | "private";

type SettingsState = {
    visibility: Visibility;
    hideAge: boolean;
    emailNotifications: boolean;
    inAppNotifications: boolean;
    matchUpdates: boolean;
    messageAlerts: boolean;
    preferredLanguage: string;
    theme: "light" | "dark";
};

const DEFAULT_SETTINGS: SettingsState = {
    visibility: "public",
    hideAge: false,
    emailNotifications: true,
    inAppNotifications: true,
    matchUpdates: true,
    messageAlerts: true,
    preferredLanguage: "English",
    theme: "light"
};

const LANGUAGE_OPTIONS = [
    "English",
    "Hindi",
    "Telugu",
    "Tamil",
    "Kannada",
    "Malayalam",
    "Marathi",
    "Gujarati",
    "Punjabi"
];

export default function SettingsPage() {
    const { user, logout } = useAuth();
    const [settings, setSettings] = useState<SettingsState>(DEFAULT_SETTINGS);

    useEffect(() => {
        const stored = localStorage.getItem("theta.settings");
        if (stored) {
            try {
                const parsed = JSON.parse(stored) as SettingsState;
                setSettings({ ...DEFAULT_SETTINGS, ...parsed });
            } catch {
                setSettings(DEFAULT_SETTINGS);
            }
        }
    }, []);

    useEffect(() => {
        localStorage.setItem("theta.settings", JSON.stringify(settings));
    }, [settings]);

    const visibilityLabel = useMemo(() => {
        switch (settings.visibility) {
            case "matched":
                return "Only matched";
            case "private":
                return "Private";
            default:
                return "Public";
        }
    }, [settings.visibility]);

    return (
        <div className="max-w-3xl mx-auto space-y-8">
            <header>
                <h1 className="text-3xl font-semibold">Settings</h1>
                <p className="text-sm text-muted-foreground">Manage your account, privacy, and notification preferences.</p>
            </header>

            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle className="text-base">Account</CardTitle>
                </CardHeader>
                <CardContent className="space-y-4">
                    <div className="space-y-2">
                        <label className="text-xs font-medium">Email</label>
                        <Input value={user?.email || "email@example.com"} readOnly />
                    </div>
                    <div className="flex flex-wrap gap-3">
                        <Button variant="outline" asChild>
                            <Link href="/auth/forgot">Reset password</Link>
                        </Button>
                        <Button variant="destructive" onClick={logout}>Log out</Button>
                    </div>
                </CardContent>
            </Card>

            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle className="text-base">Privacy</CardTitle>
                </CardHeader>
                <CardContent className="space-y-4">
                    <div>
                        <label className="text-xs font-medium">Profile visibility</label>
                        <div className="mt-2 flex flex-wrap gap-2">
                            {(["public", "matched", "private"] as Visibility[]).map(option => (
                                <button
                                    key={option}
                                    type="button"
                                    onClick={() => setSettings(prev => ({ ...prev, visibility: option }))}
                                    className={`rounded-full border px-3 py-1 text-xs ${
                                        settings.visibility === option
                                            ? "border-primary bg-primary/10 text-primary"
                                            : "border-border text-muted-foreground"
                                    }`}
                                >
                                    {option === "matched" ? "Only matched" : option.charAt(0).toUpperCase() + option.slice(1)}
                                </button>
                            ))}
                        </div>
                        <p className="text-xs text-muted-foreground mt-2">Currently: {visibilityLabel}</p>
                    </div>
                    <label className="flex items-center gap-2 text-xs font-medium">
                        <input
                            type="checkbox"
                            className="h-4 w-4 rounded border-input"
                            checked={settings.hideAge}
                            onChange={(event) => setSettings(prev => ({ ...prev, hideAge: event.target.checked }))}
                        />
                        Hide my age range from public view
                    </label>
                    <div className="flex items-center justify-between rounded-lg border p-3 text-xs text-muted-foreground">
                        <span>Blocked profiles</span>
                        <Button variant="outline" size="sm">Manage</Button>
                    </div>
                </CardContent>
            </Card>

            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle className="text-base">Notifications</CardTitle>
                </CardHeader>
                <CardContent className="space-y-3 text-sm">
                    {[
                        { key: "emailNotifications", label: "Email notifications" },
                        { key: "inAppNotifications", label: "In-app notifications" },
                        { key: "matchUpdates", label: "Match updates" },
                        { key: "messageAlerts", label: "Message alerts" }
                    ].map((item) => (
                        <label key={item.key} className="flex items-center justify-between text-sm">
                            <span>{item.label}</span>
                            <input
                                type="checkbox"
                                className="h-4 w-4 rounded border-input"
                                checked={settings[item.key as keyof SettingsState] as boolean}
                                onChange={(event) =>
                                    setSettings(prev => ({
                                        ...prev,
                                        [item.key]: event.target.checked
                                    }))
                                }
                            />
                        </label>
                    ))}
                </CardContent>
            </Card>

            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle className="text-base">Safety</CardTitle>
                </CardHeader>
                <CardContent className="space-y-3 text-sm">
                    <Button variant="outline" asChild>
                        <Link href="/app/flags/new">Report a problem</Link>
                    </Button>
                    <Button variant="outline" asChild>
                        <Link href="/safety">Safety guidelines</Link>
                    </Button>
                    <Button variant="destructive" disabled>
                        Request account deletion (coming soon)
                    </Button>
                </CardContent>
            </Card>

            <Card className="rounded-2xl">
                <CardHeader>
                    <CardTitle className="text-base">App preferences</CardTitle>
                </CardHeader>
                <CardContent className="space-y-4 text-sm">
                    <div className="space-y-2">
                        <label className="text-xs font-medium">Default language</label>
                        <select
                            className="h-10 w-full rounded-md border border-input bg-background px-3 text-sm"
                            value={settings.preferredLanguage}
                            onChange={(event) => setSettings(prev => ({ ...prev, preferredLanguage: event.target.value }))}
                        >
                            {LANGUAGE_OPTIONS.map((lang) => (
                                <option key={lang} value={lang}>{lang}</option>
                            ))}
                        </select>
                    </div>
                    <div className="flex items-center justify-between">
                        <span>Theme</span>
                        <select
                            className="h-10 rounded-md border border-input bg-background px-3 text-sm"
                            value={settings.theme}
                            onChange={(event) => setSettings(prev => ({ ...prev, theme: event.target.value as SettingsState["theme"] }))}
                        >
                            <option value="light">Light</option>
                            <option value="dark">Dark (preview)</option>
                        </select>
                    </div>
                </CardContent>
            </Card>
        </div>
    );
}
