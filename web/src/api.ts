/**
 * TAIND-17 — Error handling standardization (BLOCKED).
 * Future: map all non-OK responses to a single backend error shape (e.g. code + message + traceId from ErrorResponse).
 * STATUS: BLOCKED — pending API contract and architectural sign-off; no client behavior change until unblocked.
 * Dependencies: finalized JSON schema, i18n policy, and coordination with WPF error display.
 */
const baseUrl = "";

export type LoginSuccess = {
  token: string;
  user: { username: string; displayName: string };
};

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly statusCode?: number
  ) {
    super(message);
    this.name = "ApiError";
  }
}

async function readJson(res: Response): Promise<unknown> {
  const text = await res.text();
  if (!text) return {};
  try {
    return JSON.parse(text) as unknown;
  } catch {
    return {};
  }
}

/** POST /api/auth/login */
export async function login(
  username: string,
  password: string
): Promise<LoginSuccess> {
  let res: Response;
  try {
    res = await fetch(`${baseUrl}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ username, password }),
    });
  } catch {
    throw new ApiError(
      "Could not reach the API. Is it running on port 5000?"
    );
  }

  const data = (await readJson(res)) as LoginSuccess & { message?: string };

  if (!res.ok) {
    // TAIND-17 (BLOCKED): Replace ad-hoc message extraction with parseErrorPayload(res, data) when backend is standardized.
    const msg =
      typeof data.message === "string"
        ? data.message
        : `Login failed (${res.status})`;
    throw new ApiError(msg, res.status);
  }

  if (!data.token || !data.user) {
    throw new ApiError("Unexpected response from server.", res.status);
  }

  return data;
}

/** GET /api/health */
export async function getHealth(): Promise<{
  status: string;
  timestamp: string;
}> {
  let res: Response;
  try {
    res = await fetch(`${baseUrl}/api/health`);
  } catch {
    throw new ApiError(
      "Could not reach the API. Is it running on port 5000?"
    );
  }

  const data = (await readJson(res)) as {
    status?: string;
    timestamp?: string;
  };

  if (!res.ok) {
    // TAIND-17 (BLOCKED): Same standardized error mapping as login() once contract exists.
    throw new ApiError(`Health check failed (${res.status})`, res.status);
  }

  if (typeof data.status !== "string" || typeof data.timestamp !== "string") {
    throw new ApiError("Unexpected health response.", res.status);
  }

  return { status: data.status, timestamp: data.timestamp };
}
