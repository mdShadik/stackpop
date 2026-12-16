import type { Metadata } from "next";
import Link from "next/link";
import { SITE_CONFIG } from "@/lib/siteConfig";
import "./globals.css";

export const metadata: Metadata = {
  title: `${SITE_CONFIG.fullTitle} — Official Site`,
  description:
    "Aim, shoot & collapse 3D color stacks in StackPop for Android. Infinite campaign levels, Endless mode, power-ups, 60-star missions, and 100 badges.",
  icons: {
    icon: "/images/AppIcon-512x512.png",
  },
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body className="min-h-screen bg-[#070b18] text-slate-50 antialiased neon-grid flex flex-col">
        <header className="sticky top-0 z-50 border-b border-white/10 bg-[#070b18]/85 backdrop-blur-md">
          <div className="mx-auto flex max-w-5xl items-center justify-between px-5 py-3.5">
            <Link href="/" className="flex items-center gap-3 group">
              <img
                src="/images/AppIcon-512x512.png"
                alt="StackPop Icon"
                className="h-9 w-9 rounded-xl shadow-lg shadow-sky-500/20 ring-1 ring-white/15"
              />
              <span className="text-lg font-black tracking-tight text-white group-hover:text-sky-300 transition-colors">
                STACKPOP
              </span>
            </Link>
            <nav className="flex items-center gap-5 text-sm font-semibold text-slate-300">
              <Link href="/" className="hover:text-white transition-colors">
                Home
              </Link>
              <Link
                href="/privacy"
                className="hover:text-white transition-colors"
              >
                Privacy
              </Link>
              <Link
                href="/terms"
                className="hover:text-white transition-colors"
              >
                Terms
              </Link>
              <Link
                href="/support"
                className="hover:text-white transition-colors"
              >
                Support
              </Link>
            </nav>
          </div>
        </header>

        <main className="flex-1">{children}</main>

        <footer className="border-t border-white/10 bg-[#050812]/90 py-8 text-sm text-slate-400">
          <div className="mx-auto flex max-w-5xl flex-col items-center justify-between gap-4 px-5 sm:flex-row">
            <p>
              © {new Date().getFullYear()} {SITE_CONFIG.developerName}. All
              rights reserved.
            </p>
            <div className="flex flex-wrap items-center gap-5">
              <Link href="/privacy" className="hover:text-white">
                Privacy Policy
              </Link>
              <Link href="/terms" className="hover:text-white">
                Terms of Service
              </Link>
              <Link href="/support" className="hover:text-white">
                Support &amp; Data Deletion
              </Link>
              <a href="/app-ads.txt" className="hover:text-white">
                app-ads.txt
              </a>
            </div>
          </div>
        </footer>
      </body>
    </html>
  );
}
