export type ModerationResult = { ok: true } | { ok: false; reason: string };

export function validateChatMessage(body: string): ModerationResult {
    const urlRegex = /https?:\/\/\S+/i;
    const obfuscatedUrlRegex = /hxxps?:\/\/\S+/i;
    const emailRegex = /[^@\s]+@[^@\s]+\.[^@\s]+/i;
    const phoneRegex = /\+?\d[\d\s().-]{7,}\d/;
    const keywordRegex = /\b(whatsapp|telegram)\b/i;

    if (urlRegex.test(body) || obfuscatedUrlRegex.test(body)) {
        return { ok: false, reason: "Links are not allowed in chat." };
    }
    if (emailRegex.test(body) || phoneRegex.test(body) || looksLikeObfuscatedEmail(body)) {
        return { ok: false, reason: "Contact details are not allowed in chat." };
    }
    if (keywordRegex.test(body)) {
        return { ok: false, reason: "External messaging is not allowed in chat." };
    }
    return { ok: true };
}

function looksLikeObfuscatedEmail(body: string) {
    const normalized = body.toLowerCase();
    if (!(normalized.includes(" at ") || normalized.includes("(at)"))) {
        return false;
    }
    return normalized.includes(" dot ") || normalized.includes("(dot)");
}
