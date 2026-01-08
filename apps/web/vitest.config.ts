import { defineConfig } from 'vitest/config'
import react from '@vitejs/plugin-react'
import path from 'path'

export default defineConfig({
    test: {
        globals: true,
        include: ['src/**/*.test.{ts,tsx}'],
    },
})
