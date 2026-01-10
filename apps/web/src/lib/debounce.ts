export type DebouncedCallback<TArgs extends unknown[]> = {
    (...args: TArgs): void;
    cancel: () => void;
};

export function createDebouncedCallback<TArgs extends unknown[]>(
    callback: (...args: TArgs) => void,
    delayMs: number
): DebouncedCallback<TArgs> {
    let timer: ReturnType<typeof setTimeout> | null = null;

    const debounced = (...args: TArgs) => {
        if (timer) clearTimeout(timer);
        timer = setTimeout(() => callback(...args), delayMs);
    };

    debounced.cancel = () => {
        if (timer) clearTimeout(timer);
    };

    return debounced;
}
