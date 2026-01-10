import { test, expect } from "@playwright/test";
import { loginViaUi } from "./helpers";

test("landing and explore load", async ({ page }) => {
    await page.goto("/");
    await expect(page.getByText("Explore Trips")).toBeVisible();
    await page.getByRole("link", { name: "Explore Trips" }).click();
    await expect(page).toHaveURL(/\/explore/);
});

test("demo login loads dashboard", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!");
    await expect(page.getByText("Good morning")).toBeVisible();
});
