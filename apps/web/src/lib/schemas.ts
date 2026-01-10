import { z } from "zod";

export const loginSchema = z.object({
    email: z.string().email(),
    password: z.string().min(6),
});

export const tripSchema = z.object({
    fromAirport: z.string().min(3).max(3),
    toAirport: z.string().min(3).max(3),
    date: z.string().min(1),
    offerAmount: z.coerce.number().min(0),
});

export const profileSchema = z.object({
    displayName: z.string().min(2),
    bio: z.string().optional(),
    languages: z.array(z.string()).min(1),
    ageRange: z.string().min(2),
});
