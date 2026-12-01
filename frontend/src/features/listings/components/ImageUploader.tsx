import { useRef, useState, type DragEvent } from 'react';
import { listingsApi } from '../api/listingsApi';
import { resolveImageUrl } from '../utils/listingImages';

interface ImageUploaderProps {
    value: string;
    onChange: (imageUrl: string) => void;
}

export function ImageUploader({ value, onChange }: ImageUploaderProps) {
    const inputRef = useRef<HTMLInputElement>(null);
    const [dragging, setDragging] = useState(false);
    const [uploadError, setUploadError] = useState<string | null>(null);
    const [uploading, setUploading] = useState(false);

    const handleFile = async (file: File) => {
        setUploadError(null);
        if (!file.type.startsWith('image/')) {
            setUploadError('Te rog selectează un fișier imagine (JPG, PNG, WebP).');
            return;
        }
        if (file.size > 5 * 1024 * 1024) {
            setUploadError('Imaginea depășește limita de 5 MB.');
            return;
        }

        setUploading(true);
        try {
            const serverImageUrl = await listingsApi.uploadImage(file);
            onChange(serverImageUrl);
        } catch (err) {
            setUploadError(
                err instanceof Error ? err.message : 'Eroare la încărcarea imaginii pe server.'
            );
        } finally {
            setUploading(false);
        }
    };

    const handleDrop = (e: DragEvent<HTMLDivElement>) => {
        e.preventDefault();
        setDragging(false);
        const file = e.dataTransfer.files?.[0];
        if (file) void handleFile(file);
    };

    const previewSrc = resolveImageUrl(value);

    return (
        <div className="space-y-3">
            <label className="block text-sm font-medium text-zinc-800">
                Fotografie produs
            </label>

            {previewSrc ? (
                <div className="relative overflow-hidden rounded-2xl border border-white/80 bg-white/50 shadow-sm">
                    <img
                        src={previewSrc}
                        alt="Previzualizare anunț"
                        className="h-60 w-full object-cover"
                    />
                    <div className="absolute right-3 top-3 flex gap-2">
                        <button
                            type="button"
                            onClick={() => inputRef.current?.click()}
                            className="rounded-full bg-white/90 px-3.5 py-1.5 text-xs font-semibold text-zinc-900 shadow-sm backdrop-blur-md transition hover:bg-white"
                        >
                            Schimbă poza
                        </button>
                        <button
                            type="button"
                            onClick={() => onChange('')}
                            className="rounded-full bg-rose-600/90 px-3.5 py-1.5 text-xs font-semibold text-white shadow-sm backdrop-blur-md transition hover:bg-rose-600"
                        >
                            Șterge
                        </button>
                    </div>
                </div>
            ) : (
                <div
                    onDragOver={(e) => {
                        e.preventDefault();
                        setDragging(true);
                    }}
                    onDragLeave={() => setDragging(false)}
                    onDrop={handleDrop}
                    onClick={() => inputRef.current?.click()}
                    className={`flex cursor-pointer flex-col items-center justify-center rounded-2xl border-2 border-dashed px-6 py-10 text-center transition ${
                        dragging
                            ? 'border-zinc-900 bg-white/85'
                            : 'border-zinc-300/90 bg-white/45 hover:border-zinc-500 hover:bg-white/70'
                    }`}
                >
                    <div className="mb-3 flex h-12 w-12 items-center justify-center rounded-2xl bg-zinc-900/5 text-xl">
                        📷
                    </div>
                    <p className="text-sm font-semibold text-zinc-800">
                        {uploading
                            ? 'Se încarcă imaginea pe server...'
                            : 'Trage o poză aici sau apasă pentru a încărca'}
                    </p>
                    <p className="mt-1 text-xs text-zinc-500">
                        JPG, PNG sau WebP • max 5 MB
                    </p>
                </div>
            )}

            <input
                ref={inputRef}
                type="file"
                accept="image/jpeg,image/png,image/webp"
                className="hidden"
                onChange={(e) => {
                    const file = e.target.files?.[0];
                    if (file) void handleFile(file);
                    e.target.value = '';
                }}
            />

            {uploadError && (
                <p className="text-xs font-medium text-rose-600">{uploadError}</p>
            )}
        </div>
    );
}