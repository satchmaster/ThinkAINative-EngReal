import { FormEvent, useState } from "react";

type LoginSuccess = {
  token: string;
  user: { username: string; displayName: string };
};

export function Login() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [status, setStatus] = useState<"idle" | "loading" | "success" | "error">(
    "idle"
  );
  const [message, setMessage] = useState("");

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setStatus("loading");
    setMessage("");

    try {
      const res = await fetch("/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username, password }),
      });

      const data = (await res.json()) as LoginSuccess | { message?: string };

      if (!res.ok) {
        const errText =
          "message" in data && typeof data.message === "string"
            ? data.message
            : `Login failed (${res.status})`;
        setStatus("error");
        setMessage(errText);
        return;
      }

      if ("token" in data && "user" in data) {
        setStatus("success");
        setMessage(
          `Signed in as ${data.user.displayName}. Token: ${data.token.slice(0, 16)}…`
        );
      } else {
        setStatus("error");
        setMessage("Unexpected response from server.");
      }
    } catch {
      setStatus("error");
      setMessage("Could not reach the API. Is it running on port 5000?");
    }
  }

  return (
    <div>
      <h1>Think AI Native Demo</h1>
      <p>Sign in (Sprint 2 — demo auth)</p>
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
    </div>
  );
}
