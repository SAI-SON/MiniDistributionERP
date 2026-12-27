import { useId } from "react";
import type { SelectHTMLAttributes } from "react";
type Props = SelectHTMLAttributes<HTMLSelectElement> & {
  label: string;
  options: { value: string; label: string }[];
  placeholder?: string;
};
export default function Select({
  label,
  options,
  placeholder,
  id,
  ...props
}: Props) {
  const generated = useId();
  const controlId = id ?? generated;
  return (
    <label className="field" htmlFor={controlId}>
      <span>
        {label}
        {props.required && <span className="required"> *</span>}
      </span>
      <select id={controlId} {...props}>
        {placeholder && <option value="">{placeholder}</option>}
        {options.map((o) => (
          <option key={o.value} value={o.value}>
            {o.label}
          </option>
        ))}
      </select>
    </label>
  );
}
