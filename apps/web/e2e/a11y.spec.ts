import { test, expect } from "@playwright/test";
import AxeBuilder from "@axe-core/playwright";
import { loginViaUi } from "./helpers";

async function expectNoCriticalViolations(page) {
    const results = await new AxeBuilder({ page }).analyze();
    const critical = results.violations.filter(v => v.impact === "critical");
    expect(critical).toEqual([]);
}

test("a11y: explore and login", async ({ page }) => {
    await page.goto("/explore");
    await expectNoCriticalViolations(page);

    await page.goto("/auth/login");
    await expectNoCriticalViolations(page);
});

test("a11y: trips and chat", async ({ page }) => {
    await loginViaUi(page, "traveler@demo.com", "Demo123!", "/app/trips");
    await expectNoCriticalViolations(page);

    await page.goto("/app/chat");
    await expectNoCriticalViolations(page);
});

test("a11y: admin", async ({ page }) => {
    await loginViaUi(page, "admin@demo.com", "Demo123!", "/admin");
    await expectNoCriticalViolations(page);
});
