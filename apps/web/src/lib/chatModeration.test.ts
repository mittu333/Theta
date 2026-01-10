import { expect, test } from "vitest";
import { validateChatMessage } from "./chatModeration";

test("chat moderation blocks urls, emails, phones, and keywords", () => {
    expect(validateChatMessage("https://example.com").ok).toBe(false);
    expect(validateChatMessage("hxxps://example.com").ok).toBe(false);
    expect(validateChatMessage("email me at test@example.com").ok).toBe(false);
    expect(validateChatMessage("call me +1 (518) 123-4567").ok).toBe(false);
    expect(validateChatMessage("message me on whatsapp").ok).toBe(false);
});

test("chat moderation blocks obfuscated emails", () => {
    expect(validateChatMessage("john (at) gmail (dot) com").ok).toBe(false);
});

test("chat moderation allows normal messages", () => {
    expect(validateChatMessage("See you at the gate").ok).toBe(true);
});
