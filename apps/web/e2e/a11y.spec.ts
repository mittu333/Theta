import { test, expect } from "@playwright/test";
import AxeBuilder from "@axe-core/playwright";
import { loginViaUi } from "./helpers";

async function expectNoCriticalViolations(page) {
    const mainCount = await page.locator("main").count();
    const builder = new AxeBuilder({ page });
    if (mainCount > 0) {
        builder.include("main");
    }
    const results = await builder.analyze();
    const critical = results.violations.filter(v => v.impact === "critical");
    expect(critical).toEqual([]);
}

test.setTimeout(60000);

test("a11y: explore and login", async ({ page }) => {
    await page.goto("/explore", { waitUntil: "domcontentloaded" });
    await expectNoCriticalViolations(page);

    await page.goto("/auth/login", { waitUntil: "domcontentloaded" });
    await expectNoCriticalViolations(page);
});

test("a11y: trips and chat", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app/trips");
    await page.waitForLoadState("domcontentloaded");
    await expectNoCriticalViolations(page);

    await page.goto("/app/messages", { waitUntil: "domcontentloaded" });
    await expectNoCriticalViolations(page);
});

test("a11y: admin", async ({ page }) => {
    await loginViaUi(page, "admin@demo.com", "Demo123!", "/admin");
    await page.waitForLoadState("domcontentloaded");
    await expectNoCriticalViolations(page);
});
