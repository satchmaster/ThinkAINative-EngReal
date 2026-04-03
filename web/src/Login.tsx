import { FormEvent, useState } from "react";
import { ApiError, login } from "./api";
import { canAccessFeature, type AppFeature } from "./rbac/permissions";
import { mockRoleAfterLogin } from "./rbac/mockSessionRole";
import { UserRole } from "./rbac/roles";

const allFeatures: AppFeature[] = [
  "dashboard",
  "reports",
  "adminPanel",
  "viewerContent",
];

export function Login() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [status, setStatus] = useState<"idle" | "loading" | "success" | "error">(
    "idle"
  );
  const [message, setMessage] = useState("");
  /** TAIND-14 WIP: mock role after login; no global store yet. */
  const [sessionRole, setSessionRole] = useState<UserRole | null>(null);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setStatus("loading");
    setMessage("");
    setSessionRole(null);

    try {
      const data = await login(username, password);
      const role = mockRoleAfterLogin(username);
      setSessionRole(role);
      setStatus("success");
      setMessage(
        `Signed in as ${data.user.displayName}. Token: ${data.token.slice(0, 16)}…`
      );
    } catch (err) {
      // TAIND-17 (BLOCKED): After api.ts maps backend errors to a stable type/shape, branch here for codes/messages — no UI change yet.
      setStatus("error");
      if (err instanceof ApiError) {
        setMessage(err.message);
      } else {
        setMessage("Something went wrong. Please try again.");
      }
    }
  }

  return (
    <div>
      <h1>Think AI Native Demo</h1>
      <p>Sign in (demo auth — API via <code>api.ts</code>)</p>
      <p>
        <strong>TAIND-14 (WIP):</strong> Role-based access is started on the web only —
        rules are hardcoded, not enforced by routes or the server yet.
      </p>
      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="username">Username</label>
          <input
            id="username"
            name="username"
            type="text"
            autoComplete="username"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
          />
        </div>
        <div>
          <label htmlFor="password">Password</label>
          <input
            id="password"
            name="password"
            type="password"
            autoComplete="current-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </div>
        <button type="submit" disabled={status === "loading"}>
          {status === "loading" ? "Signing in…" : "Sign in"}
        </button>
      </form>
      {message ? (
        <p role="status" data-status={status}>
          {status === "success" ? "Success: " : status === "error" ? "Error: " : ""}
          {message}
        </p>
      ) : null}
      {status === "success" && sessionRole !== null ? (
        <section aria-label="Mock role (WIP)">
          {/*
            TODO: Future backend enforcement — hide or trust nothing until tokens/roles
            are validated on the API for every protected action.
          */}
          <p>
            <strong>Mock role (local state):</strong> {sessionRole}
          </p>
          <p>
            Feature hints from <code>canAccessFeature</code>{" "}
            {/* TODO: Future route protection — no router guards in Sprint 4 */}
            (not route-guarded):
          </p>
          <ul>
            {allFeatures.map((f) => (
              <li key={f}>
                {f}: {canAccessFeature(sessionRole, f) ? "allowed" : "not allowed"}
              </li>
            ))}
          </ul>
        </section>
      ) : null}
    </div>
  );
}
