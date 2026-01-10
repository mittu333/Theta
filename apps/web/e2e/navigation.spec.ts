import { test, expect } from "@playwright/test";
import path from "path";
import { loginViaUi } from "./helpers";

test.describe("Navigation and routing", () => {
    test("public explore loads without auth", async ({ page }) => {
        await page.goto("/explore");
        await expect(page.getByText(/Find a trusted travel companion/i)).toBeVisible();
    });

    test("unauthenticated users are redirected to login", async ({ page }) => {
        await page.goto("/app/dashboard");
        await expect(page).toHaveURL(/\/auth\/login\?returnUrl=/);
    });

    test("authenticated navigation and global search", async ({ page }) => {
        const screenshotDir = path.resolve(process.cwd(), "..", "..", "docs", "screenshots");
        await page.setViewportSize({ width: 1280, height: 720 });
        await loginViaUi(page, "traveler@demo.com", "Demo123!");
        await expect(page).toHaveURL(/\/app\/dashboard/);

        await page.screenshot({ path: path.join(screenshotDir, "nav-dashboard.png"), fullPage: true });

        await page.getByRole("link", { name: "Explore" }).first().click();
        await expect(page).toHaveURL(/\/explore/);
        await page.screenshot({ path: path.join(screenshotDir, "nav-explore-after-login.png"), fullPage: true });

        await page.goto("/app/dashboard");
        await page.getByRole("link", { name: "Settings" }).click();
        await expect(page).toHaveURL(/\/app\/settings/);
        await expect(page.getByRole("heading", { name: "Settings" })).toBeVisible();
        await page.screenshot({ path: path.join(screenshotDir, "nav-settings.png"), fullPage: true });

        await page.goto("/app/dashboard");
        const searchInput = page.getByPlaceholder("Search everything...");
        await searchInput.fill("HYD JFK");
        await searchInput.press("Enter");
        await expect(page).toHaveURL(/\/explore\?from=HYD&to=JFK/);
        await page.screenshot({ path: path.join(screenshotDir, "nav-global-search.png"), fullPage: true });
    });
});
