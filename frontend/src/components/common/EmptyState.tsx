import { Inbox } from "lucide-react";
export default function EmptyState({
  message = "No records found",
}: {
  message?: string;
}) {
  return (
    <div className="empty">
      <Inbox size={30} />
      <strong>{message}</strong>
      <span>Records will appear here when available.</span>
    </div>
  );
}
