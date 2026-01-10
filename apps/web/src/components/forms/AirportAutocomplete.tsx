import { useEffect, useMemo, useState } from "react";
import { Input } from "@/components/ui/input";
import { filterAirports, formatAirportLabel, getAirportByCode, isValidAirportCode } from "@/lib/airports";

interface AirportAutocompleteProps {
    label: string;
    value: string;
    onChange: (value: string) => void;
    error?: string;
}

export function AirportAutocomplete({ label, value, onChange, error }: AirportAutocompleteProps) {
    const [query, setQuery] = useState(value);
    const [open, setOpen] = useState(false);
    const [activeIndex, setActiveIndex] = useState(0);
    const options = useMemo(() => filterAirports(query).slice(0, 12), [query]);

    useEffect(() => {
        setQuery(value);
    }, [value]);

    const selectOption = (code: string) => {
        const next = code.toUpperCase();
        onChange(next);
        setQuery(next);
        setOpen(false);
    };

    const handleBlur = () => {
        setTimeout(() => {
            setOpen(false);
            const trimmed = query.trim();
            if (!trimmed) {
                onChange("");
                return;
            }
            const code = trimmed.toUpperCase();
            if (isValidAirportCode(code)) {
                onChange(code);
                setQuery(code);
                return;
            }
            onChange("");
            setQuery("");
        }, 120);
    };

    const handleKeyDown = (event: React.KeyboardEvent<HTMLInputElement>) => {
        if (!open && (event.key === "ArrowDown" || event.key === "ArrowUp")) {
            setOpen(true);
            return;
        }
        if (!open) return;

        if (event.key === "ArrowDown") {
            event.preventDefault();
            setActiveIndex(index => Math.min(index + 1, options.length - 1));
        } else if (event.key === "ArrowUp") {
            event.preventDefault();
            setActiveIndex(index => Math.max(index - 1, 0));
        } else if (event.key === "Enter") {
            event.preventDefault();
            if (options[activeIndex]) {
                selectOption(options[activeIndex].code);
            } else if (isValidAirportCode(query)) {
                selectOption(query);
            }
        }
    };

    const helper = value ? getAirportByCode(value) : null;

    return (
        <div className="relative">
            <Input
                aria-label={label}
                placeholder={label}
                value={query}
                onFocus={() => setOpen(true)}
                onBlur={handleBlur}
                onChange={event => {
                    setQuery(event.target.value);
                    setOpen(true);
                    setActiveIndex(0);
                }}
                onKeyDown={handleKeyDown}
            />
            {helper && !open && (
                <div className="mt-1 text-xs text-muted-foreground">{formatAirportLabel(helper)}</div>
            )}
            {error && <p className="mt-1 text-xs text-destructive">{error}</p>}
            {open && options.length > 0 && (
                <div className="absolute z-20 mt-2 w-full rounded-md border border-border bg-background shadow-lg">
                    {options.map((airport, index) => (
                        <button
                            key={airport.code}
                            type="button"
                            onMouseDown={event => event.preventDefault()}
                            onClick={() => selectOption(airport.code)}
                            className={`flex w-full items-start gap-2 px-3 py-2 text-left text-xs ${
                                index === activeIndex ? "bg-muted text-foreground" : "text-muted-foreground"
                            }`}
                        >
                            <span className="min-w-[36px] font-semibold text-foreground">{airport.code}</span>
                            <span className="leading-snug">{formatAirportLabel(airport)}</span>
                        </button>
                    ))}
                </div>
            )}
        </div>
    );
}
