import { test, expect } from "@playwright/test";
import fs from "fs";
import path from "path";

test.use({ trace: "on" });

test("explore feed shows default, filtered, and empty states with screenshots", async ({ page }) => {
    const responsePromise = page.waitForResponse(resp => {
        return resp.url().includes("/api/v1/trips/public") && resp.status() === 200;
    });

    await page.goto("/explore");
    const response = await responsePromise;
    const payload = await response.json();
    console.log("Public trips payload sample:", payload?.items?.[0]);

    await expect(page.getByTestId("trip-card").first()).toBeVisible();

    const screenshotDir = path.resolve(process.cwd(), "..", "..", "docs", "screenshots");
    fs.mkdirSync(screenshotDir, { recursive: true });
    await page.screenshot({ path: path.join(screenshotDir, "explore-default.png"), fullPage: true });

    await page.getByLabel("From airport").fill("HYD");
    await page.getByLabel("From airport").press("Enter");
    await page.getByLabel("To airport").fill("JFK");
    await page.getByLabel("To airport").press("Enter");
    await page.getByLabel("Start date").fill("2026-01-01");
    await page.getByLabel("End date").fill("2026-01-31");
    await page.getByRole("button", { name: "Search" }).click();

    await expect(page.getByTestId("trip-card").first()).toBeVisible();
    await page.screenshot({ path: path.join(screenshotDir, "explore-filtered.png"), fullPage: true });

    await page.getByLabel("Start date").fill("2032-01-01");
    await page.getByLabel("End date").fill("2032-01-05");
    await page.getByRole("button", { name: "Search" }).click();
    await expect(page.getByText("No trips match these filters")).toBeVisible();
    await page.screenshot({ path: path.join(screenshotDir, "explore-empty-state.png"), fullPage: true });
});
