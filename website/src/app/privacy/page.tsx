import type { Metadata } from "next";
import { SITE_CONFIG } from "@/lib/siteConfig";

export const metadata: Metadata = {
  title: `Privacy Policy — ${SITE_CONFIG.appName}`,
  description: `Privacy Policy for ${SITE_CONFIG.fullTitle} (${SITE_CONFIG.packageId}) by ${SITE_CONFIG.developerName}.`,
};

export default function PrivacyPolicyPage() {
  return (
    <article className="mx-auto max-w-3xl px-5 py-12 sm:py-16">
      <div className="rounded-3xl border border-white/10 bg-slate-900/80 p-7 sm:p-10 shadow-xl">
        <span className="inline-block rounded-full bg-indigo-500/20 px-3 py-1 text-xs font-bold uppercase tracking-wider text-indigo-300">
          Legal &amp; Privacy
        </span>
        <h1 className="mt-3 text-3xl font-black text-white">Privacy Policy</h1>
        <p className="mt-2 text-sm text-slate-400">
          App: <strong className="text-slate-200">{SITE_CONFIG.fullTitle}</strong>{" "}
          (<code className="text-sky-300">{SITE_CONFIG.packageId}</code>) ·
          Developer:{" "}
          <strong className="text-slate-200">{SITE_CONFIG.developerName}</strong>{" "}
          · Last Updated: {SITE_CONFIG.lastUpdated}
        </p>

        <div className="mt-8 space-y-6 text-sm leading-relaxed text-slate-300">
          <section>
            <h2 className="text-lg font-extrabold text-white">
              1. Overview
            </h2>
            <p className="mt-2">
              {SITE_CONFIG.developerName} built{" "}
              <strong>{SITE_CONFIG.appName}</strong> as a free-to-play Android
              arcade game supported by optional In-App Purchases and Google
              AdMob advertisements. We respect your privacy and do not require
              you to create an account, sign in, or submit personal contact
              information to play.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              2. Data Stored Locally on Your Device
            </h2>
            <p className="mt-2">
              All game progress—including unlocked levels, stars, Pop Coins,
              cosmetic themes, turret skins, power-ups, missions, badges, and
              audio/haptics preferences—is stored locally on your device using
              Android local storage (Unity PlayerPrefs). We do not upload your
              gameplay save file to any private backend server.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              3. Third-Party Services &amp; SDKs
            </h2>
            <p className="mt-2">
              {SITE_CONFIG.appName} integrates the following trusted Google
              services, which may automatically collect limited device or
              transaction identifiers encrypted in transit:
            </p>
            <ul className="mt-3 list-disc space-y-2 pl-5">
              <li>
                <strong className="text-white">Google AdMob (Advertising):</strong>{" "}
                Used to display optional Rewarded Video Ads (e.g., Free Revive,
                2x Level Coins, Free Shop Coins) and occasional between-run
                Interstitial Ads (permanently disabled if you purchase{" "}
                <em>Remove Ads</em>). AdMob may collect the Android Advertising
                ID, approximate location (IP-based), device information, and ad
                interaction metrics for ad delivery, frequency capping, and
                fraud prevention. Learn more at{" "}
                <a
                  href="https://policies.google.com/technologies/ads"
                  target="_blank"
                  rel="noopener noreferrer"
                  className="text-sky-400 underline hover:text-sky-300"
                >
                  Google Advertising Privacy &amp; Terms
                </a>
                .
              </li>
              <li>
                <strong className="text-white">
                  Google Play Billing (In-App Purchases):
                </strong>{" "}
                Used to securely process optional purchases of virtual Pop
                Coins, Starter Pack, and Remove Ads via Google Play (including
                UPI, cards, and regional payment methods). We never see or store
                your bank, card, or UPI details—all billing is handled directly
                by Google Play. Learn more at{" "}
                <a
                  href="https://policies.google.com/privacy"
                  target="_blank"
                  rel="noopener noreferrer"
                  className="text-sky-400 underline hover:text-sky-300"
                >
                  Google Privacy Policy
                </a>
                .
              </li>
              <li>
                <strong className="text-white">
                  Google Play Services &amp; Crash Diagnostics:
                </strong>{" "}
                Crash logs and ANR performance diagnostics may be processed by
                Google Play to improve game stability.
              </li>
            </ul>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              4. Opt-Out &amp; Ad Personalization Controls
            </h2>
            <p className="mt-2">
              You can reset or opt out of personalized advertising at any time
              on your Android device via{" "}
              <strong className="text-slate-100">
                Settings → Google → Ads → Delete / Reset advertising ID
              </strong>
              . You can also permanently disable forced interstitial ads inside
              the game via the <em>Remove Ads</em> purchase.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              5. Children&apos;s Privacy
            </h2>
            <p className="mt-2">
              {SITE_CONFIG.appName} is intended for a general audience aged 13
              and older and is not directed at children under 13. We do not
              knowingly collect personal information from children under 13. If
              you believe a child has provided personal data, please contact us
              and we will promptly address it.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              6. Data Deletion
            </h2>
            <p className="mt-2">
              Because {SITE_CONFIG.appName} does not create user accounts or
              store personal data on our own servers, you can permanently erase
              all local game data at any time by clearing the app&apos;s storage
              in Android Settings or uninstalling the app. Non-consumable Google
              Play purchases (such as <em>Remove Ads</em>) can be restored via{" "}
              <strong>Restore Purchases</strong> using the same Google Play
              account.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              7. Changes to This Policy
            </h2>
            <p className="mt-2">
              We may update this Privacy Policy from time to time to reflect app
              updates or legal requirements. Any updates will be posted on this
              page with a revised &ldquo;Last Updated&rdquo; date.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">8. Contact Us</h2>
            <p className="mt-2">
              If you have any questions about this Privacy Policy, please email{" "}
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
