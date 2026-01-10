import { test, expect } from "@playwright/test";
import { apiCreateFlag, apiLogin, apiRegister, loginViaUi, API_BASE_URL } from "./helpers";

test("admin can resolve flags and ban users", async ({ page, request }) => {
    const suffix = Date.now();
    const userEmail = `flagged${suffix}@test.com`;
    const password = "Password123!";

    const flagged = await apiRegister(request, userEmail, password, "Flagged User");
    const adminLogin = await apiLogin(request, "admin@demo.com", "Demo123!");
    await apiCreateFlag(request, adminLogin.token, flagged.id);

    await loginViaUi(page, "admin@demo.com", "Demo123!", "/admin");
    await expect(page.getByText("Flags Queue")).toBeVisible();
    const resolveResponse = page.waitForResponse(resp => {
        return resp.url().includes("/api/v1/admin/flags/") && resp.request().method() === "POST";
    });
    await page.getByRole("button", { name: "Resolve" }).first().click();
    await resolveResponse;

    const banResponse = page.waitForResponse(resp => {
        return resp.url().includes("/api/v1/admin/users/") && resp.request().method() === "POST";
    });
    await page.getByRole("button", { name: "Ban" }).first().click();
    await banResponse;

    const loginRes = await request.post(`${API_BASE_URL}/auth/login`, {
        data: { email: userEmail, password }
    });
    expect(loginRes.ok()).toBeFalsy();
});
