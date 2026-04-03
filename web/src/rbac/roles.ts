/**
 * TAIND-14 — User roles and permissions (Web) — WIP foundation.
 * Frontend-only; not authoritative for security.
 *
 * TODO: Future permission mapping — load role(s) from the login/API payload and keep
 * this enum aligned with backend role names once the API exposes them.
 */
export enum UserRole {
  Admin = "Admin",
  User = "User",
  Viewer = "Viewer",
}
