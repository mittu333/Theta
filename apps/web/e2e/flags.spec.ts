import { test, expect } from "@playwright/test";
import { apiLogin, loginViaUi, API_BASE_URL } from "./helpers";

test("feature flags off disable paid flows", async ({ page, request }) => {
    const res = await request.get(`${API_BASE_URL}/config/features`);
    const flags = await res.json();
    expect(flags.paymentsEnabled).toBeFalsy();

    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app/matches");
    await expect(page.getByText("Payments coming soon").first()).toBeVisible();

    const travelerLogin = await apiLogin(request, "traveler@demo.com", "Demo123!");
    const paidRes = await request.post(`${API_BASE_URL}/payments/checkout`, {
        headers: { Authorization: `Bearer ${travelerLogin.token}` },
        data: { bundleSize: 3 }
    });
    expect(paidRes.status()).toBe(501);
});
