import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { listingsApi } from '../../listings/api/listingsApi';
import { ListingCard } from '../../listings/components/ListingCard';
import { getListingPrice, type ListingDto } from '../../listings/types/listing.types';
import { getListingImage } from '../../listings/utils/listingImages';

export function HomePage() {
    const [recentListings, setRecentListings] = useState<ListingDto[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        listingsApi
            .getAll({
                search: '',
                category: '',
                condition: '',
                status: '',
                minPrice: '',
                maxPrice: '',
                page: 1,
                pageSize: 4,
            })
            .then((res) => setRecentListings(res.items))
            .catch(() => setRecentListings([]))
            .finally(() => setLoading(false));
    }, []);

    const heroItems = recentListings.slice(0, 2);

    return (
        <div className="space-y-16 pt-4">
            <section className="grid grid-cols-1 items-center gap-10 lg:grid-cols-12">
                <div className="space-y-6 lg:col-span-6">
                    <div className="inline-flex items-center gap-2 rounded-full border border-white/80 bg-white/65 px-3.5 py-1.5 text-xs font-semibold text-zinc-700 shadow-sm backdrop-blur-md">
                        <span className="h-2 w-2 rounded-full bg-emerald-500" />
                        Marketplace exclusiv pentru studenți
                    </div>

                    <h1 className="text-4xl font-extrabold leading-[1.08] tracking-tight text-zinc-950 sm:text-5xl">
                        Cumpără și vinde inteligent în campus.
                    </h1>

                    <p className="max-w-lg text-base leading-relaxed text-zinc-600 sm:text-lg">
                        Market pentru laptopuri, cărți, gadgeturi și alte obiecte.
                        Rezervă obiectul pe o perioadă de 48h, întâlnește-te în campus cu vânzătorul, totul fără comisioane.
                    </p>

                    <div className="flex flex-wrap items-center gap-3 pt-1">
                        <Link
                            to="/catalog"
                            className="rounded-full bg-zinc-900 px-6 py-3 text-sm font-semibold text-white shadow-md transition hover:bg-zinc-800"
                        >
                            Explorează catalogul 
                        </Link>
                        <Link
                            to="/listings/new"
                            className="glass-card rounded-full px-6 py-3 text-sm font-semibold text-zinc-900 transition hover:bg-white"
                        >
                            Adaugă anunț
                        </Link>
                    </div>
                </div>

                <div className="relative lg:col-span-6">
                    <div className="grid grid-cols-2 gap-4 sm:gap-5">
                        {heroItems.length > 0 ? (
                            heroItems.map((item, index) => {
                                const { amount, currency } = getListingPrice(item);
                                const img = getListingImage(item);
                                return (
                                    <Link
                                        key={item.id}
                                        to={`/listings/${item.id}`}
                                        className={`glass-card group overflow-hidden rounded-3xl p-3.5 transition duration-300 hover:-translate-y-1 ${
                                            index === 1 ? 'mt-8' : ''
                                        }`}
                                    >
                                        <div className="relative h-36 overflow-hidden rounded-2xl bg-gradient-to-br from-orange-100/70 via-white to-violet-100/70">
                                            {img ? (
                                                <img
                                                    src={img}
                                                    alt={item.title}
                                                    className="h-full w-full object-cover transition duration-300 group-hover:scale-105"
                                                />
                                            ) : (
                                                <div className="flex h-full items-center justify-center text-3xl text-zinc-400">
                                                    {item.category === 'Laptops'
                                                        ? '💻'
                                                        : item.category === 'Books'
                                                            ? '📚'
                                                            : '🎧'}
                                                </div>
                                            )}
                                            <span className="absolute right-2.5 top-2.5 rounded-full bg-emerald-500/90 px-2.5 py-0.5 text-[11px] font-semibold text-white backdrop-blur-md">
                        {item.status}
                      </span>
                                        </div>
                                        <div className="mt-3 px-1">
                                            <p className="truncate text-sm font-semibold text-zinc-900">
                                                {item.title}
                                            </p>
                                            <p className="mt-0.5 text-base font-semibold text-zinc-950">
                                                {amount} {currency}
                                            </p>
                                        </div>
                                    </Link>
                                );
                            })
                        ) : (
                            <>
                                <div className="glass-card rounded-3xl p-5">
                                    <div className="flex h-32 items-center justify-center rounded-2xl bg-gradient-to-br from-orange-100/80 to-violet-100/70 text-4xl">
                                        💻
                                    </div>
                                    <p className="mt-3 text-sm font-semibold text-zinc-900">Laptopuri & Tech</p>
                                    <p className="text-xs text-zinc-500">Verificate de colegii tăi</p>
                                </div>
                                <div className="glass-card mt-8 rounded-3xl p-5">
                                    <div className="flex h-32 items-center justify-center rounded-2xl bg-gradient-to-br from-sky-100/80 to-orange-100/70 text-4xl">
                                        📚
                                    </div>
                                    <p className="mt-3 text-sm font-semibold text-zinc-900">Cărți & Cursuri</p>
                                    <p className="text-xs text-zinc-500">Prețuri de student</p>
                                </div>
                            </>
                        )}
                    </div>
                </div>
            </section>

            <section className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                {[
                    {
                        icon: '⚡',
                        title: 'Publici în 30 de secunde',
                        desc: 'Încarci poza produsului, primești sugestie de preț și anunțul intră instant în catalog.',
                    },
                    {
                        icon: '🔒',
                        title: 'Rezervare sigură 48h',
                        desc: 'Blochezi produsul cu un singur click pentru a nu fi rezervat de altcineva.',
                    },
                    {
                        icon: '🎓',
                        title: 'Direct în campus',
                        desc: 'Fără curieri și fără comisioane — predare personală între studenți.',
                    },
                ].map((item) => (
                    <div key={item.title} className="glass-card rounded-3xl p-6">
            <span className="inline-flex h-10 w-10 items-center justify-center rounded-2xl bg-white/80 text-lg shadow-sm">
              {item.icon}
            </span>
                        <h3 className="mt-4 text-base font-bold text-zinc-900">{item.title}</h3>
                        <p className="mt-1.5 text-sm leading-relaxed text-zinc-600">{item.desc}</p>
                    </div>
                ))}
            </section>

            <section>
                <div className="mb-6 flex items-end justify-between">
                    <div>
                        <h2 className="text-2xl font-bold tracking-tight text-zinc-950">
                            Anunțuri recente
                        </h2>
                        <p className="mt-1 text-sm text-zinc-600">
                            Cele mai noi produse adăugate de studenți.
                        </p>
                    </div>
                    <Link
                        to="/catalog"
                        className="text-sm font-semibold text-zinc-800 transition hover:text-zinc-950"
                    >
                        Vezi tot catalogul 
                    </Link>
                </div>

                {loading ? (
                    <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
                        {[1, 2, 3, 4].map((n) => (
                            <div key={n} className="glass-card h-72 animate-pulse rounded-3xl" />
                        ))}
                    </div>
                ) : recentListings.length === 0 ? (
                    <div className="glass-card rounded-3xl py-14 text-center">
                        <p className="text-sm text-zinc-600">Nu există încă anunțuri active.</p>
                        <Link
                            to="/listings/new"
                            className="mt-4 inline-block rounded-full bg-zinc-900 px-5 py-2.5 text-sm font-semibold text-white hover:bg-zinc-800"
                        >
                            Fii primul care publică un anunț
                        </Link>
                    </div>
                ) : (
                    <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
                        {recentListings.map((listing) => (
                            <ListingCard key={listing.id} listing={listing} />
                        ))}
                    </div>
                )}
            </section>
        </div>
    );
}