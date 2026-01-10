import { APIRequestContext, Page, expect } from "@playwright/test";

const API_BASE_URL = process.env.API_BASE_URL ?? "http://127.0.0.1:5121/api/v1";
const MAX_RETRIES = 30;

async function waitForApiReady(request: APIRequestContext) {
    for (let attempt = 0; attempt < MAX_RETRIES; attempt += 1) {
        try {
            const res = await request.get(`${API_BASE_URL}/config/features`);
            if (res.ok()) return;
        } catch {
            // ignore
        }
        await new Promise(resolve => setTimeout(resolve, 1000));
    }
    throw new Error("API did not become ready in time.");
}

export async function loginViaUi(page: Page, email: string, password: string, redirect?: string) {
    await waitForApiReady(page.request);
    const url = redirect ? `/auth/login?redirect=${encodeURIComponent(redirect)}` : "/auth/login";
    await page.goto(url);
    await page.getByPlaceholder("name@example.com").fill(email);
    await page.getByPlaceholder("Password").fill(password);
    await page.getByRole("button", { name: "Sign In" }).click();
    await page.waitForURL(current => !current.pathname.startsWith("/auth/login"), { timeout: 60000 });
}

export async function apiLogin(request: APIRequestContext, email: string, password: string) {
    const res = await request.post(`${API_BASE_URL}/auth/login`, {
        data: { email, password }
    });
    expect(res.ok()).toBeTruthy();
    return res.json();
}

export async function apiRegister(request: APIRequestContext, email: string, password: string, fullName: string) {
    const res = await request.post(`${API_BASE_URL}/auth/register`, {
        data: { email, password, fullName }
    });
    expect(res.ok()).toBeTruthy();
    return res.json();
}

export async function apiCreateTrip(request: APIRequestContext, token: string) {
    const res = await request.post(`${API_BASE_URL}/trips`, {
        headers: { Authorization: `Bearer ${token}` },
        data: {
            fromAirport: "SFO",
            toAirport: "JFK",
            windowStart: new Date(Date.now() + 7 * 24 * 60 * 60 * 1000).toISOString(),
            windowEnd: new Date(Date.now() + 8 * 24 * 60 * 60 * 1000).toISOString(),
            offerAmount: 75,
            notes: "Need help with bags"
        }
    });
    expect(res.ok()).toBeTruthy();
    return res.json();
}

export async function apiCreateFlag(request: APIRequestContext, token: string, targetUserId: string) {
    const res = await request.post(`${API_BASE_URL}/flags`, {
        headers: { Authorization: `Bearer ${token}` },
        data: { targetUserId, reason: "Test flag" }
    });
    expect(res.ok()).toBeTruthy();
}

export { API_BASE_URL };
