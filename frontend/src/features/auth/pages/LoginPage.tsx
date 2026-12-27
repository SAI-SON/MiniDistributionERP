import { useState } from "react";
import type { FormEvent } from "react";

import { Navigate } from "react-router-dom";

import {
  ArrowRight,
  ShieldCheck,
  User,
  Lock,
  Eye,
  EyeOff,
  LoaderCircle
} from "lucide-react";

import { useAuth } from "../../../hooks/useAuth";
import Button from "../../../components/ui/Button";

import "./LoginPage.css";

export default function LoginPage() {
  const { user, login, loading } = useAuth();

  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");

  const [showPassword, setShowPassword] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();

    if (submitting) return;

    setError("");
    setSubmitting(true);

    try {
      await login(username.trim(), password);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Unable to sign in."
      );
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <p>Checking session...</p>;
  }

  if (user) {
    return <Navigate to="/" replace />;
  }

  return (
    <div className="login-card">
      <div className="login-icon">
        <ShieldCheck size={29} />
      </div>

      <h1>Welcome back</h1>

      <p>Sign in to your administrator workspace.</p>

      <form
        className="erp-login-form"
        onSubmit={handleSubmit}
      >
        {error && (
          <div className="erp-login-error" role="alert">
            {error}
          </div>
        )}

        <div className="erp-login-field">
          <label htmlFor="username">Username</label>

          <div className="erp-login-input">
            <User size={18} />

            <input
              id="username"
              type="text"
              placeholder="Enter your username"
              value={username}
              onChange={(e) =>
                setUsername(e.target.value)
              }
              autoComplete="username"
              disabled={submitting}
              required
            />
          </div>
        </div>

        <div className="erp-login-field">
          <label htmlFor="password">Password</label>

          <div className="erp-login-input">
            <Lock size={18} />

            <input
              id="password"
              type={showPassword ? "text" : "password"}
              placeholder="Enter your password"
              value={password}
              onChange={(e) =>
                setPassword(e.target.value)
              }
              autoComplete="current-password"
              disabled={submitting}
              required
            />

            <button
              type="button"
              className="erp-password-toggle"
              aria-label={
                showPassword
                  ? "Hide password"
                  : "Show password"
              }
              onClick={() =>
                setShowPassword(!showPassword)
              }
            >
              {showPassword ? (
                <EyeOff size={18} />
              ) : (
                <Eye size={18} />
              )}
            </button>
          </div>
        </div>

        <Button
          type="submit"
          className="full-width"
          disabled={submitting}
        >
          {submitting ? (
            <>
              <LoaderCircle
                size={18}
                className="erp-spin"
              />

              Signing in...
            </>
          ) : (
            <>
              Sign In <ArrowRight size={18} />
            </>
          )}
        </Button>
      </form>

      <div className="erp-login-footer">
        <ShieldCheck size={15} />
        Authorized administrators only
      </div>
    </div>
  );
}
