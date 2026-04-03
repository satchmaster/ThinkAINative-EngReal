import { UserRole } from "./roles";

/**
 * TAIND-14 — After a successful login, assign a mock role for local component state only.
 * Currently always {@link UserRole.User} (WIP).
 *
 * TODO: Future permission mapping — replace with role(s) from the login/API response
 * once the backend returns them; server must still enforce access.
 */
export function mockRoleAfterLogin(_username: string): UserRole {
  void _username;
  return UserRole.User;
}
