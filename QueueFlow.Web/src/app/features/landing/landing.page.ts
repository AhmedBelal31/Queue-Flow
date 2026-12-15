import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-landing-page',
  standalone: true,
  imports: [RouterLink],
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
            <a href="#features" class="hover:text-[#1B4332] transition-colors">Features</a>
            <a href="#workflow" class="hover:text-[#1B4332] transition-colors">How it works</a>
            <a href="#architecture" class="hover:text-[#1B4332] transition-colors">Architecture</a>
          </nav>

          <div class="flex items-center gap-3">
            @if (auth.isAuthenticated()) {
              <a
                [routerLink]="auth.getHomeRoute()"
                class="rounded-xl bg-[#1B4332] px-4 py-2 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326] transition-colors"
              >
                Open Workspace →
              </a>
            } @else {
              <a
                routerLink="/auth/login"
                class="rounded-xl px-4 py-2 text-sm font-semibold text-[#1C1917] hover:bg-[#F4EFE6] transition-colors"
              >
                Sign in
              </a>
              <a
                routerLink="/auth/register"
                class="rounded-xl bg-[#1B4332] px-4 py-2 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326] transition-colors"
              >
                Get started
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
              Real-Time Queue & Appointment Orchestration
            </div>

            <h1 class="text-4xl sm:text-5xl lg:text-[3.5rem] font-extrabold leading-[1.08] text-[#1C1917]">
              Calm, predictable waiting rooms for
              <span class="text-[#1B4332]">modern clinics &amp; studios.</span>
            </h1>

            <p class="text-base sm:text-lg text-[#78716C] max-w-xl leading-relaxed">
              QueueFlow combines live FIFO walk-in queues, cinema-style 3-minute appointment holds,
              and instant SignalR + Firebase alerts — built on ASP.NET Core &amp; Angular.
            </p>

            <div class="flex flex-wrap items-center gap-3.5 pt-2">
              <a
                routerLink="/auth/login"
                class="rounded-xl bg-[#D96B43] px-6 py-3.5 text-sm font-semibold text-white shadow-sm hover:bg-[#C25832] transition-all"
              >
                Launch Live Demo
              </a>
              <a
                routerLink="/auth/register"
                class="rounded-xl border border-[#EAE5DC] bg-[#FFFFFF] px-6 py-3.5 text-sm font-semibold text-[#1C1917] hover:border-[#1B4332] transition-all"
              >
                Register Your Clinic
              </a>
            </div>

            <div class="grid grid-cols-3 gap-6 pt-6 border-t border-[#EAE5DC] max-w-lg">
              <div>
                <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums">0</p>
                <p class="text-xs text-[#78716C] mt-0.5">Duplicate tickets (RowVersion)</p>
              </div>
              <div>
                <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums">3 min</p>
                <p class="text-xs text-[#78716C] mt-0.5">Auto-expiring slot holds</p>
              </div>
              <div>
                <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums">&lt;1s</p>
                <p class="text-xs text-[#78716C] mt-0.5">SignalR live turn alerts</p>
              </div>
            </div>
          </div>

          <!-- Editorial Live Ticket Preview Card -->
          <div class="lg:col-span-5">
            <div class="rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 shadow-xl shadow-[#1C1917]/5 space-y-5">
              <div class="flex items-center justify-between">
                <div>
                  <p class="text-xs font-semibold uppercase tracking-wider text-[#78716C]">Al-Noor Dental Clinic</p>
                  <h3 class="text-lg font-bold text-[#1C1917] mt-0.5">General Dental Checkup</h3>
                </div>
                <span class="inline-flex items-center gap-1.5 rounded-full bg-[#E9F0EC] px-3 py-1 text-xs font-semibold text-[#1B4332]">
                  <span class="h-2 w-2 rounded-full bg-[#1B4332] animate-pulse"></span>
                  Live Queue
                </span>
              </div>

              <div class="rounded-2xl bg-[#1B4332] p-5 text-[#FBF9F5] flex items-center justify-between">
                <div>
                  <p class="text-xs uppercase tracking-widest text-[#FBF9F5]/70">Now Serving</p>
                  <p class="text-4xl font-extrabold tabular-nums mt-1">#014</p>
                </div>
                <div class="text-right">
                  <p class="text-xs text-[#FBF9F5]/70">Assigned to</p>
                  <p class="text-sm font-semibold mt-0.5">Dr. Sara Hassan</p>
                  <p class="text-xs text-[#D96B43] font-semibold mt-1">In Progress</p>
                </div>
              </div>

              <div class="space-y-2.5">
                <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-3">
                  <div class="flex items-center gap-3">
                    <span class="font-bold text-sm tabular-nums text-[#D96B43]">#015</span>
                    <div>
                      <p class="text-sm font-semibold">Ahmed Mohamed</p>
                      <p class="text-xs text-[#78716C]">Called · 2 min timeout</p>
                    </div>
                  </div>
                  <span class="rounded-full bg-[#FCEEE8] px-2.5 py-0.5 text-xs font-semibold text-[#C25832]">Called</span>
                </div>

                <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] px-4 py-3">
                  <div class="flex items-center gap-3">
                    <span class="font-bold text-sm tabular-nums text-[#78716C]">#016</span>
                    <div>
                      <p class="text-sm font-semibold">Mona Ali</p>
                      <p class="text-xs text-[#78716C]">Est. wait ~15 min</p>
                    </div>
                  </div>
                  <span class="rounded-full bg-[#FEF3C7] px-2.5 py-0.5 text-xs font-semibold text-[#92400E]">Waiting</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- Features Bento -->
      <section id="features" class="border-t border-[#EAE5DC] bg-[#FFFFFF] py-20">
        <div class="mx-auto max-w-6xl px-6">
          <div class="max-w-2xl mb-12">
            <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">Engineered for Real Operations</p>
            <h2 class="text-3xl font-extrabold text-[#1C1917] mt-2">Every role gets a dedicated, clutter-free workspace.</h2>
          </div>

          <div class="grid md:grid-cols-3 gap-6">
            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold">01</div>
              <h3 class="text-lg font-bold">Provider Command Center</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">
                Manage services, staff accounts, Saturday–Friday working hours, official holidays, and revenue analytics in one place.
              </p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#D96B43] text-white flex items-center justify-center font-bold">02</div>
              <h3 class="text-lg font-bold">Staff Live Queue Desk</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">
                Call next with optimistic concurrency, start service, mark no-shows, or reassign busy tickets to available colleagues.
              </p>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-6 space-y-3">
              <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold">03</div>
              <h3 class="text-lg font-bold">Customer Self-Service</h3>
              <p class="text-sm text-[#78716C] leading-relaxed">
                Join live walk-in queues with live wait estimates, or reserve appointment slots with a 3-minute hold countdown.
              </p>
            </div>
          </div>
        </div>
      </section>
    </div>
  `
})
export class LandingPage {
  readonly auth = inject(AuthService);
}
