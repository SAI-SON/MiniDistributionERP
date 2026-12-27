import { Navigate } from "react-router-dom";
import { ArrowRight, ShieldCheck } from "lucide-react";
import { useAuth } from "../../../hooks/useAuth";
import Button from "../../../components/ui/Button";
export default function LoginPage() {
  const { user, login } = useAuth();
  if (user) return <Navigate to="/" replace />;
  return (
    <div className="login-card">
      <div className="login-icon">
        <ShieldCheck size={29} />
      </div>
      <h1>Welcome back</h1>
      <p>Open the administrator workspace.</p>
      <div className="notice">
        This is a local frontend preview. No real authentication or passwords
        are used.
      </div>
      <Button onClick={login} className="full-width">
        Enter demo workspace <ArrowRight size={18} />
      </Button>
    </div>
  );
}
