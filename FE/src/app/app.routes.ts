import { AdminLayout } from './layouts/admin-layout/admin-layout';
import { AdminGuard } from './admin.guard';
import { Routes } from '@angular/router';
import { HomeLayout } from './layouts/home-layout/home-layout';

export const routes: Routes = [
  {
    path: '',
    component: HomeLayout,
    children: [
      { path: '', redirectTo: 'auth/login', pathMatch: 'full' },
      { path: 'home', loadComponent: () => import('./pages/home/home').then(m => m.HomePage) },
      { path: 'user/change-password', loadComponent: () => import('./pages/change-password/change-password').then(m => m.ChangePasswordComponent) },
      { path: 'user/history', loadComponent: () => import('./pages/search-history/search-history').then(m => m.SearchHistoryComponent) },
      { path: 'user/api-keys', loadComponent: () => import('./pages/api-key/api-key').then(m => m.ApiKeyPage) },
      { path: 'lookup/admin', loadComponent: () => import('./pages/administrative-lookup/administrative-lookup').then(m => m.AdminLookupComponent) },
      { path: 'lookup/tax', loadComponent: () => import('./pages/personal-search/personal-search').then(m => m.PersonalSearchComponent) },
      { path: 'lookup/coordinate', loadComponent: () => import('./pages/coordinate-search/coordinate-search').then(m => m.CoordinateSearchComponent) },
      { path: 'news', loadComponent: () => import('./pages/news-policy/news-policy').then(m => m.NewsPolicyPage) },
      { path: 'api-docs', loadComponent: () => import('./pages/api-docs/api-docs.component').then(m => m.ApiDocsComponent) },
    ]
  },
  { path: 'auth/login', loadComponent: () => import('./pages/auth/login/login').then(m => m.LoginPage) },
  { path: 'auth/register', loadComponent: () => import('./pages/auth/register/register').then(m => m.RegisterPage) },
  {
    path: 'admin',
    component: AdminLayout,
    canActivate: [AdminGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'dashboard',
        loadComponent: () => import('./pages/admin/admin-dashboard/admin-dashboard').then(m => m.AdminDashboardComponent)
      },
      {
        path: 'users',
        loadComponent: () => import('./pages/admin/admin-users/admin-users').then(m => m.AdminUsersComponent)
      },
      {
        path: 'search-history',
        loadComponent: () => import('./pages/admin/admin-search-history/admin-search-history').then(m => m.AdminSearchHistoryComponent)
      },
      {
        path: 'update-requests',
        loadComponent: () => import('./pages/admin/admin-update-requests/admin-update-requests').then(m => m.AdminUpdateRequestsComponent)
      },
      {
        path: 'settings',
        loadComponent: () => import('./pages/admin/admin-settings/admin-settings').then(m => m.AdminSettingsComponent)
      },
      {
        path: 'api-management',
        loadComponent: () => import('./pages/admin/admin-api-management/admin-api-management').then(m => m.AdminApiManagementComponent)
      },
      {
        path: 'personal-info',
        loadComponent: () => import('./pages/admin/personal-info/personal-info.component').then(m => m.AdminPersonalInfoComponent)
      },
      {
        path: 'business-info',
        loadComponent: () => import('./pages/admin/business-info/business-info.component').then(m => m.AdminBusinessInfoComponent)
      },
    ]
  }
];
