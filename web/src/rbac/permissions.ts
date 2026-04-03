import { UserRole } from "./roles";

/** Placeholder feature identifiers for demos and future screens. */
export type AppFeature =
  | "dashboard"
  | "reports"
  | "adminPanel"
  | "viewerContent";

/**
 * TAIND-14 — WIP: hardcoded allow-list per role. Replace when policy comes from the server.
 *
 * TODO: Future backend enforcement — the API must reject unauthorized actions regardless
 * of what the UI shows. This matrix is for UX / future UI gating only.
 */
const roleFeatureMatrix: Record<UserRole, ReadonlySet<AppFeature>> = {
  [UserRole.Admin]: new Set<AppFeature>([
    "dashboard",
    "reports",
    "adminPanel",
    "viewerContent",
  ]),
  [UserRole.User]: new Set<AppFeature>(["dashboard", "reports"]),
  [UserRole.Viewer]: new Set<AppFeature>(["viewerContent"]),
};

/** Returns whether the given role may use a feature (UI hint only; Sprint 4 WIP). */
export function canAccessFeature(role: UserRole, feature: AppFeature): boolean {
  return roleFeatureMatrix[role].has(feature);
}

// TODO: Future route protection — when routing is added, guard routes with canAccessFeature
// (or server-derived claims) so users cannot navigate to unauthorized views by URL.
