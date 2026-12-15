import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, map, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse, AuthResponse, CurrentUser, UserRole } from '../models/api-response.model';

const TOKEN_KEY = 'qf_token';
const USER_KEY = 'qf_user';

export interface LoginPayload {
  email: string;
  password: string;
}

export interface RegisterCustomerPayload {
  fullName: string;
  email: string;
  phoneNumber: string;
  password: string;
}

export interface RegisterProviderPayload {
  name: string;
  description: string;
  phoneNumber: string;
  address: string;
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly baseUrl = `${environment.apiUrl}/auth`;

  private readonly _token = signal<string | null>(localStorage.getItem(TOKEN_KEY));
  private readonly _user = signal<CurrentUser | null>(this.readStoredUser());

  readonly token = this._token.asReadonly();
  readonly currentUser = this._user.asReadonly();
  readonly isAuthenticated = computed(() => !!this._token());
  readonly role = computed<UserRole | null>(() => this._user()?.role ?? null);

  login(payload: LoginPayload): Observable<AuthResponse> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.baseUrl}/login`, payload).pipe(
      map((res) => res.data),
      tap((auth) => this.persistSession(auth))
    );
  }

  registerCustomer(payload: RegisterCustomerPayload): Observable<AuthResponse> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.baseUrl}/register/customer`, payload).pipe(
      map((res) => res.data),
      tap((auth) => this.persistSession(auth))
    );
  }

  registerProvider(payload: RegisterProviderPayload): Observable<AuthResponse> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.baseUrl}/register/provider`, payload).pipe(
      map((res) => res.data),
      tap((auth) => this.persistSession(auth))
    );
  }

  loadMe(): Observable<CurrentUser> {
    return this.http.get<ApiResponse<CurrentUser>>(`${this.baseUrl}/me`).pipe(
      map((res) => res.data),
      tap((user) => {
        this._user.set(user);
        localStorage.setItem(USER_KEY, JSON.stringify(user));
      })
    );
  }

  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this._token.set(null);
    this._user.set(null);
    void this.router.navigate(['/auth/login']);
  }

  getHomeRoute(): string {
    const r = this.role();
    if (r === 'Provider') return '/provider/overview';
    if (r === 'Employee') return '/provider/queues';
    if (r === 'Customer') return '/customer/explore';
    return '/';
  }

  private persistSession(auth: AuthResponse): void {
    localStorage.setItem(TOKEN_KEY, auth.token);
    this._token.set(auth.token);

    const user: CurrentUser = {
      userId: auth.userId,
      actorId: auth.actorId,
      email: auth.email,
      role: auth.role,
      isActive: true,
      createdAt: new Date().toISOString(),
      displayName: auth.email.split('@')[0],
      phoneNumber: null
    };
    localStorage.setItem(USER_KEY, JSON.stringify(user));
    this._user.set(user);
  }

  private readStoredUser(): CurrentUser | null {
    try {
      const raw = localStorage.getItem(USER_KEY);
      return raw ? (JSON.parse(raw) as CurrentUser) : null;
    } catch {
      return null;
    }
  }
}
