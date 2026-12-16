import type { Metadata } from "next";
import { SITE_CONFIG } from "@/lib/siteConfig";

export const metadata: Metadata = {
  title: `Terms of Service — ${SITE_CONFIG.appName}`,
  description: `Terms of Service for ${SITE_CONFIG.fullTitle} by ${SITE_CONFIG.developerName}.`,
};

export default function TermsPage() {
  return (
    <article className="mx-auto max-w-3xl px-5 py-12 sm:py-16">
      <div className="rounded-3xl border border-white/10 bg-slate-900/80 p-7 sm:p-10 shadow-xl">
        <span className="inline-block rounded-full bg-amber-500/20 px-3 py-1 text-xs font-bold uppercase tracking-wider text-amber-300">
          Terms of Use
        </span>
        <h1 className="mt-3 text-3xl font-black text-white">
          Terms of Service
        </h1>
        <p className="mt-2 text-sm text-slate-400">
          App: <strong className="text-slate-200">{SITE_CONFIG.fullTitle}</strong>{" "}
          · Last Updated: {SITE_CONFIG.lastUpdated}
        </p>

        <div className="mt-8 space-y-6 text-sm leading-relaxed text-slate-300">
          <section>
            <h2 className="text-lg font-extrabold text-white">
              1. Acceptance of Terms
            </h2>
            <p className="mt-2">
              By downloading or playing <strong>{SITE_CONFIG.appName}</strong>,
              you agree to these Terms of Service and our Privacy Policy.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              2. Virtual Items &amp; In-App Purchases
            </h2>
            <p className="mt-2">
              {SITE_CONFIG.appName} offers optional virtual items—including Pop
              Coins, Starter Pack bundles, and Remove Ads—processed exclusively
              through Google Play Billing. Virtual items have no real-world
              monetary value, cannot be exchanged for cash, and are licensed for
              personal, non-commercial in-game use only. Refund requests are
              governed by Google Play&apos;s refund policy.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              3. Fair Play &amp; Intellectual Property
            </h2>
            <p className="mt-2">
              All game artwork, code, audio, and trademarks in{" "}
              {SITE_CONFIG.appName} belong to {SITE_CONFIG.developerName}. You
              agree not to reverse-engineer, redistribute, or exploit the game
              or its ad/billing systems.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              4. Disclaimer &amp; Contact
            </h2>
            <p className="mt-2">
              The game is provided &ldquo;as is&rdquo; without warranties of any
              kind. For support or purchase questions, contact{" "}
              <a
                href={`mailto:${SITE_CONFIG.supportEmail}`}
                className="text-sky-400 underline hover:text-sky-300"
              >
                {SITE_CONFIG.supportEmail}
              </a>
              .
            </p>
          </section>
        </div>
      </div>
    </article>
  );
}
