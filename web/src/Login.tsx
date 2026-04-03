export function Login() {
  return (
    <div>
      <h1>Think AI Native Demo</h1>
      <p>Sign in (placeholder)</p>
      <form>
        <div>
          <label htmlFor="email">Email</label>
          <input id="email" name="email" type="email" autoComplete="username" />
        </div>
        <div>
          <label htmlFor="password">Password</label>
          <input
            id="password"
            name="password"
            type="password"
            autoComplete="current-password"
          />
        </div>
        <button type="submit">Sign in</button>
      </form>
    </div>
  );
}
