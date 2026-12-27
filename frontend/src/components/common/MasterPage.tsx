import { useState } from "react";
import type { ComponentType, ReactNode } from "react";
import { Plus, Pencil, Power } from "lucide-react";
import { useERP } from "../../hooks/useERP";
import { useDebounce } from "../../hooks/useDebounce";
import type {
  MasterKey,
  FormValues,
  MasterField,
} from "../../types/common.types";
import { saveMaster, changeMasterStatus } from "../../lib/masters";
import Button from "../ui/Button";
import Badge from "../ui/Badge";
import Modal from "../ui/Modal";
import PageHeader from "./PageHeader";
import SearchBar from "./SearchBar";
import Pagination from "./Pagination";
import DataTable from "./DataTable";
import ErrorMessage from "./ErrorMessage";
type MasterRow = { id: string; name: string; active: boolean };
export type EditorProps = {
  fields: MasterField[];
  initial: FormValues;
  onSave: (values: FormValues) => void;
  onCancel: () => void;
};
export default function MasterPage<T extends MasterRow>({
  kind,
  title,
  singular,
  subtitle,
  records,
  fields,
  headers,
  cells,
  initial,
  Editor,
}: {
  kind: MasterKey;
  title: string;
  singular: string;
  subtitle: string;
  records: T[];
  fields: MasterField[];
  headers: string[];
  cells: (record: T) => ReactNode[];
  initial: (record?: T) => FormValues;
  Editor: ComponentType<EditorProps>;
}) {
  const { commit } = useERP();
  const [search, setSearch] = useState("");
  const term = useDebounce(search);
  const [status, setStatus] = useState("all");
  const [page, setPage] = useState(1);
  const [editor, setEditor] = useState<{ record?: T } | null>(null);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const filtered = records.filter(
    (r) =>
      Object.values(r).join(" ").toLowerCase().includes(term.toLowerCase()) &&
      (status === "all" || r.active === (status === "active")),
  );
  const shownPage = Math.min(
    page,
    Math.max(1, Math.ceil(filtered.length / 10)),
  );
  function toggle(record: T) {
    if (
      !window.confirm(
        (record.active ? "Deactivate " : "Activate ") + record.name + "?",
      )
    )
      return;
    try {
      commit((s) => changeMasterStatus(s, kind, record.id));
      setNotice("Record updated.");
      setError("");
    } catch (e) {
      setError(e instanceof Error ? e.message : "Update failed.");
    }
  }
  return (
    <>
      <PageHeader
        title={title}
        subtitle={subtitle}
        action={
          <Button onClick={() => setEditor({})}>
            <Plus size={18} /> Add {singular}
          </Button>
        }
      />
      <ErrorMessage message={error} />
      {notice && (
        <div className="success-message" role="status">
          {notice}
        </div>
      )}
      <section className="panel">
        <div className="toolbar">
          <SearchBar
            value={search}
            onChange={(v) => {
              setSearch(v);
              setPage(1);
            }}
          />
          <label className="inline-filter">
            Status{" "}
            <select
              value={status}
              onChange={(e) => {
                setStatus(e.target.value);
                setPage(1);
              }}
            >
              <option value="all">All statuses</option>
              <option value="active">Active</option>
              <option value="inactive">Inactive</option>
            </select>
          </label>
        </div>
        <DataTable
          headers={[...headers, "Status", "Actions"]}
          rows={filtered
            .slice((shownPage - 1) * 10, shownPage * 10)
            .map((r) => [
              ...cells(r),
              <Badge tone={r.active ? "green" : "gray"}>
                {r.active ? "Active" : "Inactive"}
              </Badge>,
              <div className="row-actions">
                <button
                  className="icon-button"
                  title="Edit"
                  aria-label={"Edit " + r.name}
                  onClick={() => setEditor({ record: r })}
                >
                  <Pencil size={17} />
                </button>
                <button
                  className="icon-button"
                  title={r.active ? "Deactivate" : "Activate"}
                  aria-label={(r.active ? "Deactivate " : "Activate ") + r.name}
                  onClick={() => toggle(r)}
                >
                  <Power size={17} />
                </button>
              </div>,
            ])}
        />
        <Pagination
          page={shownPage}
          total={filtered.length}
          pageSize={10}
          onChange={setPage}
        />
      </section>
      {editor && (
        <Modal
          title={(editor.record ? "Edit " : "Add ") + singular}
          onClose={() => setEditor(null)}
        >
          <Editor
            fields={fields}
            initial={initial(editor.record)}
            onCancel={() => setEditor(null)}
            onSave={(values) => {
              commit((s) => saveMaster(s, kind, editor.record?.id, values));
              setEditor(null);
              setNotice("Record saved.");
              setError("");
            }}
          />
        </Modal>
      )}
    </>
  );
}
