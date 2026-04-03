import { FormEvent, useState } from "react";
import { ApiError, login } from "./api";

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
      const data = await login(username, password);
      setStatus("success");
      setMessage(
        `Signed in as ${data.user.displayName}. Token: ${data.token.slice(0, 16)}…`
      );
    } catch (err) {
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
