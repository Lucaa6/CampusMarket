import { Outlet } from 'react-router-dom';
import { Navbar } from '../shared/components/Navbar';

export function Layout() {
    return (
        <div className="glossy-bg relative min-h-screen overflow-x-hidden text-zinc-900">
            {/* Glossy Sunset Mist ambient orbs */}
            <div
                aria-hidden="true"
                className="pointer-events-none fixed inset-0 -z-10 overflow-hidden"
            >
                <div className="absolute -left-28 top-[32%] h-[32rem] w-[32rem] rounded-full bg-orange-300/45 blur-[110px]" />
                <div className="absolute right-[-6rem] top-[18%] h-[30rem] w-[30rem] rounded-full bg-violet-300/40 blur-[115px]" />
                <div className="absolute bottom-[-8rem] right-[12%] h-[28rem] w-[28rem] rounded-full bg-sky-300/45 blur-[110px]" />
                <div className="absolute left-[28%] top-[-6rem] h-[22rem] w-[36rem] rounded-full bg-white/70 blur-[90px]" />
            </div>

            <Navbar />

            <main className="mx-auto max-w-6xl px-4 pb-16 pt-6 sm:px-6">
                <Outlet />
            </main>
        </div>
    );
}