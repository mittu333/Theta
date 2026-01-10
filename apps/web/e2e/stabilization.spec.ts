import { test, expect } from "@playwright/test";
import fs from "fs";
import path from "path";
import { loginViaUi } from "./helpers";

const screenshotDir = path.resolve(process.cwd(), "..", "..", "docs", "screenshots");

test.beforeAll(() => {
    fs.mkdirSync(screenshotDir, { recursive: true });
});

test("e2e login works", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app");
    await expect(page.getByText("Good morning")).toBeVisible();
});

test("e2e post travel request works", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app/trips/new");

    await page.getByLabel("From airport").fill("SFO");
    await page.getByLabel("From airport").press("Enter");
    await page.getByLabel("To airport").fill("JFK");
    await page.getByLabel("To airport").press("Enter");
    await page.getByLabel("Travel Date").fill("2026-02-10");
    await page.getByLabel("Offer Amount ($)").fill("120");

    await page.getByRole("button", { name: "Post Request" }).click();
    await page.waitForURL("/app/trips");
    await expect(page.getByTestId("trip-card").first()).toBeVisible();

    await page.screenshot({ path: path.join(screenshotDir, "e2e-post-trip-success.png"), fullPage: true });
});

test("e2e my trips page works", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app/trips");
    await expect(page.getByTestId("trip-card").first()).toBeVisible();
    await page.screenshot({ path: path.join(screenshotDir, "e2e-my-trips.png"), fullPage: true });
});

test("e2e messages works", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app/messages");
    await expect(page.getByTestId("chat-thread").first()).toBeVisible();
    await page.getByTestId("chat-thread").first().click();
    await page.getByPlaceholder("Type a message...").fill("Hello");
    await page.getByRole("button", { name: "Send message" }).click();
    await expect(page.getByText("Hello")).toBeVisible();
    await page.screenshot({ path: path.join(screenshotDir, "e2e-messages.png"), fullPage: true });
});

test("e2e contacts pagination and filters", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app/contacts");
    const cards = page.getByTestId("contact-card");
    await expect(cards.first()).toBeVisible();
    const count = await cards.count();
    expect(count).toBeLessThanOrEqual(12);

    const firstName = await cards.first().locator("p").first().innerText();
    await page.getByPlaceholder("Search by name").fill(firstName.split(" ")[0]);
    await expect(cards.first()).toBeVisible();
    await page.getByLabel("Age range").selectOption("26-35");

    await page.screenshot({ path: path.join(screenshotDir, "e2e-contacts-pagination.png"), fullPage: true });
});

test("e2e ad slots render", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app");
    await page.setViewportSize({ width: 1365, height: 900 });
    await expect(page.getByTestId("ad-bottom-banner")).toBeVisible();
    await expect(page.getByTestId("ad-right-rail")).toBeVisible();
    await page.screenshot({ path: path.join(screenshotDir, "e2e-ads.png"), fullPage: true });
});
