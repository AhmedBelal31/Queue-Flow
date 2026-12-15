import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { LangSwitcherComponent } from '../../shared/components/lang-switcher.component';
import { TranslatePipe } from '../../shared/pipes/translate.pipe';

@Component({
  selector: 'app-landing-page',
  standalone: true,
  imports: [RouterLink, LangSwitcherComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="min-h-screen bg-[#FBF9F5] text-[#1C1917]">
      <!-- Top Editorial Nav -->
      <header class="border-b border-[#EAE5DC] bg-[#FBF9F5]/90 backdrop-blur-md sticky top-0 z-30">
        <div class="mx-auto max-w-6xl px-6 h-16 flex items-center justify-between">
          <a routerLink="/" class="flex items-center gap-2.5">
            <div class="h-9 w-9 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold text-lg">Q</div>
            <span class="text-xl font-bold tracking-tight text-[#1C1917]">QueueFlow</span>
          </a>

          <nav class="hidden md:flex items-center gap-8 text-sm font-medium text-[#78716C]">
            <a href="#features" class="hover:text-[#1B4332] transition-colors">{{ 'landing.navFeatures' | t }}</a>
            <a href="#workflow" class="hover:text-[#1B4332] transition-colors">{{ 'landing.navWorkflow' | t }}</a>
            <a href="#architecture" class="hover:text-[#1B4332] transition-colors">{{ 'landing.navArchitecture' | t }}</a>
          </nav>

          <div class="flex items-center gap-3">
            <app-lang-switcher />
            @if (auth.isAuthenticated()) {
              <a
                [routerLink]="auth.getHomeRoute()"
                class="rounded-xl bg-[#1B4332] px-4 py-2 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326] transition-colors"
              >
                {{ 'landing.openDashboard' | t }}
              </a>
            } @else {
              <a
                routerLink="/auth/login"
                class="rounded-xl px-4 py-2 text-sm font-semibold text-[#1C1917] hover:bg-[#F4EFE6] transition-colors"
              >
                {{ 'landing.signIn' | t }}
              </a>
              <a
                routerLink="/auth/register"
                class="rounded-xl bg-[#1B4332] px-4 py-2 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326] transition-colors"
              >
                {{ 'landing.getStarted' | t }}
              </a>
            }
          </div>
        </div>
      </header>

      <!-- Hero Section -->
      <section class="mx-auto max-w-6xl px-6 pt-16 pb-20 lg:pt-24 lg:pb-28">
        <div class="grid lg:grid-cols-12 gap-12 items-center">
          <div class="lg:col-span-7 space-y-6">
            <div class="inline-flex items-center gap-2 rounded-full border border-[#EAE5DC] bg-[#FFFFFF] px-3.5 py-1.5 text-xs font-semibold text-[#1B4332] shadow-xs">
              <span class="h-2 w-2 rounded-full bg-[#D96B43]"></span>
              {{ 'landing.badge' | t }}
            </div>

            <h1 class="text-4xl sm:text-5xl lg:text-[3.25rem] font-extrabold leading-[1.2] text-[#1C1917]">
              {{ 'landing.heroTitle1' | t }}
              <span class="text-[#1B4332]">{{ 'landing.heroTitle2' | t }}</span>
              {{ 'landing.heroTitle3' | t }}
            </h1>

            <p class="text-base sm:text-lg text-[#78716C] max-w-xl leading-relaxed">
              {{ 'landing.heroDesc' | t }}
            </p>

            <div class="flex flex-wrap items-center gap-3.5 pt-2">
              <a
                [routerLink]="auth.isAuthenticated() ? auth.getHomeRoute() : '/auth/login'"
                class="rounded-xl bg-[#D96B43] px-6 py-3.5 text-sm font-semibold text-white shadow-sm hover:bg-[#C25832] transition-all"
              >
                {{ 'landing.openDashboard' | t }}
              </a>
              <a
                routerLink="/auth/register"
                class="rounded-xl border border-[#EAE5DC] bg-[#FFFFFF] px-6 py-3.5 text-sm font-semibold text-[#1C1917] hover:border-[#1B4332] transition-all"
              >
                {{ 'landing.createAccount' | t }}
              </a>
            </div>

            <div class="grid grid-cols-3 gap-6 pt-6 border-t border-[#EAE5DC] max-w-lg">
              <div>
                <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums whitespace-nowrap">{{ 'landing.stat1Value' | t }}</p>
                <p class="text-xs text-[#78716C] mt-1.5 leading-relaxed">{{ 'landing.stat1Label' | t }}</p>
              </div>
              <div>
                <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums whitespace-nowrap">{{ 'landing.stat2Value' | t }}</p>
                <p class="text-xs text-[#78716C] mt-1.5 leading-relaxed">{{ 'landing.stat2Label' | t }}</p>
              </div>
              <div>
                <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums whitespace-nowrap">{{ 'landing.stat3Value' | t }}</p>
                <p class="text-xs text-[#78716C] mt-1.5 leading-relaxed">{{ 'landing.stat3Label' | t }}</p>
              </div>
            </div>
          </div>

          <!-- Editorial Live Ticket Preview Card -->
          <div class="lg:col-span-5">
            <div class="rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 shadow-xl shadow-[#1C1917]/5 space-y-5">
              <div class="flex items-center justify-between">
                <div>
                  <p class="text-xs font-semibold uppercase tracking-wider text-[#78716C]">{{ 'landing.previewClinic' | t }}</p>
                  <h3 class="text-lg font-bold text-[#1C1917] mt-0.5">{{ 'landing.previewService' | t }}</h3>
                </div>
                <span class="inline-flex items-center gap-1.5 rounded-full bg-[#E9F0EC] px-3 py-1 text-xs font-semibold text-[#1B4332]">
                  <span class="h-2 w-2 rounded-full bg-[#1B4332] animate-pulse"></span>
                  {{ 'landing.previewLive' | t }}
                </span>
              </div>

              <div class="rounded-2xl bg-[#1B4332] p-5 text-[#FBF9F5] flex items-center justify-between">
                <div>
                  <p class="text-xs text-[#FBF9F5]/70">{{ 'landing.previewNowServing' | t }}</p>
                  <p class="text-4xl font-extrabold tabular-nums mt-1" dir="ltr">#014</p>
                </div>
                <div class="text-end">
                  <p class="text-xs text-[#FBF9F5]/70">{{ 'landing.previewAssignedTo' | t }}</p>
                  <p class="text-sm font-semibold mt-0.5">{{ 'landing.previewDoctor' | t }}</p>
                  <p class="text-xs text-[#D96B43] font-semibold mt-1">{{ 'status.InProgress' | t }}</p>
                </div>
              </div>

              <div class="space-y-2.5">
                <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-3">
                  <div class="flex items-center gap-3">
                    <span class="font-bold text-sm tabular-nums text-[#D96B43]" dir="ltr">#015</span>
                    <div>
                      <p class="text-sm font-semibold">{{ 'landing.previewCustomer1' | t }}</p>
                      <p class="text-xs text-[#78716C]">{{ 'landing.previewCustomer1Sub' | t }}</p>
                    </div>
                  </div>
                  <span class="rounded-full bg-[#FCEEE8] px-2.5 py-0.5 text-xs font-semibold text-[#C25832]">{{ 'status.Called' | t }}</span>
                </div>

                <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] px-4 py-3">
                  <div class="flex items-center gap-3">
                    <span class="font-bold text-sm tabular-nums text-[#78716C]" dir="ltr">#016</span>
                    <div>
                      <p class="text-sm font-semibold">{{ 'landing.previewCustomer2' | t }}</p>
                      <p class="text-xs text-[#78716C]">{{ 'landing.previewCustomer2Sub' | t }}</p>
                    </div>
                  </div>
                  <span class="rounded-full bg-[#FEF3C7] px-2.5 py-0.5 text-xs font-semibold text-[#92400E]">{{ 'status.Waiting' | t }}</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- Features Section -->
      <section id="features" class="scroll-mt-20 border-t border-[#EAE5DC] bg-[#FFFFFF] py-20">
        <div class="mx-auto max-w-6xl px-6">
          <div class="max-w-2xl mb-12">
            <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'landing.featuresKicker' | t }}</p>
            <h2 class="text-3xl font-extrabold text-[#1C1917] mt-2">{{ 'landing.featuresTitle' | t }}</h2>
          </div>

          <div class="grid md:grid-cols-3 gap-6">
            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold tabular-nums">01</div>
              <h3 class="text-lg font-bold">{{ 'landing.feature1Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.feature1Desc' | t }}</p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#D96B43] text-white flex items-center justify-center font-bold tabular-nums">02</div>
              <h3 class="text-lg font-bold">{{ 'landing.feature2Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.feature2Desc' | t }}</p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold tabular-nums">03</div>
              <h3 class="text-lg font-bold">{{ 'landing.feature3Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.feature3Desc' | t }}</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Workflow Section -->
      <section id="workflow" class="scroll-mt-20 border-t border-[#EAE5DC] bg-[#FBF9F5] py-20">
        <div class="mx-auto max-w-6xl px-6">
          <div class="max-w-2xl mb-12">
            <p class="text-xs font-bold uppercase tracking-widest text-[#1B4332]">{{ 'landing.workflowKicker' | t }}</p>
            <h2 class="text-3xl font-extrabold text-[#1C1917] mt-2">{{ 'landing.workflowTitle' | t }}</h2>
          </div>

          <div class="grid md:grid-cols-3 gap-6">
            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-3">
              <span class="inline-flex h-8 w-8 items-center justify-center rounded-full bg-[#E9F0EC] text-xs font-extrabold text-[#1B4332] tabular-nums">1</span>
              <h3 class="text-lg font-bold text-[#1C1917]">{{ 'landing.step1Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.step1Desc' | t }}</p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-3">
              <span class="inline-flex h-8 w-8 items-center justify-center rounded-full bg-[#FCEEE8] text-xs font-extrabold text-[#D96B43] tabular-nums">2</span>
              <h3 class="text-lg font-bold text-[#1C1917]">{{ 'landing.step2Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.step2Desc' | t }}</p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-3">
              <span class="inline-flex h-8 w-8 items-center justify-center rounded-full bg-[#E9F0EC] text-xs font-extrabold text-[#1B4332] tabular-nums">3</span>
              <h3 class="text-lg font-bold text-[#1C1917]">{{ 'landing.step3Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.step3Desc' | t }}</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Architecture Section -->
      <section id="architecture" class="scroll-mt-20 border-t border-[#EAE5DC] bg-[#FFFFFF] py-20">
        <div class="mx-auto max-w-6xl px-6">
          <div class="max-w-2xl mb-12">
            <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'landing.archKicker' | t }}</p>
            <h2 class="text-3xl font-extrabold text-[#1C1917] mt-2">{{ 'landing.archTitle' | t }}</h2>
          </div>

          <div class="grid md:grid-cols-3 gap-6">
            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-2.5">
              <h3 class="text-base font-bold text-[#1B4332]">{{ 'landing.arch1Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.arch1Desc' | t }}</p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-2.5">
              <h3 class="text-base font-bold text-[#D96B43]">{{ 'landing.arch2Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.arch2Desc' | t }}</p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-2.5">
              <h3 class="text-base font-bold text-[#1B4332]">{{ 'landing.arch3Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.arch3Desc' | t }}</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Footer -->
      <footer class="border-t border-[#EAE5DC] bg-[#FBF9F5] py-8">
        <div class="mx-auto max-w-6xl px-6 flex flex-col sm:flex-row items-center justify-between gap-4 text-xs text-[#78716C]">
          <p>{{ 'landing.footerNote' | t }}</p>
          <div class="flex items-center gap-6">
            <a href="#features" class="hover:text-[#1B4332]">{{ 'landing.navFeatures' | t }}</a>
            <a href="#workflow" class="hover:text-[#1B4332]">{{ 'landing.navWorkflow' | t }}</a>
            <a href="#architecture" class="hover:text-[#1B4332]">{{ 'landing.navArchitecture' | t }}</a>
          </div>
        </div>
      </footer>
    </div>
  `
})
export class LandingPage {
  readonly auth = inject(AuthService);
}
