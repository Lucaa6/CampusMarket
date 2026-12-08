export function DaySeparator({ label }: { label: string }) {
    return (
        <div className="flex items-center gap-3 py-2" role="separator" aria-label={label}>
            <div className="h-px flex-1 bg-zinc-300/50" />
            <span className="rounded-full bg-white/70 px-3 py-0.5 text-[11px] font-medium text-zinc-500">
                {label}
            </span>
            <div className="h-px flex-1 bg-zinc-300/50" />
        </div>
    );
}
