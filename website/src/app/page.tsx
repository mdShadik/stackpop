import Link from "next/link";
import { SITE_CONFIG } from "@/lib/siteConfig";

const FEATURES = [
  {
    title: "3D Color Stack Popping",
    desc: "Match the top disc color to launch it flying off in an arc and shrink towering stacks in milliseconds.",
    accent: "from-rose-500/20 to-rose-500/5 border-rose-500/30",
  },
  {
    title: "Infinite Saga Map & Bosses",
    desc: "Climb a winding illustrated cobblestone Saga Map with Hard (2x Coins) and Super Hard (3x Coins) milestones.",
    accent: "from-amber-500/20 to-amber-500/5 border-amber-500/30",
  },
  {
    title: "4 Tactical Power-Ups",
    desc: "Deploy Cryo Freeze, Color Nuke, Shockwave Blast, and Prism Rainbow wildcard shots in clutch moments.",
    accent: "from-sky-500/20 to-sky-500/5 border-sky-500/30",
  },
  {
    title: "60 Stars & 100 Badges",
    desc: "Complete 20 multi-tier Clash missions, unlock 100 Bronze-to-Mythic badges, and collect 10 Themes & 10 Turrets.",
    accent: "from-emerald-500/20 to-emerald-500/5 border-emerald-500/30",
  },
];

const SCREENSHOTS = [
  { src: "/images/01_Title.png", label: "Midnight Neon Arena" },
  { src: "/images/02_Gameplay.png", label: "Fast Arcade Combat" },
  { src: "/images/03_SagaMap.png", label: "Illustrated Saga Map" },
  { src: "/images/04_Boosters.png", label: "Tactical Boosters" },
  { src: "/images/05_Missions.png", label: "60-Star Missions" },
  { src: "/images/06_Shop.png", label: "Themes, Turrets & Store" },
];

export default function HomePage() {
  return (
    <div className="mx-auto max-w-5xl px-5 py-12 sm:py-16">
      {/* Hero Banner */}
      <section className="overflow-hidden rounded-3xl border border-white/15 bg-slate-900/70 shadow-2xl shadow-sky-950/50">
        <img
          src="/images/FeatureGraphic-1024x500.png"
          alt="StackPop Feature Graphic"
          className="w-full object-cover"
        />
        <div className="flex flex-col items-start justify-between gap-6 p-6 sm:flex-row sm:items-center sm:p-8">
          <div>
            <span className="inline-block rounded-full bg-sky-500/15 px-3 py-1 text-xs font-bold uppercase tracking-wider text-sky-300 ring-1 ring-sky-400/30">
              Android Arcade Shooter
            </span>
            <h1 className="mt-3 text-3xl font-black tracking-tight text-white sm:text-4xl">
              {SITE_CONFIG.fullTitle}
            </h1>
            <p className="mt-2 max-w-xl text-slate-300">
              Aim, pop, and collapse marching 3D color towers layer by layer.
              Built by {SITE_CONFIG.studioName} for 60 FPS portrait mobile play.
            </p>
          </div>
          <div className="flex flex-wrap gap-3">
            <a
              href={SITE_CONFIG.playStoreUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="rounded-2xl bg-gradient-to-b from-emerald-400 to-emerald-600 px-6 py-3.5 text-sm font-black text-white shadow-lg shadow-emerald-600/30 hover:brightness-110 transition"
            >
              Get on Google Play
            </a>
            <Link
              href="/privacy"
              className="rounded-2xl border border-white/15 bg-slate-800/80 px-5 py-3.5 text-sm font-bold text-slate-200 hover:bg-slate-800 transition"
            >
              Privacy Policy
            </Link>
          </div>
        </div>
      </section>

      {/* Feature Grid */}
      <section className="mt-12 grid gap-4 sm:grid-cols-2">
        {FEATURES.map((f) => (
          <div
            key={f.title}
            className={`rounded-2xl border bg-gradient-to-br p-6 ${f.accent}`}
          >
            <h2 className="text-lg font-extrabold text-white">{f.title}</h2>
            <p className="mt-2 text-sm leading-relaxed text-slate-300">
              {f.desc}
            </p>
          </div>
        ))}
      </section>

      {/* Live Screenshots */}
      <section className="mt-14">
        <h2 className="text-2xl font-black text-white">Gameplay Preview</h2>
        <div className="mt-6 grid grid-cols-2 gap-4 sm:grid-cols-3">
          {SCREENSHOTS.map((shot) => (
            <figure
              key={shot.src}
              className="overflow-hidden rounded-2xl border border-white/10 bg-slate-900/80 p-2"
            >
              <img
                src={shot.src}
                alt={shot.label}
                className="w-full rounded-xl object-cover"
              />
              <figcaption className="mt-2 text-center text-xs font-bold text-slate-300">
                {shot.label}
              </figcaption>
            </figure>
          ))}
        </div>
      </section>
    </div>
  );
}
