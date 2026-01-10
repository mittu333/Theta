import { useEffect, useState } from "react";
import { Button } from "@/components/ui/button";

interface AdSlotProps {
    id: "bottom-banner" | "right-rail";
    sizeLabel: string;
    className?: string;
    positionLabel: string;
}

export function AdSlot({ id, sizeLabel, className, positionLabel }: AdSlotProps) {
    const [hidden, setHidden] = useState(false);

    useEffect(() => {
        const stored = typeof window !== "undefined" ? localStorage.getItem(`ad-hidden-${id}`) : null;
        if (stored === "1") {
            setHidden(true);
        }
    }, [id]);

    if (hidden) return null;

    const handleClose = () => {
        localStorage.setItem(`ad-hidden-${id}`, "1");
        setHidden(true);
    };

    return (
        <div className={className} data-testid={`ad-${id}`}>
            <div className="pointer-events-none relative w-full overflow-hidden rounded-2xl border border-border bg-white p-4 shadow-sm">
                <div className="flex items-start justify-between gap-4">
                    <div>
                        <p className="text-[10px] uppercase tracking-wider text-muted-foreground">Sponsored</p>
                        <p className="text-sm font-semibold text-slate-900">Fly smarter with priority support</p>
                        <p className="text-xs text-muted-foreground">Upgrade your travel experience in minutes.</p>
                        <div className="mt-3 inline-flex rounded-full bg-primary px-3 py-1 text-xs font-semibold text-primary-foreground">
                            Learn more
                        </div>
                    </div>
                    <Button
                        type="button"
                        variant="ghost"
                        size="icon"
                        aria-label={`Close ${positionLabel} ad`}
                        onClick={handleClose}
                        className="h-8 w-8 pointer-events-auto"
                    >
                        X
                    </Button>
                </div>
                <div className="mt-3 text-[10px] text-muted-foreground">{sizeLabel}</div>
            </div>
        </div>
    );
}
