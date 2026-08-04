import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { App } from './app';
import { AUTH_REPOSITORY } from './auth/domain/repositories/auth.repository';
import { HttpAuthRepository } from './auth/infrastructure/repositories/http-auth.repository';
import { ADMIN_REPOSITORY } from './admin/domain/repositories/admin.repository';
import { HttpAdminRepository } from './admin/infrastructure/repositories/http-admin.repository';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: AUTH_REPOSITORY, useClass: HttpAuthRepository },
        { provide: ADMIN_REPOSITORY, useClass: HttpAdminRepository },
      ],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should render the header and footer shell', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('header')).toBeTruthy();
    expect(compiled.querySelector('footer')).toBeTruthy();
  });
});
