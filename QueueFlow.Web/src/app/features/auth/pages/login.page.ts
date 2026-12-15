import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="min-h-screen bg-[#FBF9F5] flex items-center justify-center px-4 py-12">
      <div class="w-full max-w-md space-y-6">
        <div class="text-center space-y-2">
          <a routerLink="/" class="inline-flex items-center gap-2.5">
            <div class="h-10 w-10 rounded-xl bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold text-lg">Q</div>
            <span class="text-2xl font-extrabold text-[#1C1917]">QueueFlow</span>
          </a>
          <p class="text-sm text-[#78716C]">Sign in to your Provider, Employee, or Customer account</p>
        </div>

        <div class="rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-8 shadow-sm space-y-6">
          <form [formGroup]="form" (ngSubmit)="onSubmit()" class="space-y-4">
            <div>
              <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">Email</label>
              <input
                type="email"
                formControlName="email"
                placeholder="alnoor@queueflow.com"
                class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none"
              />
            </div>

            <div>
              <label class="block text-xs font-semibold uppercase tracking-wider text-[#78716C] mb-1.5">Password</label>
              <input
                type="password"
                formControlName="password"
                placeholder="••••••••"
                class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-2.5 text-sm focus:border-[#1B4332] focus:bg-white focus:outline-none"
              />
            </div>

            <button
              type="submit"
              [disabled]="loading() || form.invalid"
              class="w-full rounded-xl bg-[#1B4332] py-3 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326] disabled:opacity-50 transition-colors cursor-pointer"
            >
              {{ loading() ? 'Signing in...' : 'Sign in' }}
            </button>
          </form>

          <!-- Quick Demo Accounts -->
          <div class="pt-4 border-t border-[#EAE5DC] space-y-2.5">
            <p class="text-xs font-semibold uppercase tracking-wider text-[#78716C] text-center">1-Click Demo Login (Seeded DB)</p>
            <div class="grid grid-cols-3 gap-2">
              <button
                type="button"
                (click)="quickLogin('alnoor@queueflow.com')"
                class="rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-2 py-2 text-xs font-semibold text-[#1B4332] hover:border-[#1B4332] transition-colors cursor-pointer"
              >
                Provider
              </button>
              <button
                type="button"
                (click)="quickLogin('dr.sara@queueflow.com')"
                class="rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-2 py-2 text-xs font-semibold text-[#D96B43] hover:border-[#D96B43] transition-colors cursor-pointer"
              >
                Employee
              </button>
              <button
                type="button"
                (click)="quickLogin('ahmed@queueflow.com')"
                class="rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-2 py-2 text-xs font-semibold text-[#1C1917] hover:border-[#1C1917] transition-colors cursor-pointer"
              >
                Customer
              </button>
            </div>
          </div>
        </div>

        <p class="text-center text-sm text-[#78716C]">
          New to QueueFlow?
          <a routerLink="/auth/register" class="font-semibold text-[#1B4332] hover:underline">Create an account</a>
        </p>
      </div>
    </div>
  `
})
export class LoginPage {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  readonly loading = signal(false);

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  quickLogin(email: string): void {
    this.form.setValue({ email, password: 'Password123!' });
    this.onSubmit();
  }

  onSubmit(): void {
    if (this.form.invalid || this.loading()) return;
    this.loading.set(true);

    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => {
        this.loading.set(false);
        this.toast.success('Welcome back!');
        void this.router.navigate([this.auth.getHomeRoute()]);
      },
      error: () => this.loading.set(false)
    });
  }
}
