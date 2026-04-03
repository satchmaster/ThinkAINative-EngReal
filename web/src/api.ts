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
    throw new ApiError(`Health check failed (${res.status})`, res.status);
  }

  if (typeof data.status !== "string" || typeof data.timestamp !== "string") {
    throw new ApiError("Unexpected health response.", res.status);
  }

  return { status: data.status, timestamp: data.timestamp };
}
