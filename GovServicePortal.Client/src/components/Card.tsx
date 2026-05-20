import type { PropsWithChildren } from "react";

interface CardProps {
  title?: string;
  subtitle?: string;
  className?: string;
}

export function Card({ children, className = "", subtitle, title }: PropsWithChildren<CardProps>) {
  return (
    <section className={`card ${className}`}>
      {(title || subtitle) && (
        <div className="card-header">
          {title && <h2>{title}</h2>}
          {subtitle && <p>{subtitle}</p>}
        </div>
      )}
      {children}
    </section>
  );
}
