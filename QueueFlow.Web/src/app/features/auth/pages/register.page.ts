import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { LangSwitcherComponent } from '../../../shared/components/lang-switcher.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';

@Component({
  selector: 'app-register-page',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LangSwitcherComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="min-h-screen bg-[#FBF9F5] flex items-center justify-center px-4 py-12 relative">
      <div class="absolute top-6 end-6">
        <app-lang-switcher />
      </div>
      <div class="w-full max-w-lg space-y-6">
        <div class="text-center space-y-2">
          <a routerLink="/" class="inline-flex items-center gap-2.5">
            <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold text-lg">Q</div>
            <span class="text-2xl font-extrabold text-[#1C1917]">QueueFlow</span>
          </a>
          <p class="text-sm text-[#78716C]">{{ 'auth.createSubtitle' | t }}</p>
        </div>

        <div class="rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-8 shadow-sm space-y-6">
          <!-- Mode Switcher -->
          <div class="grid grid-cols-2 gap-2 rounded-2xl bg-[#F4EFE6] p-1">
            <button
              type="button"
              (click)="mode.set('Customer')"
              class="rounded-xl py-2.5 text-sm font-semibold transition-all cursor-pointer"
              [class]="mode() === 'Customer' ? 'bg-[#FFFFFF] text-[#1B4332] shadow-xs' : 'text-[#78716C]'"
            >
              {{ 'role.Customer' | t }}
            </button>
            <button
              type="button"
              (click)="mode.set('Provider')"
              class="rounded-xl py-2.5 text-sm font-semibold transition-all cursor-pointer"
              [class]="mode() === 'Provider' ? 'bg-[#FFFFFF] text-[#1B4332] shadow-xs' : 'text-[#78716C]'"
            >
              {{ 'role.Provider' | t }}
            </button>
          </div>

          @if (mode() === 'Customer') {
            <form [formGroup]="customerForm" (ngSubmit)="submitCustomer()" class="space-y-4">
              <div>
                <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.fullName' | t }}</label>
                <input formControlName="fullName" placeholder="Ahmed Mohamed" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
              </div>
              <div class="grid sm:grid-cols-2 gap-4">
                <div>
                  <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.email' | t }}</label>
                  <input type="email" formControlName="email" placeholder="you@example.com" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
                </div>
                <div>
                  <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.phone' | t }}</label>
                  <input formControlName="phoneNumber" placeholder="01012345678" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
                </div>
              </div>
              <div>
                <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.password' | t }}</label>
                <input type="password" formControlName="password" placeholder="••••••••" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
              </div>
              <button type="submit" [disabled]="loading() || customerForm.invalid" class="w-full rounded-xl bg-[#1B4332] py-3 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326] disabled:opacity-50 transition-colors cursor-pointer">
                {{ (loading() ? 'auth.creating' : 'auth.registerBtn') | t }}
              </button>
            </form>
          } @else {
            <form [formGroup]="providerForm" (ngSubmit)="submitProvider()" class="space-y-4">
              <div class="grid sm:grid-cols-2 gap-4">
                <div>
                  <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.fullName' | t }}</label>
                  <input formControlName="name" placeholder="Al-Noor Clinic" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
                </div>
                <div>
                  <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.phone' | t }}</label>
                  <input formControlName="phoneNumber" placeholder="01012345678" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
                </div>
              </div>
              <div>
                <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'mgmt.address' | t }}</label>
                <input formControlName="address" placeholder="15 Tahrir St, Dokki" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
              </div>
              <div>
                <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'mgmt.description' | t }}</label>
                <input formControlName="description" placeholder="Dental care and checkups" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
              </div>
              <div class="grid sm:grid-cols-2 gap-4">
                <div>
                  <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.email' | t }}</label>
                  <input type="email" formControlName="email" placeholder="clinic@example.com" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
                </div>
                <div>
                  <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">{{ 'auth.password' | t }}</label>
                  <input type="password" formControlName="password" placeholder="••••••••" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none" />
                </div>
              </div>
              <button type="submit" [disabled]="loading() || providerForm.invalid" class="w-full rounded-xl bg-[#D96B43] py-3 text-sm font-semibold text-white hover:bg-[#C25832] disabled:opacity-50 transition-colors cursor-pointer">
                {{ (loading() ? 'auth.creating' : 'auth.registerBtn') | t }}
              </button>
            </form>
          }
        </div>

        <p class="text-center text-sm text-[#78716C]">
          {{ 'auth.hasAccount' | t }}
          <a routerLink="/auth/login" class="font-semibold text-[#1B4332] hover:underline">{{ 'auth.signInLink' | t }}</a>
        </p>
      </div>
    </div>
  `
})
export class RegisterPage {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  readonly mode = signal<'Customer' | 'Provider'>('Customer');
  readonly loading = signal(false);

  readonly customerForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(3)]],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['', [Validators.required]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  readonly providerForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    description: ['', [Validators.required]],
    phoneNumber: ['', [Validators.required]],
    address: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  submitCustomer(): void {
    if (this.customerForm.invalid || this.loading()) return;
    this.loading.set(true);
    this.auth.registerCustomer(this.customerForm.getRawValue()).subscribe({
      next: () => {
        this.loading.set(false);
        this.toast.success('Account created!');
        void this.router.navigate([this.auth.getHomeRoute()]);
      },
      error: () => this.loading.set(false)
    });
  }

  submitProvider(): void {
    if (this.providerForm.invalid || this.loading()) return;
    this.loading.set(true);
    this.auth.registerProvider(this.providerForm.getRawValue()).subscribe({
      next: () => {
        this.loading.set(false);
        this.toast.success('Provider registered!');
        void this.router.navigate([this.auth.getHomeRoute()]);
      },
      error: () => this.loading.set(false)
    });
  }
}
