import type { LucideIcon } from "lucide-react";
export default function StatCard({
  title,
  value,
  icon: Icon,
  color,
  description,
}: {
  title: string;
  value: string | number;
  icon: LucideIcon;
  color: "teal" | "blue" | "orange" | "purple";
  description: string;
}) {
  return (
    <article className="stat-card">
      <div className="stat-top">
        <span>{title}</span>
        <span className={"stat-icon " + color}>
          <Icon size={21} />
        </span>
      </div>
      <h2>{value}</h2>
      <p>{description}</p>
    </article>
  );
}
