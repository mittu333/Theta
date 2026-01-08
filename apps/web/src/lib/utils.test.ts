import { expect, test } from 'vitest'
import { cn } from './utils'

test('cn utility merges classes correctly', () => {
    expect(cn('bg-red-500', 'text-white')).toBe('bg-red-500 text-white')
    expect(cn('p-4', 'p-2')).toBe('p-2') // Tailwind merge check
    expect(cn('flex', null, undefined, 'col-span-2')).toBe('flex col-span-2')
})
