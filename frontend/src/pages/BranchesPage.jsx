import { useEffect, useState } from "react";
import { request } from "../api";

export default function BranchesPage({ franchise, onSelect, onBack }) {
  const [branches, setBranches] = useState([]);
  const [name, setName] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  useEffect(() => {
    request(`/franchises/${franchise.id}/branches`)
      .then(setBranches)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, [franchise.id]);

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");
    setSuccess("");
    try {
      const created = await request(`/franchises/${franchise.id}/branches`, {
        method: "POST",
        body: JSON.stringify({ name }),
      });
      setBranches([...branches, created]);
      setSuccess(`Branch "${created.name}" created.`);
      setName("");
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <section>
      <button onClick={onBack}>Back</button>
      <h2>Branches of {franchise.name}</h2>
      <form onSubmit={handleSubmit}>
        <input
          value={name}
          onChange={(e) => setName(e.target.value)}
          placeholder="Branch name"
        />
        <button type="submit">Create</button>
      </form>
      {error && <p style={{ color: "red" }}>{error}</p>}
      {success && <p style={{ color: "green" }}>{success}</p>}
      {loading ? (
        <p>Loading...</p>
      ) : (
        <ul>
          {branches.map((b) => (
            <li key={b.id}>
              <button onClick={() => onSelect(b)}>{b.name}</button>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
