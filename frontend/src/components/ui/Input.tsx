import { useId } from "react";
import type { InputHTMLAttributes } from "react";
type Props = InputHTMLAttributes<HTMLInputElement> & { label: string };
export default function Input({ label, id, ...props }: Props) {
  const generated = useId();
  const controlId = id ?? generated;
  return (
    <label className="field" htmlFor={controlId}>
      <span>
        {label}
        {props.required && <span className="required"> *</span>}
      </span>
      <input id={controlId} {...props} />
    </label>
  );
}
