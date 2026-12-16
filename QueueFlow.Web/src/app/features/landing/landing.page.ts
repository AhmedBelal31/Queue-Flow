import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { I18nService } from '../../core/services/i18n.service';
import { BrandLogoComponent } from '../../shared/components/brand-logo.component';
import { LangSwitcherComponent } from '../../shared/components/lang-switcher.component';
import { ScrollRevealDirective } from '../../shared/directives/scroll-reveal.directive';
import { TranslatePipe } from '../../shared/pipes/translate.pipe';

interface DemoTicket {
  num: number;
  nameEn: string;
  nameAr: string;
  status: 'Called' | 'Waiting';
}

const DEMO_NAMES: Array<{ en: string; ar: string }> = [
  { en: 'Youssef Ibrahim', ar: 'يوسف إبراهيم' },
  { en: 'Salma Hany', ar: 'سلمى هاني' },
  { en: 'Omar Sherif', ar: 'عمر شريف' },
  { en: 'Nour El-Din', ar: 'نور الدين' },
  { en: 'Huda Nabil', ar: 'هدى نبيل' }
];

@Component({
  selector: 'app-landing-page',
  standalone: true,
  imports: [RouterLink, BrandLogoComponent, LangSwitcherComponent, ScrollRevealDirective, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="min-h-screen bg-[#FBF9F5] text-[#1C1917] relative overflow-x-hidden">
      <!-- Top Editorial Nav -->
      <header class="border-b border-[#EAE5DC]/80 bg-[#FBF9F5]/85 backdrop-blur-md sticky top-0 z-30">
        <div class="mx-auto max-w-6xl px-6 h-16 flex items-center justify-between">
          <a routerLink="/">
            <app-brand-logo [size]="36" />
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
                class="btn-tactile rounded-xl bg-[#1B4332] px-4 py-2 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326]"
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
                class="btn-tactile rounded-xl bg-[#1B4332] px-4 py-2 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326]"
              >
                {{ 'landing.getStarted' | t }}
              </a>
            }
          </div>
        </div>
      </header>

      <!-- Hero Section with Subtle Editorial Grid & Ambient Glow -->
      <section class="relative bg-editorial-grid">
        <div class="animate-orb pointer-events-none absolute -top-24 start-1/4 h-72 w-72 rounded-full bg-[#1B4332]/8 blur-3xl"></div>
        <div class="animate-orb delay-300 pointer-events-none absolute top-32 end-12 h-64 w-64 rounded-full bg-[#D96B43]/12 blur-3xl"></div>

        <div class="relative mx-auto max-w-6xl px-6 pt-16 pb-20 lg:pt-24 lg:pb-28">
          <div class="grid lg:grid-cols-12 gap-12 items-center">
            <div class="lg:col-span-7 space-y-6">
              <div class="animate-fade-up inline-flex items-center gap-2 rounded-full border border-[#EAE5DC] bg-[#FFFFFF] px-3.5 py-1.5 text-xs font-semibold text-[#1B4332] shadow-xs">
                <span class="live-dot h-2 w-2 rounded-full bg-[#D96B43] text-[#D96B43]"></span>
                {{ 'landing.badge' | t }}
              </div>

              <h1 class="animate-fade-up delay-100 text-4xl sm:text-5xl lg:text-[3.25rem] font-extrabold leading-[1.2] text-[#1C1917]">
                {{ 'landing.heroTitle1' | t }}
                <span class="text-[#1B4332]">{{ 'landing.heroTitle2' | t }}</span>
                {{ 'landing.heroTitle3' | t }}
              </h1>

              <p class="animate-fade-up delay-200 text-base sm:text-lg text-[#78716C] max-w-xl leading-relaxed">
                {{ 'landing.heroDesc' | t }}
              </p>

              <div class="animate-fade-up delay-300 flex flex-wrap items-center gap-3.5 pt-2">
                <a
                  [routerLink]="auth.isAuthenticated() ? auth.getHomeRoute() : '/auth/login'"
                  class="btn-tactile btn-shimmer rounded-xl bg-[#D96B43] px-6 py-3.5 text-sm font-semibold text-white shadow-sm hover:bg-[#C25832]"
                >
                  {{ 'landing.openDashboard' | t }}
                </a>
                <a
                  routerLink="/auth/register"
                  class="btn-tactile rounded-xl border border-[#EAE5DC] bg-[#FFFFFF] px-6 py-3.5 text-sm font-semibold text-[#1C1917] hover:border-[#1B4332]"
                >
                  {{ 'landing.createAccount' | t }}
                </a>
              </div>

              <div class="animate-fade-up delay-400 grid grid-cols-3 gap-6 pt-6 border-t border-[#EAE5DC] max-w-lg">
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

            <!-- Interactive Live Queue Simulator Card -->
            <div class="lg:col-span-5 animate-scale-pop delay-200">
              <div class="animate-float rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 shadow-2xl shadow-[#1B4332]/8 space-y-5">
                <div class="flex items-center justify-between">
                  <div>
                    <p class="text-xs font-semibold uppercase tracking-wider text-[#78716C]">{{ 'landing.previewClinic' | t }}</p>
                    <h3 class="text-lg font-bold text-[#1C1917] mt-0.5">{{ 'landing.previewService' | t }}</h3>
                  </div>
                  <span class="inline-flex items-center gap-2 rounded-full bg-[#E9F0EC] px-3 py-1 text-xs font-semibold text-[#1B4332]">
                    <span class="live-dot h-2 w-2 rounded-full bg-[#1B4332] text-[#1B4332]"></span>
                    {{ 'landing.previewLive' | t }}
                  </span>
                </div>

                <div class="rounded-2xl bg-[#1B4332] p-5 text-[#FBF9F5] flex items-center justify-between relative overflow-hidden">
                  <div class="pointer-events-none absolute -end-6 -bottom-6 h-24 w-24 rounded-full bg-[#D96B43]/20 blur-xl"></div>
                  <div>
                    <p class="text-xs text-[#FBF9F5]/70">{{ 'landing.previewNowServing' | t }}</p>
                    @for (n of [nowServing()]; track n) {
                      <p class="animate-ticket-flip text-4xl font-extrabold tabular-nums mt-1" dir="ltr">#0{{ n }}</p>
                    }
                  </div>
                  <div class="text-end relative">
                    <p class="text-xs text-[#FBF9F5]/70">{{ 'landing.previewAssignedTo' | t }}</p>
                    <p class="text-sm font-semibold mt-0.5">{{ 'landing.previewDoctor' | t }}</p>
                    <p class="text-xs text-[#D96B43] font-semibold mt-1">{{ 'status.InProgress' | t }}</p>
                  </div>
                </div>

                <!-- Interactive Waiting List -->
                <div class="space-y-2.5">
                  @for (t of visibleDemoQueue(); track t.num) {
                    <div
                      class="animate-scale-pop flex items-center justify-between rounded-xl border px-4 py-3 transition-all"
                      [class]="t.status === 'Called' ? 'border-[#D96B43]/40 bg-[#FCEEE8]/40' : 'border-[#EAE5DC] bg-[#FBF9F5]/60'"
                    >
                      <div class="flex items-center gap-3">
                        <span
                          class="font-bold text-sm tabular-nums"
                          [class]="t.status === 'Called' ? 'text-[#D96B43]' : 'text-[#78716C]'"
                          dir="ltr"
                        >#0{{ t.num }}</span>
                        <div>
                          <p class="text-sm font-semibold">{{ i18n.isRtl() ? t.nameAr : t.nameEn }}</p>
                          <p class="text-xs text-[#78716C]">
                            {{ t.status === 'Called' ? ('landing.previewCustomer1Sub' | t) : ('landing.previewCustomer2Sub' | t) }}
                          </p>
                        </div>
                      </div>
                      <span
                        class="rounded-full px-2.5 py-0.5 text-xs font-semibold"
                        [class]="t.status === 'Called' ? 'bg-[#FCEEE8] text-[#C25832]' : 'bg-[#FEF3C7] text-[#92400E]'"
                      >
                        {{ ('status.' + t.status) | t }}
                      </span>
                    </div>
                  }
                </div>

                <!-- Interactive Simulator Controls -->
                <div class="grid grid-cols-2 gap-2.5 pt-2 border-t border-[#EAE5DC]">
                  <button
                    type="button"
                    (click)="simulateCallNext()"
                    class="btn-tactile rounded-xl bg-[#D96B43] py-2.5 text-xs font-semibold text-white hover:bg-[#C25832] cursor-pointer"
                  >
                    {{ 'queues.callNext' | t }}
                  </button>
                  <button
                    type="button"
                    (click)="simulateTakeTicket()"
                    class="btn-tactile rounded-xl border border-[#1B4332]/25 bg-[#E9F0EC]/60 py-2.5 text-xs font-semibold text-[#1B4332] hover:bg-[#E9F0EC] cursor-pointer"
                  >
                    + {{ 'explore.joinQueue' | t }}
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- Continuous Infinite Marquee Strip -->
      <div class="border-t border-[#EAE5DC] bg-[#1B4332] text-[#FBF9F5] py-3.5 overflow-hidden" dir="ltr">
        <div class="marquee-track gap-10 text-xs font-semibold tracking-wide">
          @for (item of marqueeItems; track $index) {
            <span class="inline-flex items-center gap-3 whitespace-nowrap opacity-90">
              <span class="h-1.5 w-1.5 rounded-full bg-[#D96B43]"></span>
              {{ i18n.isRtl() ? item.ar : item.en }}
            </span>
          }
          @for (item of marqueeItems; track $index) {
            <span class="inline-flex items-center gap-3 whitespace-nowrap opacity-90">
              <span class="h-1.5 w-1.5 rounded-full bg-[#D96B43]"></span>
              {{ i18n.isRtl() ? item.ar : item.en }}
            </span>
          }
        </div>
      </div>

      <!-- Features Section -->
      <section id="features" appReveal class="scroll-mt-20 border-t border-[#EAE5DC] bg-[#FFFFFF] py-20">
        <div class="mx-auto max-w-6xl px-6">
          <div class="max-w-2xl mb-12">
            <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'landing.featuresKicker' | t }}</p>
            <h2 class="text-3xl font-extrabold text-[#1C1917] mt-2">{{ 'landing.featuresTitle' | t }}</h2>
          </div>

          <div class="grid md:grid-cols-3 gap-6">
            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold tabular-nums">01</div>
              <h3 class="text-lg font-bold">{{ 'landing.feature1Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.feature1Desc' | t }}</p>
            </div>

            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#D96B43] text-white flex items-center justify-center font-bold tabular-nums">02</div>
              <h3 class="text-lg font-bold">{{ 'landing.feature2Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.feature2Desc' | t }}</p>
            </div>

            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold tabular-nums">03</div>
              <h3 class="text-lg font-bold">{{ 'landing.feature3Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.feature3Desc' | t }}</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Workflow Section -->
      <section id="workflow" appReveal class="scroll-mt-20 border-t border-[#EAE5DC] bg-[#FBF9F5] py-20">
        <div class="mx-auto max-w-6xl px-6">
          <div class="max-w-2xl mb-12">
            <p class="text-xs font-bold uppercase tracking-widest text-[#1B4332]">{{ 'landing.workflowKicker' | t }}</p>
            <h2 class="text-3xl font-extrabold text-[#1C1917] mt-2">{{ 'landing.workflowTitle' | t }}</h2>
          </div>

          <div class="grid md:grid-cols-3 gap-6">
            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-3">
              <span class="inline-flex h-8 w-8 items-center justify-center rounded-full bg-[#E9F0EC] text-xs font-extrabold text-[#1B4332] tabular-nums">1</span>
              <h3 class="text-lg font-bold text-[#1C1917]">{{ 'landing.step1Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.step1Desc' | t }}</p>
            </div>

            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-3">
              <span class="inline-flex h-8 w-8 items-center justify-center rounded-full bg-[#FCEEE8] text-xs font-extrabold text-[#D96B43] tabular-nums">2</span>
              <h3 class="text-lg font-bold text-[#1C1917]">{{ 'landing.step2Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.step2Desc' | t }}</p>
            </div>

            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-3">
              <span class="inline-flex h-8 w-8 items-center justify-center rounded-full bg-[#E9F0EC] text-xs font-extrabold text-[#1B4332] tabular-nums">3</span>
              <h3 class="text-lg font-bold text-[#1C1917]">{{ 'landing.step3Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.step3Desc' | t }}</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Architecture Section -->
      <section id="architecture" appReveal class="scroll-mt-20 border-t border-[#EAE5DC] bg-[#FFFFFF] py-20">
        <div class="mx-auto max-w-6xl px-6">
          <div class="max-w-2xl mb-12">
            <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'landing.archKicker' | t }}</p>
            <h2 class="text-3xl font-extrabold text-[#1C1917] mt-2">{{ 'landing.archTitle' | t }}</h2>
          </div>

          <div class="grid md:grid-cols-3 gap-6">
            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-2.5">
              <h3 class="text-base font-bold text-[#1B4332]">{{ 'landing.arch1Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.arch1Desc' | t }}</p>
            </div>

            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-2.5">
              <h3 class="text-base font-bold text-[#D96B43]">{{ 'landing.arch2Title' | t }}</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">{{ 'landing.arch2Desc' | t }}</p>
            </div>

            <div class="card-interactive rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-2.5">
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
            <a href="#features" class="hover:text-[#1B4332] transition-colors">{{ 'landing.navFeatures' | t }}</a>
            <a href="#workflow" class="hover:text-[#1B4332] transition-colors">{{ 'landing.navWorkflow' | t }}</a>
            <a href="#architecture" class="hover:text-[#1B4332] transition-colors">{{ 'landing.navArchitecture' | t }}</a>
          </div>
        </div>
      </footer>
    </div>
  `
})
export class LandingPage {
  readonly auth = inject(AuthService);
  readonly i18n = inject(I18nService);

  readonly nowServing = signal(14);
  private nextTicketNum = 17;
  private nameIdx = 0;

  readonly marqueeItems = [
    { en: 'Dental Clinics', ar: 'عيادات الأسنان' },
    { en: 'Medical Centers', ar: 'المراكز الطبية' },
    { en: 'Barbershops & Salons', ar: 'صالونات الحلاقة والتجميل' },
    { en: 'Skincare & Laser Studios', ar: 'مراكز الجلدية والليزر' },
    { en: 'Auto Care Centers', ar: 'مراكز صيانة السيارات' },
    { en: 'Diagnostic Labs', ar: 'معامل التحاليل والأشعة' },
    { en: 'SignalR Live Updates', ar: 'تحديثات لايف عبر SignalR' },
    { en: '3-Min Slot Holds', ar: 'حجز مؤقت لمدة 3 دقايق' }
  ];

  readonly demoQueue = signal<DemoTicket[]>([
    { num: 15, nameEn: 'Ahmed Mohamed', nameAr: 'أحمد محمد', status: 'Called' },
    { num: 16, nameEn: 'Mona Ali', nameAr: 'منى علي', status: 'Waiting' }
  ]);

  readonly visibleDemoQueue = computed(() => this.demoQueue().slice(0, 3));

  simulateCallNext(): void {
    const list = this.demoQueue();
    if (list.length === 0) {
      this.simulateTakeTicket();
      return;
    }
    const [next, ...rest] = list;
    this.nowServing.set(next.num);
    if (rest.length > 0) {
      rest[0] = { ...rest[0], status: 'Called' };
    }
    this.demoQueue.set(rest);
  }

  simulateTakeTicket(): void {
    const person = DEMO_NAMES[this.nameIdx % DEMO_NAMES.length];
    this.nameIdx++;
    const num = this.nextTicketNum++;
    this.demoQueue.update((list) => [
      ...list,
      {
        num,
        nameEn: person.en,
        nameAr: person.ar,
        status: list.length === 0 ? 'Called' : 'Waiting'
      }
    ]);
  }
}
