import { test, expect } from "@playwright/test";
import { apiCreateTrip, apiLogin, apiRegister, loginViaUi, API_BASE_URL } from "./helpers";

test("core flow: propose, accept, onboarding, chat moderation", async ({ page, request }) => {
    const suffix = Date.now();
    const travelerEmail = `traveler${suffix}@test.com`;
    const companionEmail = `companion${suffix}@test.com`;
    const password = "Password123!";

    const traveler = await apiRegister(request, travelerEmail, password, "Traveler Test");
    const companion = await apiRegister(request, companionEmail, password, "Companion Test");
    const travelerLogin = await apiLogin(request, travelerEmail, password);
    const trip = await apiCreateTrip(request, travelerLogin.token);

    await loginViaUi(page, companionEmail, password, `/app/trips/${trip.id}`);
    await page.getByRole("button", { name: "Propose Match" }).click();
    await page.goto("/app/matches");
    await expect(page.getByText("Proposed")).toBeVisible();

    await page.evaluate(() => {
        localStorage.clear();
    });

    await loginViaUi(page, travelerEmail, password, "/app/matches");
    await page.getByRole("button", { name: "Accept" }).click();
    await page.waitForURL(/\/onboarding\/profile/);
    await page.getByRole("link", { name: "Finish profile" }).click();
    await page.waitForURL("/profile/edit");
    await request.post(`${API_BASE_URL}/profiles`, {
        headers: { Authorization: `Bearer ${travelerLogin.token}` },
        data: {
            displayName: "Traveler Test",
            bio: "Traveler bio",
            languages: ["English"],
            ageRange: "26-35",
            contactPhone: null,
            profileImageUrl: null,
            isAvailableAsCompanion: true
        }
    });
    await page.goto("/app/matches");

    const matchesRes = await request.get(`${API_BASE_URL}/matches`, {
        headers: { Authorization: `Bearer ${travelerLogin.token}` }
    });
    const matches = await matchesRes.json();
    const matchId = matches[0].id;

    await page.goto(`/app/messages?matchId=${matchId}`);
    await page.getByPlaceholder("Type a message...").fill("Hello there");
    const sendResponse = page.waitForResponse(resp => resp.url().includes(`/api/v1/chats/`) && resp.request().method() === "POST");
    await page.locator("form button[type=submit]").click();
    await sendResponse;
    await expect(page.getByText("Hello there")).toBeVisible({ timeout: 10000 });

    await page.getByPlaceholder("Type a message...").fill("http://example.com");
    await page.locator("form button[type=submit]").click();
    await expect(page.getByText("Links are not allowed in chat.")).toBeVisible();
});
