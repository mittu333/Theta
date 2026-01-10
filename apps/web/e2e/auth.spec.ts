import { test, expect } from "@playwright/test";
import fs from "fs";
import path from "path";

test.use({ trace: "on" });

test("signup creates user and redirects to app", async ({ page }) => {
    const email = `user_${Date.now()}@example.test`;
    const screenshotDir = path.resolve(process.cwd(), "..", "..", "docs", "screenshots");
    fs.mkdirSync(screenshotDir, { recursive: true });

    await page.goto("/auth/register");
    await page.getByPlaceholder("Full Name").fill("Test User");
    await page.getByPlaceholder("name@example.com").fill(email);
    await page.getByPlaceholder("Password").fill("Demo123!");
    await page.getByRole("button", { name: "Sign Up" }).click();

    await expect(page.getByText("Good morning")).toBeVisible();
    await page.screenshot({ path: path.join(screenshotDir, "signup-success.png"), fullPage: true });
});

test("login works for demo user and opens dashboard", async ({ page }) => {
    const screenshotDir = path.resolve(process.cwd(), "..", "..", "docs", "screenshots");
    fs.mkdirSync(screenshotDir, { recursive: true });

    await page.goto("/auth/login");
    await page.getByPlaceholder("name@example.com").fill("traveler@demo.com");
    await page.getByPlaceholder("Password").fill("Demo123!");
    await page.getByRole("button", { name: "Sign In" }).click();

    await expect(page.getByText("Good morning")).toBeVisible();
    await page.screenshot({ path: path.join(screenshotDir, "login-dashboard.png"), fullPage: true });
});
